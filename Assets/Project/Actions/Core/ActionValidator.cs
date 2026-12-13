using UnityEngine;

public static class ActionValidator
{
    public static bool IsValid(CombatAction action, CombatResolver resolver)
    {
        if (action == null) return false;

        if (action.source == null) return false;

        // Units under an action-blocking condition cannot plan actions
        if (action.source.IsActionBlocked())
            return false;

        // Catapsi: a free 0-level manifestation inside an opposing field uses the whole round
        if (CatapsiEffect.ViolatesFullRound(action, resolver))
            return false;

        //Brutal Strike: needs a move of at least 2 tiles planned before it this round
        if (action.definition.actionID == ActionIds.BrutalStrike && action.manager != null &&
            GetPlannedMoveDistance(action.source, action.manager.GetPlannedActions(action.source), action)
                < BrutalStrikeMinMoveTiles)
            return false;

        //Knockout Punch: unarmed attacks only
        if (action.definition.actionID == ActionIds.KnockoutPunch && !action.source.IsUnarmed())
            return false;

        int effectiveCost = action.source.GetEffectiveResourceCost(action.definition);
        if (effectiveCost > 0)
        {
            //Class resources (Cybernetic Power, Ability Surge) are spent at resolution: count what this unit's
            //earlier planned actions already commit from the same pool, the same way power points are checked below
            string resourceId = action.definition.resourceId;
            int committedResource = 0;
            if (action.manager != null)
            {
                foreach (var prior in action.manager.GetPlannedActions(action.source))
                {
                    if (prior == action) break;
                    if (prior.definition.resourceId != resourceId) continue;
                    committedResource += action.source.GetEffectiveResourceCost(prior.definition);
                }
            }

            if (!action.source.HasResource(resourceId, committedResource + effectiveCost)) return false;
        }

        // Power point validation for psionic powers
        if (action.definition is PsionicPowerDefinition psionicDef)
        {
            if (action.source.powerPoints == null) return false;
            if (action.source.IsManifestingBlocked()) return false;

            //Mindwipe: a power lost to negative levels can't be manifested
            var negative = action.source.activeEffects.Find(e => e is NegativeLevelsEffect) as NegativeLevelsEffect;
            if (negative != null && negative.lostPowerId == psionicDef.actionID) return false;

            //PP and free 0-level uses already committed by this unit's earlier planned actions
            GetCommittedPowerPoints(action.source, action.manager.GetPlannedActions(action.source), action,
                out int committedPP, out int committedFreeUses);

            //Maximize Power requires the class feature
            if (action.maximize &&
                (action.source.sourceCharacterData == null ||
                 !action.source.sourceCharacterData.unlockedPassiveIds.Contains(PassiveIds.TelepathMaximizePower)))
                return false;

            var cost = AugmentationProcessor.Validate(
                action.source, psionicDef, action.augmentations, committedPP, committedFreeUses, action.maximize);

            if (!cost.isValid) return false;

            if (!MaterialComponentResolver.CanPay(action, psionicDef, out _)) return false;
        }

        resolver = BuildSimulationState(action, resolver);

        if (action.definition.IsMove())
        {
            if (action.movePosition == null) return false;

            Vector2Int pos = action.movePosition.Value;

            if (!GridManager.Instance.IsWithinBounds(pos)) return false;

            bool occupied = resolver.IsTileOccupied(pos, action.source);

            //Block if another unit plans to move there
            if (action.manager.IsTilePlannedOccupied(pos))
            {
                occupied = true;
            }

            if (occupied) return false;

            ////Debug.Log($"[VALIDATOR] Checking move {action.source.position} → {pos}");

            ////Debug.Log("WithinBounds: " + GridManager.Instance.IsWithinBounds(pos));
            ////Debug.Log("Occupied: " + GridManager.Instance.IsTileOccupied(pos));

            return MovementResolver.IsReachable(action.source, pos, resolver);
        }

        var def = action.definition;

        //Ground-targeted actions: need a tile in bounds and in range from the planned position, not a unit
        if (def.IsGroundTargeted())
        {
            if (!action.movePosition.HasValue) return false;
            return CheckGroundTarget(action.source, def, action.movePosition.Value, resolver) == TargetFailure.None;
        }

        // No target needed
        if (!def.requiresTarget)
        {
            return true;
        }

        //Target rules shared with resolution (CombatResolver re-check and automatic retarget)
        return CheckUnitTarget(action.source, def, action.target, resolver) == TargetFailure.None;
    }

    //Why a target fails the shared target rules. None = valid
    public enum TargetFailure
    {
        None,
        Down,           //no target, or dead/removed (resolver.IsUnitDead: death threshold, Microcosm)
        Ineligible,     //wrong side, the action's own target conditions (Treat Injury), Electronic Shroud, off the map
        NotDetected,
        OutOfRange,
        NoLineOfSight
    }

    //Unit-target rules, shared by planning (IsValid) and resolution (re-check and retarget candidates).
    //Positions come from the resolver: simulated while planning, live during resolution
    public static TargetFailure CheckUnitTarget(Unit source, ActionDefinition def, Unit target, CombatResolver resolver)
    {
        if (target == null || resolver.IsUnitDead(target)) return TargetFailure.Down;

        // Target type validation
        switch (def.targetType)
        {
            case TargetType.Enemy:
                if (target.isEnemy == source.isEnemy) return TargetFailure.Ineligible;
                break;

            case TargetType.Ally:
                if (target.isEnemy != source.isEnemy) return TargetFailure.Ineligible;
                break;

            case TargetType.Self:
                if (target != source) return TargetFailure.Ineligible;
                break;
        }

        // Treat Injury (stabilize) only applies to a dying ally that hasn't been stabilized yet
        if (def.actionID == ActionIds.TreatInjury && (!target.IsDying() || target.IsStabilized()))
            return TargetFailure.Ineligible;

        // Electronic Shroud blocks ranged attacks
        if (def.attackType == ActionDefinition.AttackType.Ranged)
        {
            var shroud = target.activeEffects.Find(e => e is ElectronicShroudEffect) as ElectronicShroudEffect;
            if (shroud != null && shroud.active) return TargetFailure.Ineligible;
        }

        // Detection gate: cannot directly target a unit you cannot detect.
        // Area-of-effect tile-targeted actions bypass this check (requiresTarget is false for those).
        if (!DetectionStateManager.CanTarget(source, target)) return TargetFailure.NotDetected;

        Vector2Int sourcePos = resolver.GetPosition(source);
        Vector2Int targetPos = resolver.GetPosition(target);

        int targetDistance = DistanceUtility.MovementCostDistance(sourcePos, targetPos);
        int effectiveMaxRange = def.GetMaxRange(source);

        // Signal Scramble II extends SystemOverride range by 2 tiles
        if (def.actionID == ActionIds.SystemOverride &&
            source.sourceCharacterData != null &&
            source.sourceCharacterData.unlockedPassiveIds.Contains(PassiveIds.SignalScramble2))
        {
            effectiveMaxRange += 2;
        }

        if (targetDistance < def.minRange || targetDistance > effectiveMaxRange)
            return TargetFailure.OutOfRange;

        //LoS check
        if (def.requiresLoS)
        {
            bool bypassLoS = source.HasBlindSight && targetDistance <= source.BlindSightRange;

            if (!bypassLoS && !LoSResolver.HasLoS(sourcePos, targetPos, GridManager.Instance))
                return TargetFailure.NoLineOfSight;
        }

        return TargetFailure.None;
    }

    //Ground-target rules (Deploy Field, Break Window), shared by planning and resolution:
    //a tile on the map, in range from the acting unit's position
    public static TargetFailure CheckGroundTarget(Unit source, ActionDefinition def, Vector2Int tile, CombatResolver resolver)
    {
        if (!GridManager.Instance.IsWithinBounds(tile)) return TargetFailure.Ineligible;

        int tileDistance = DistanceUtility.MovementCostDistance(resolver.GetPosition(source), tile);
        if (tileDistance < def.minRange || tileDistance > def.GetMaxRange(source))
            return TargetFailure.OutOfRange;

        return TargetFailure.None;
    }

    public const int BrutalStrikeMinMoveTiles = 2; //10 ft

    //Tiles covered by a unit's planned moves, in order, up to (not including) stopAt. stopAt null = every planned move.
    //Each move counts from where the previous one ends (straight-line movement cost; the walked path is never shorter)
    public static int GetPlannedMoveDistance(Unit unit, System.Collections.Generic.List<CombatAction> planned,
        CombatAction stopAt)
    {
        int total = 0;
        Vector2Int from = unit.position;

        foreach (var prior in planned)
        {
            if (prior == stopAt) break;
            if (!prior.definition.IsMove() || !prior.movePosition.HasValue) continue;

            total += DistanceUtility.MovementCostDistance(from, prior.movePosition.Value);
            from = prior.movePosition.Value;
        }

        return total;
    }

    //Power points and free 0-level uses committed by a unit's planned powers, up to (not including) stopAt.
    //stopAt null = every planned action. Maximized powers count their +6 and never spend a free use
    public static void GetCommittedPowerPoints(Unit unit, System.Collections.Generic.List<CombatAction> planned,
        CombatAction stopAt, out int committedPP, out int committedFreeUses)
    {
        committedPP = 0;
        committedFreeUses = 0;

        foreach (var prior in planned)
        {
            if (prior == stopAt) break;
            if (!(prior.definition is PsionicPowerDefinition priorPower)) continue;

            bool priorFree = AugmentationProcessor.UsesFreeZeroLevel(unit, priorPower, committedFreeUses);
            if (priorFree && !prior.maximize) committedFreeUses++; //maximized 0-level powers keep the free use

            committedPP += AugmentationProcessor.GetTotalCost(priorPower, prior.augmentations, priorFree, prior.maximize);
        }
    }

    static CombatResolver BuildSimulationState(CombatAction action, CombatResolver resolver)
    {
        //Only simulate if we aren't already
        if (!resolver.IsSimulation)
        {
            resolver = new CombatResolver(action.manager, true);
        }

        var plannedActions = action.manager.GetPlannedActions(action.source);

        foreach (var prior in plannedActions)
        {
            if (prior == action) break;

            ActionContext ctx = new ActionContext
            {
                attacker = prior.source,
                originalTarget = prior.target,
                finalTarget = prior.target,

                baseDamage = Mathf.RoundToInt(prior.source.GetExpectedBaseDamage()),
                modifiedDamage = Mathf.RoundToInt(prior.source.GetExpectedBaseDamage()),

                action = prior,
                movePosition = prior.movePosition,

                definition = prior.definition
            };

            var def = prior.definition;
            BaseAction baseAction = new GenericAction(def);

            if (baseAction == null) continue;

            baseAction.Execute(ctx, resolver);

            if (ctx.isMovement)
            {
                resolver.ResolveMove(ctx);
            }
            else if (ctx.shouldApplyDamage)
            {
                resolver.ApplyFinalResult(ctx);
            }
        }

        return resolver;
    }
}
