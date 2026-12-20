using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;

public class CombatResolver
{
    CombatManager manager;

    private Dictionary<Unit, SimulatedUnit> simUnits;

    private bool isSimulation = false;

    public bool IsSimulation => isSimulation;
    public CombatManager Manager => manager;

    //Real resolution: this round's actions in resolution order (set in ExecuteActions; chained moves)
    List<CombatAction> resolvingActions;

    //True while a real round is being executed (not planning, not the end phase).
    //Unit.AddEffect reads it to decide whether an effect needs extending to cover the recipient's next turn
    public static bool ResolutionInProgress { get; private set; }

    //Planning only: speed bonus from this unit's earlier planned actions (e.g. Burst on self)
    public void AddSimulatedMoveSpeedBonus(Unit unit, int bonus)
    {
        if (isSimulation && simUnits.TryGetValue(unit, out var sim))
            sim.moveSpeedBonus += bonus;
    }

    public int GetMoveSpeed(Unit unit)
    {
        int planningBonus = 0;
        if (isSimulation && simUnits.TryGetValue(unit, out var sim))
            planningBonus = sim.moveSpeedBonus;

        return unit.GetMoveSpeed(planningBonus);
    }

    public Vector2Int GetPosition(Unit unit)
    {
        if (isSimulation)
        {
            return simUnits[unit].position;
        }

        return unit.position;
    }

    public bool IsUnitDead(Unit unit)
    {
        if (isSimulation)
        {
            return simUnits[unit].isDead;
        }

        return unit.IsDead();
    }

    public bool IsTileOccupied(Vector2Int pos, Unit ignoreUnit = null)
    {
        if (isSimulation)
        {
            foreach (var kvp in simUnits)
            {
                var unit = kvp.Key;
                var sim = kvp.Value;

                if (unit == ignoreUnit) continue;
                if (sim.isDead) continue;

                if (sim.position == pos) return true;
            }

            return false;
        }

        Unit unitAt = GridManager.Instance.GetUnitAt(pos);

        if (unitAt == null) return false;
        if (unitAt == ignoreUnit) return false;
        if (unitAt.IsDead()) return false;

        return true;
    }

    public CombatResolver(CombatManager manager, bool simulationMode)
    {
        this.manager = manager;
        this.isSimulation = simulationMode;

        if (isSimulation)
        {
            simUnits = new Dictionary<Unit, SimulatedUnit>();

            foreach (var unit in manager.GetAllUnits())
            {
                simUnits[unit] = new SimulatedUnit(unit);
            }
        }
    }

    int GetActionPriority(CombatAction action)
    {
        int initiative = action.source.initiativeRoll;
        int actionPriority = GetActionSpeed(action.definition.actionID);

        int total = initiative + actionPriority;
        return total;
    }

    //Defensive declarations (Total Defense, Fighting Defensively) take effect at the start of execution, whatever the
    //unit's initiative: planning is simultaneous, so the stance is known before anyone acts. Their bonuses last until
    //the end phase (duration 1), covering the whole round
    const int DefensiveStanceSpeed = 1000;

    int GetActionSpeed(string type)
    {
        switch (type)
        {
            case ActionIds.TotalDefense:
            case ActionIds.FightingDefensively:
            case ActionIds.PowerAttack:
            case ActionIds.ManifestDefensively:
            case ActionIds.DeadlyAim:
                return DefensiveStanceSpeed;

            default: return 0;
        }
    }

    public IEnumerator ResolveTurn(List<CombatAction> actions)
    {
        SortActions(actions);

        yield return new WaitForSeconds(0.5f);

        yield return ExecuteActions(actions);
    }

    void SortActions(List<CombatAction> actions)
    {
        Dictionary<CombatAction, int> priorities = new Dictionary<CombatAction, int>();
        Dictionary<Unit, int> unitTieBreakers = new Dictionary<Unit, int>();

        //Priorities per action and one random tie-breaker per unit, assigned once per round
        //(the sort compares each action many times)
        foreach (var action in actions)
        {
            priorities[action] = GetActionPriority(action);
            if (!unitTieBreakers.ContainsKey(action.source))
                unitTieBreakers[action.source] = Random.Range(0, 10000);
        }

        //Order (GDD 4.8.3): total priority (initiative + action speed); the same unit's actions in planned order;
        //higher initiative modifier; the unit's random tie-breaker. Equal-priority actions from two units never
        //interleave, so a unit's actions resolve back to back unless a defensive declaration moves one to the front
        actions.Sort((a, b) =>
        {
            int aPriority = priorities[a];
            int bPriority = priorities[b];

            if (aPriority != bPriority)
                return bPriority.CompareTo(aPriority);

            //Enforce per-unit sequence order
            if (a.source == b.source)
                return a.sequenceIndex.CompareTo(b.sequenceIndex);

            if (a.source.initiativeModifier != b.source.initiativeModifier)
                return b.source.initiativeModifier.CompareTo(a.source.initiativeModifier);

            return unitTieBreakers[b.source].CompareTo(unitTieBreakers[a.source]);
        });

        //One line per action, in resolution order
        foreach (var action in actions)
            Debug.Log($"{action.source.unitName} action priority: initiative {action.source.initiativeRoll} " +
                      $"+ speed {GetActionSpeed(action.definition.actionID)} = {priorities[action]} " +
                      $"(modifier {action.source.initiativeModifier}, tie-break {unitTieBreakers[action.source]}) " +
                      $"({action.definition.DisplayName})");
    }

    IEnumerator ExecuteActions(List<CombatAction> actions)
    {
        //Attack stances apply only when the unit also attacks this round: Fighting Defensively needs any attack,
        //Power Attack a melee attack. Drop them otherwise
        for (int i = actions.Count - 1; i >= 0; i--)
        {
            CombatAction stance = actions[i];
            string id = stance.definition.actionID;

            System.Predicate<CombatAction> needs;
            string missing;
            if (id == ActionIds.FightingDefensively)
            {
                needs = a => a.definition.attackType != ActionDefinition.AttackType.None;
                missing = "attacking";
            }
            else if (id == ActionIds.PowerAttack)
            {
                needs = a => a.definition.attackType == ActionDefinition.AttackType.Melee;
                missing = "making a melee attack";
            }
            else if (id == ActionIds.DeadlyAim)
            {
                needs = a => a.definition.attackType == ActionDefinition.AttackType.Ranged;
                missing = "making a ranged attack";
            }
            else if (id == ActionIds.ManifestDefensively)
            {
                needs = a => a.definition is PsionicPowerDefinition;
                missing = "manifesting a power";
            }
            else continue;

            if (actions.Exists(a => a.source == stance.source && needs(a))) continue;

            if (!isSimulation)
                CombatLog.Add($"{stance.source.unitName} isn't {missing} " +
                              $"this round: {stance.definition.DisplayName} has no effect.");
            actions.RemoveAt(i);
        }

        //Reactions are armed for the round and fire from their trigger, not in initiative order
        ArmReactions(actions);

        //This round's actions in resolution order (chained moves look up the unit's next action)
        if (!isSimulation) resolvingActions = actions;

        //Count each unit's planned actions so effects can tell whether the unit still acts this round.
        //Every unit starts at 0, so a unit with nothing planned counts as having no actions left
        foreach (Unit unit in manager.GetAllUnits())
        {
            unit.pendingActionCount = 0;
            if (!isSimulation) unit.tilesMovedThisRound = 0;
        }
        foreach (CombatAction planned in actions)
            if (!planned.isReaction) planned.source.pendingActionCount++;

        if (!isSimulation) ResolutionInProgress = true;

        foreach (CombatAction action in actions)
        {
            // Run passive detection sweep once per unit at the start of their turn,
            // so detection state reflects current positions before the action validates.
            if (!isSimulation && action.sequenceIndex == 0)
            {
                List<Unit> allUnits = manager.GetAllUnits();
                List<Unit> playerUnits = allUnits.FindAll(u => !u.isEnemy);
                List<Unit> enemyUnits = allUnits.FindAll(u => u.isEnemy);

                if (action.source.isEnemy)
                    DetectionStateManager.RunPassiveSweep(enemyUnits, playerUnits);
                else
                    DetectionStateManager.RunPassiveSweep(playerUnits, enemyUnits);

                DetectionStateManager.ResetExposed(action.source);
            }

            if (action.source.CanAct() && !action.source.IsActionBlocked())
            {
                //Debug.Log("Executing action from: " + action.source.unitName);
                    
                manager.SetCurrentUnit(action.source);

                //Regen resource on first actionof this unit's turn
                if (action.sequenceIndex == 0)
                {
                    action.source.RegenResources();
                }

                //Armed reactions resolve from their trigger (regen above still runs for the unit's first slot)
                if (action.isReaction) continue;

                bool wasDisabled = action.source.IsDisabled();

                //Acting ends flat-footed: this unit's turn has come
                if (!isSimulation && action.source.IsFlatFooted)
                {
                    action.source.SetFlatFooted(false);
                    CombatLog.Add($"{action.source.unitName} is no longer flat-footed.");
                }

                //Target re-check (GDD 4.8.5): before ExecuteAction, so nothing is paid for an action that can't go
                //ahead. Planned actions only: OAs, reactions and follow-ups (Cleave, Rampage) never reach this line
                if (isSimulation || ConfirmTargetAtResolution(action))
                    ExecuteAction(action);

                if (!isSimulation && wasDisabled) ApplyDisabledExertion(action);

                //Refresh grid visuals after state changes
                GridHighlighter.Instance.RefreshUnitHighlights(manager);
                 
                yield return new WaitForSeconds(0.75f);
            }

            else if (!isSimulation && action.source.IsActionBlocked() && action.sequenceIndex == 0)
            {
                CombatLog.Add($"{action.source.unitName} is unable to act.");
            }

            if (!action.isReaction) action.source.pendingActionCount--;
        }

        //Resolution over: effects applied from here on (end phase, round start) already cover the coming round
        if (!isSimulation) ResolutionInProgress = false;
    }

    public void ExecuteAction(CombatAction action)
    {
        if (!action.source.CanAct()) return;

        ActionContext ctx = BuildContext(action);

        var def = ctx.definition;

        //Psionic manifestation cost: paid before effects resolve
        //(d20: power points are spent even if the power is disrupted)
        if (!isSimulation && def is PsionicPowerDefinition psionicPower)
        {
            if (ctx.attacker.IsManifestingBlocked())
            {
                CombatLog.Add($"{ctx.attacker.unitName} cannot manifest {psionicPower.DisplayName}.");
                return;
            }

            var cost = AugmentationProcessor.Validate(ctx.attacker, psionicPower, action.augmentations,
                maximized: action.maximize);

            if (!cost.isValid)
            {
                CombatLog.Add($"{ctx.attacker.unitName} fails to manifest {psionicPower.DisplayName}: {cost.failureReason}");
                return;
            }

            if (ctx.isMaximized)
                CombatLog.Add($"{ctx.attacker.unitName} maximizes {psionicPower.DisplayName}.");

            //Catapsi: inside an opposing field, a paid manifestation costs double unless resisted
            int powerPointCost = cost.totalPowerPointCost;
            if (powerPointCost > 0)
            {
                var field = CatapsiEffect.FindOpposingField(ctx.attacker, this);
                if (field != null && field.DoublesCost(ctx.attacker))
                {
                    powerPointCost *= 2;
                    if (!ctx.attacker.powerPoints.CanAfford(powerPointCost))
                    {
                        CombatLog.Add($"{ctx.attacker.unitName} fails to manifest {psionicPower.DisplayName}: " +
                                      $"not enough power points inside the catapsi field");
                        return;
                    }
                }
            }

            //Material component: paid alongside power points, so it is lost if the manifestation is disrupted
            if (!MaterialComponentResolver.TryPay(action, psionicPower)) return;

            //Trigger Power: a successful ability check manifests it for 0 PP (after catapsi doubling and the
            //material component; the material is still paid)
            if (powerPointCost > 0 && !cost.usesFreeZeroLevel && TriggerPower.TryTrigger(ctx.attacker, psionicPower))
                powerPointCost = 0;

            if (cost.usesFreeZeroLevel)
            {
                ctx.attacker.powerPoints.freeZeroLevelUsed++;
                CombatLog.Add($"{ctx.attacker.unitName}: free 0-level manifestation " +
                    $"({ctx.attacker.powerPoints.FreeZeroLevelRemaining} remaining)");
            }

            if (powerPointCost > 0)
                PowerPointManager.TrySpend(ctx.attacker, powerPointCost);
        }

        //Opportunity attacks and psionic concentration resolve BEFORE the action takes effect.
        //Skip in simulation mode — OA logic does not run during AI planning
        if (!isSimulation && !action.isReaction && !action.isFollowUp)
        {
            if (!ResolveProvocation(ctx, action)) return;
        }

        //Concentration powers: manifesting a new one ends any power already being maintained
        var concentrationPower = def as PsionicPowerDefinition;
        bool startsConcentration = !isSimulation
            && concentrationPower != null
            && concentrationPower.concentrationRequired;

        if (startsConcentration)
            ctx.attacker.EndConcentration("manifested another concentration power");

        BaseAction baseAction = new GenericAction(def);

        if (baseAction == null)
        {
            Debug.LogError($"Missing action: {ctx}");
            return;
        }

        //One line per resolved action, placeholders included (movement logs its own path line)
        if (!isSimulation && !def.IsMove())
        {
            string on = ctx.finalTarget != null && ctx.finalTarget != ctx.attacker
                ? $" on {ctx.finalTarget.unitName}"
                : def.IsGroundTargeted() && ctx.action.movePosition.HasValue
                    ? $" at {ctx.action.movePosition.Value}"
                    : "";
            CombatLog.Add($"{ctx.attacker.unitName} uses {def.DisplayName}{on}.");
        }

        //Killing Blow (Helix Berserker): melee attacks against a target at 25% HP or less deal maximum damage.
        //Set before the effects run so bonus dice (Brutal Strike, Devastating Cleave) are maximized too
        if (def.attackType == ActionDefinition.AttackType.Melee && ctx.finalTarget != null &&
            ctx.attacker.HasPassive(PassiveIds.HelixKillingBlow) &&
            GetCurrentHP(ctx.finalTarget) * 4 <= ctx.finalTarget.GetMaxHP())
        {
            ctx.isMaximized = true;
            if (!isSimulation)
                CombatLog.Add($"Killing Blow: {ctx.finalTarget.unitName} is at 25% HP or less — maximum damage.");
        }

        //Execute action (behavior only)
        baseAction.Execute(ctx, this);

        //Powers whose effect isn't authored yet: roll the save and hold concentration anyway
        if (!isSimulation && concentrationPower != null &&
            (def.effects == null || def.effects.Count == 0))
            ResolveDeferredPower(ctx, concentrationPower);

        //Class actions whose effect isn't authored yet (Vanish, Spectral Form, Group Suggestion): say so, like powers
        else if (!isSimulation && concentrationPower == null && !def.IsMove() &&
                 (def.effects == null || def.effects.Count == 0))
            CombatLog.Add($"{def.DisplayName}: effect not implemented yet.");

        //Link everything this power applied to a ConcentrationEffect on the manifester
        if (startsConcentration && ctx.appliedEffects.Count > 0)
            ctx.attacker.AddEffect(new ConcentrationEffect(concentrationPower,
                new List<StatusEffect>(ctx.appliedEffects),
                concentrationPower.GetConcentrationMaxRounds(ctx.attacker)));

        if (ctx.definition.resourceCost > 0)
            AudioEventBus.Fire(AudioEventIds.Combat.AbilityActivate);

        //Spend resource cost
        int effectiveCost = ctx.attacker.GetEffectiveResourceCost(ctx.definition);
        if (effectiveCost > 0)
        {
            string resourceId = ctx.definition.resourceId;
            ctx.attacker.SpendResource(resourceId, effectiveCost);

            var resource = ctx.attacker.GetResource(resourceId);
            if (!isSimulation && resource != null)
                CombatLog.Add($"{ctx.attacker.unitName} spends {effectiveCost} {resource.definition.displayName} " +
                              $"({resource.current}/{resource.max} remaining).");
        }

        if (ctx.isMovement)
        {
            ResolveMove(ctx);
        }
        else if (ctx.shouldApplyDamage)
        {
            TryFireReaction(ctx.finalTarget, ReactionTrigger.TargetedByAttack, ctx.attacker);

            ApplyPreAttackEffects(ctx);

            if (!ResolveHit(ctx))
            {
                CombatLog.Add($"{ctx.attacker.unitName} misses {ctx.finalTarget.unitName}");
                action.OnResolved();
                return;
            }

            action.hit = true;

            InitializeDamage(ctx);

            //Devastating Cleave: extra dice of the attack's base damage die (follow-up attacks only), rolled and logged
            if (action.extraDamageDice > 0 && ctx.damageDice.Count > 0)
            {
                int sides = ctx.damageDice[0].y;
                string label = action.extraDamageDiceLabel ?? "Bonus";
                int roll = PowerDice.Roll(ctx, action.extraDamageDice, sides, label);
                ctx.modifiedDamage += roll;
                ctx.AddDamagePart($"{label} {action.extraDamageDice}d{sides}", roll);
            }

            //Bloodlust (Helix Berserker): below half HP, +1 melee damage per 4 Helix Warrior levels (M32)
            if (def.attackType == ActionDefinition.AttackType.Melee &&
                ctx.attacker.HasPassive(PassiveIds.HelixBloodlust) &&
                ctx.attacker.currentHP * 2 < ctx.attacker.GetMaxHP())
            {
                int bloodlust = Mathf.Max(1, ctx.attacker.GetClassLevel(ClassIds.HelixWarrior) / 4);
                ctx.modifiedDamage += bloodlust;
                ctx.AddDamagePart("Bloodlust", bloodlust);
            }

            ApplyPreActionEffects(ctx);
            LogDamageBreakdown(ctx);
            ApplyFinalResult(ctx);

            DetectionStateManager.EvaluateBreak(ctx.attacker, ctx.definition);

            //After-hit triggers (Knockdown): run once the damage has been applied
            ApplyPostActionEffects(ctx);

            //Savage Momentum: a melee hit that dropped its target adds +1 attack (before any follow-up attacks)
            if (!isSimulation && ctx.droppedTarget && def.attackType == ActionDefinition.AttackType.Melee &&
                ctx.attacker.HasPassive(PassiveIds.HelixSavageMomentum))
                ctx.attacker.GainSavageMomentum(manager.GetCurrentRound());

            //Follow-ups registered by the action's effects (Cleave), after this hit is fully resolved
            if (!isSimulation) ctx.onHitResolved?.Invoke(ctx);

            //Rampage: a melee hit that dropped its target grants a free attack (once per round)
            if (!isSimulation) TryRampage(ctx);
        }
        else if (ctx.isWindowBreak)
        {
            ResolveWindowBreak(ctx);
        }

        if (ctx.isForcedMovement && ctx.forcedMoveTarget != null)
        {
            Vector2Int dir = ctx.forcedMoveDelta;
            int mag = Mathf.Max(Mathf.Abs(dir.x), Mathf.Abs(dir.y));
            Vector2Int normalized = mag > 0
                ? new Vector2Int(dir.x / mag, dir.y / mag)
                : Vector2Int.zero;
            ResolveForcedMove(ctx.forcedMoveTarget, normalized, mag);
        }

        action.OnResolved();
    }

    //Extra melee attack inside another action (Cleave, Rampage): resolved at once through ExecuteAction, without
    //provoking and without action economy. Returns true if it hit
    public bool ExecuteFollowUpAttack(Unit attacker, Unit target, ActionDefinition attackDef,
                                      int extraDamageDice = 0, string extraDamageDiceLabel = null)
    {
        var followUp = new CombatAction(attacker, target, attackDef, manager)
        {
            isFollowUp = true,
            extraDamageDice = extraDamageDice,
            extraDamageDiceLabel = extraDamageDiceLabel
        };
        ExecuteAction(followUp);
        return followUp.hit;
    }

    //Rampage (Helix Berserker): once per round, a melee hit that drops its target grants a free melee attack against
    //another enemy adjacent to the attacker (lowest HP first). Not spent when no enemy is in reach
    void TryRampage(ActionContext ctx)
    {
        Unit attacker = ctx.attacker;
        if (!ctx.droppedTarget || ctx.definition.attackType != ActionDefinition.AttackType.Melee) return;
        if (!attacker.HasPassive(PassiveIds.HelixRampage) || !attacker.CanAct()) return;

        int round = manager.GetCurrentRound();
        if (attacker.rampageRound == round) return;

        Unit next = null;
        foreach (var unit in GetAllUnits())
        {
            if (unit == ctx.finalTarget || unit.isEnemy == attacker.isEnemy) continue;
            if (IsUnitDead(unit) || !unit.CanAct()) continue;
            if (!DistanceUtility.IsAdjacent(attacker.position, unit.position)) continue;

            if (next == null || unit.currentHP < next.currentHP) next = unit;
        }

        if (next == null)
        {
            CombatLog.Add($"{attacker.unitName}'s Rampage: no other enemy within reach.");
            return;
        }

        attacker.rampageRound = round;
        CombatLog.Add($"{attacker.unitName} rampages into {next.unitName}!");
        ExecuteFollowUpAttack(attacker, next, ActionDatabase.Get(ActionIds.MeleeAttack),
            CleaveEffect.DevastatingDice(attacker), "Devastating Cleave");
    }

    //Stand-in for psionic powers whose effect isn't authored yet (stubs and deferred powers: empty effects list).
    //Rolls power resistance and the save like an authored power, logs that the effect is deferred, and for
    //concentration powers places a placeholder condition so concentration starts and can be maintained
    void ResolveDeferredPower(ActionContext ctx, PsionicPowerDefinition power)
    {
        Unit target = ctx.finalTarget;
        bool affected = true;

        if (target != null && !IsUnitDead(target))
        {
            var outcome = PsionicSaveResolver.Resolve(ctx, target, this);
            affected = outcome == PsionicSaveOutcome.Failed || outcome == PsionicSaveOutcome.NoSave;
        }

        CombatLog.Add($"{power.DisplayName}: effect not implemented yet.");

        if (!affected || !power.concentrationRequired) return;

        //Untargeted concentration powers (Object Reading) hold the placeholder on the manifester
        Unit holder = target ?? ctx.attacker;
        var placeholder = new StatusEffect(power.DisplayName, 0)
        {
            isHarmful = holder.isEnemy != ctx.attacker.isEnemy
        };

        var applied = holder.AddEffect(placeholder);
        if (applied != null) ctx.appliedEffects.Add(applied);
    }

    public List<Unit> GetAllUnits()
    {
        return manager.GetAllUnits();
    }

    public void RemoveFromEncounter(Unit unit)
    {
        //Planning treats removal as defeat
        if (isSimulation)
        {
            simUnits[unit].currentHP = unit.GetDeathThreshold();
            return;
        }

        manager.RemoveFromEncounter(unit);
    }

    //Death effects: the target dies outright
    public void KillUnit(Unit target)
    {
        if (target == null || IsUnitDead(target)) return;

        if (isSimulation)
        {
            simUnits[target].currentHP = target.GetDeathThreshold();
            return;
        }

        target.Kill();
    }

    public int GetCurrentHP(Unit unit) => isSimulation ? simUnits[unit].currentHP : unit.currentHP;

    //Drops a living target straight to -1 HP and dying (Psychic Crush)
    public void DropToDying(Unit target)
    {
        if (target == null || IsUnitDead(target)) return;

        if (isSimulation)
        {
            simUnits[target].currentHP = Mathf.Min(simUnits[target].currentHP, -1);
            return;
        }

        if (target.isInvulnerableTarget)
        {
            CombatLog.Add($"[Target] {target.unitName}: would drop to -1 HP and dying — ignored, training target.");
            return;
        }

        if (target.currentHP <= -1) return;

        target.currentHP = -1;

        //Units without dying rules (general enemies) are dead at -1: Kill() runs OnDeath -> ProcessDefeat
        if (target.IsDead())
        {
            target.Kill();
            return;
        }

        if (!target.CanAct()) target.EndConcentration("incapacitated");
        target.OnHealthChanged?.Invoke(target);
        HandleUnitDying(target);
    }

    void HandleUnitDeath(Unit unit, Unit attacker = null)
    {
        // Frightful Presence trigger
        if (attacker != null)
        {
            foreach (var effect in attacker.activeEffects)
            {
                if (effect is FrightfulPresenceEffect fp)
                {
                    fp.TriggerOnKill(attacker, GetAllUnits(), this);
                    break;
                }
            }
        }

        //Removal, loot and incapacitation run from Unit.OnDeath (CombatManager.ProcessDefeat)
        manager.ProcessDefeat(unit);
    }

    void HandleUnitDying(Unit unit)
    {
        //OnlyApply DyingState once, a second hit on an already dying unit just deals HP loss
        if (!unit.IsDying()) return;

        if (!unit.activeEffects.Exists(e => e is DyingState))
        {
            unit.RemoveEffect<DisabledState>();
            unit.AddEffect(new DyingState());
        }
    }

    void HandleUnitDisabled(Unit unit)
    {
        if (!unit.activeEffects.Exists(e => e is DisabledState))
        {
            unit.AddEffect(new DisabledState());
        }
    }

    //d20 Disabled: a standard (strenuous) action deals 1 damage after it completes, dropping the unit to -1 and dying.
    //Moving alone is free. No damage if the unit is no longer at 0 HP (healed itself, or hit by an OA mid-action).
    //Direct HP loss, not TakeDamage: DR and temp HP don't stop exertion.
    void ApplyDisabledExertion(CombatAction action)
    {
        Unit unit = action.source;

        if (!unit.IsDisabled()) return;
        if (!action.definition.consumesCategories.Contains(ActionDefinition.ActionCategory.Standard)) return;

        unit.currentHP -= 1;
        CombatLog.Add($"{unit.unitName} strains while disabled and takes 1 damage. HP: {unit.currentHP}");

        if (!unit.CanAct()) unit.EndConcentration("incapacitated");
        unit.OnHealthChanged?.Invoke(unit);
        HandleUnitDying(unit);

        //The exertion damage is this round's dying HP loss (DyingState skips its next end-phase tick)
        if (unit.activeEffects.Find(e => e is DyingState) is DyingState dying)
            dying.skipNextHPLoss = true;
    }

    public void ResolveMove(ActionContext ctx)
    {
        //Debug.Log($"Action: {ctx.actionId}, isMovement: {ctx.isMovement}");

        if (!ctx.movePosition.HasValue) return;

        Vector2Int newPos = ctx.movePosition.Value;

        if (!GridManager.Instance.IsWithinBounds(newPos))
        {
            CombatLog.Add("Invalid move (out of bounds)");
            return;
        }

        //Planning simulation: place the unit directly on its destination (no truncation)
        if (isSimulation)
        {
            if (IsTileOccupied(newPos, ctx.action.source)) return;

            var simUnit = simUnits[ctx.attacker];
            simUnit.position = newPos;
            return;
        }

        //Second leg of a chained move: already walked with the first leg (TryResolveChainedMove)
        if (ctx.action.chainedIntoPreviousMove) return;
        Unit mover = ctx.action.source;
        Vector2Int startPos = mover.position;
        Vector2Int destination = newPos;
        string stopReason = null;

        //Movement resolution (GDD 4.8.5): the path is recalculated from the unit's actual position (ExecuteMovePath),
        //so any valid route within budget is used. A destination that is occupied or out of reach becomes the
        //reachable tile closest to it (ties: shorter path); if none is closer than the current tile, the unit stays put
        Dictionary<Vector2Int, int> reachable = MovementResolver.GetReachableTileCosts(mover, this);
        //Chained moves: an occupied tile the unit can pass through is a waypoint when its next action is another move
        if (!reachable.ContainsKey(newPos) && TryResolveChainedMove(ctx.action, mover, startPos, newPos)) return;
        if (!reachable.ContainsKey(newPos))
        {
            stopReason = IsTileOccupied(newPos, mover) ? "destination occupied" : "out of reach";

            Vector2Int? closest = MovementResolver.FindClosestTile(reachable, newPos,
                DistanceUtility.MovementCostDistance(startPos, newPos));

            if (!closest.HasValue)
            {
                mover.provokeImmunity = false; //ExecuteMovePath normally clears it
                CombatLog.Add($"{mover.unitName} stays at {startPos}: stopped short of {newPos} ({stopReason}).");
                return;
            }

            destination = closest.Value;
        }

        var walked = new List<Vector2Int>();

        if (!MovementResolver.ExecuteMovePath(mover, destination, this, walked))
            CombatLog.Add($"{mover.unitName} can't reach {destination} and stays at {mover.position}.");
        else if (mover.position != destination)
            CombatLog.Add($"{mover.unitName} moved from {startPos} to {mover.position}, stopped before reaching {destination} [path {string.Join(" → ", walked)}]");
        else if (stopReason != null)
            CombatLog.Add($"{mover.unitName} moved from {startPos} to {destination}, stopped short of {newPos} ({stopReason}) [path {string.Join(" → ", walked)}]");
        else
            CombatLog.Add($"{mover.unitName} moved from {startPos} to {destination} [path {string.Join(" → ", walked)}]");

        mover.tilesMovedThisRound += DistanceUtility.PathCost(startPos, walked);
    }

    //Chained moves (GDD 4.8.5): when the unit's next action this round is another move, a tile it can pass through but
    //not stop on (an ally, or an enemy 3+ size categories apart) is a waypoint. Both moves resolve as one continuous
    //walk, each leg with its own movement, so the unit never stops on an occupied tile. The second leg's destination
    //uses the closest-reachable-tile rule from the waypoint. False = no chain: the first move resolves normally
    bool TryResolveChainedMove(CombatAction firstLeg, Unit mover, Vector2Int startPos, Vector2Int waypoint)
    {
        CombatAction secondLeg = GetNextResolvingAction(firstLeg);
        if (secondLeg == null || !secondLeg.definition.IsMove() || !secondLeg.movePosition.HasValue) return false;

        Unit occupant = GetUnitAt(waypoint);
        if (occupant == null || occupant == mover) return false; //out of reach rather than occupied: no waypoint

        List<Vector2Int> firstPath = MovementResolver.GetPath(mover, waypoint, this);
        if (firstPath.Count == 0) return false; //can't reach the waypoint even passing through

        Vector2Int finalTarget = secondLeg.movePosition.Value;
        Vector2Int destination = finalTarget;
        string stopReason = null;

        Dictionary<Vector2Int, int> reachable = MovementResolver.GetReachableTileCosts(mover, this, waypoint);
        if (!reachable.ContainsKey(finalTarget))
        {
            stopReason = IsTileOccupied(finalTarget, mover) ? "destination occupied" : "out of reach";

            Vector2Int? closest = MovementResolver.FindClosestTile(reachable, finalTarget,
                DistanceUtility.MovementCostDistance(waypoint, finalTarget));
            if (!closest.HasValue) return false; //the walk would end on the waypoint

            destination = closest.Value;
        }

        List<Vector2Int> secondPath = MovementResolver.GetPath(mover, destination, this, waypoint);
        if (secondPath.Count == 0) return false;

        secondLeg.chainedIntoPreviousMove = true;

        List<Vector2Int> path = new List<Vector2Int>(firstPath);
        path.AddRange(secondPath);
        var walked = new List<Vector2Int>();

        MovementResolver.WalkPath(mover, path, this, walked);

        string through = $"through {occupant.unitName} at {waypoint} (two moves as one walk)";
        if (mover.position != destination)
            CombatLog.Add($"{mover.unitName} moved from {startPos} to {mover.position} {through}, stopped before reaching " +
                          $"{destination} [path {string.Join(" → ", walked)}]");
        else if (stopReason != null)
            CombatLog.Add($"{mover.unitName} moved from {startPos} to {destination} {through}, stopped short of " +
                          $"{finalTarget} ({stopReason}) [path {string.Join(" → ", walked)}]");
        else
            CombatLog.Add($"{mover.unitName} moved from {startPos} to {destination} {through} " +
                          $"[path {string.Join(" → ", walked)}]");

        mover.tilesMovedThisRound += DistanceUtility.PathCost(startPos, walked);
        return true;
    }

    //The same unit's next action in this round's resolution order (reactions excluded). Null if none, or if the
    //action isn't part of this round's plan (OAs)
    CombatAction GetNextResolvingAction(CombatAction action)
    {
        if (resolvingActions == null) return null;

        int index = resolvingActions.IndexOf(action);
        if (index < 0) return null;

        for (int i = index + 1; i < resolvingActions.Count; i++)
        {
            CombatAction next = resolvingActions[i];
            if (next.source == action.source && !next.isReaction) return next;
        }

        return null;
    }

    void ApplyPreActionEffects(ActionContext ctx)
    {
        List<StatusEffect> effects = CollectEffects(ctx);

        effects.Sort((a, b) => b.Priority.CompareTo(a.Priority));

        foreach (var effect in effects)
        {
            int before = ctx.modifiedDamage;
            effect.OnBeforeAction(ctx);
            ctx.AddDamagePart(effect.effectName, ctx.modifiedDamage - before);
        }
    }

    //Before the attack roll: effects that change the roll itself (Coordinated Fire's +2). Execution phase only,
    //so one-shot effects are spent once, not in every planning replay
    void ApplyPreAttackEffects(ActionContext ctx)
    {
        if (isSimulation) return;

        //Shared passive instances can be collected from both attacked and target: run each once
        var effects = new List<StatusEffect>(new HashSet<StatusEffect>(CollectEffects(ctx)));
        effects.Sort((a, b) => b.Priority.CompareTo(a.Priority));

        foreach (var effect in effects)
            effect.OnBeforeAttackRoll(ctx);
    }

    void ApplyPostActionEffects(ActionContext ctx)
    {
        //Rolls happen once, in the execution phase only
        if (isSimulation) return;

        //Class passive effects are shared instances and can be collected from both attacker and target: run each once
        var effects = new List<StatusEffect>(new HashSet<StatusEffect>(CollectEffects(ctx)));

        effects.Sort((a, b) => b.Priority.CompareTo(a.Priority));

        foreach (var effect in effects)
        {
            effect.OnAfterAction(ctx);
        }
    }

    //Target re-check at resolution (GDD 4.8.5): the planning target rules (ActionValidator.CheckUnitTarget /
    //CheckGroundTarget) against live positions. Real resolution only, planned actions only, before any cost is paid.
    //True = the action goes ahead, as planned or retargeted (a retargeted action pays its normal costs).
    //False = no valid target (unit or tile; Break Window never retargets): the action converts to Defend
    bool ConfirmTargetAtResolution(CombatAction action)
    {
        //Brutal Strike: needs 2+ tiles actually moved this round (planning only checked the planned distance).
        //Converts straight to Defend: a retarget would still be a Brutal Strike without the move
        if (action.definition.actionID == ActionIds.BrutalStrike &&
            action.source.tilesMovedThisRound < ActionValidator.BrutalStrikeMinMoveTiles)
        {
            CombatLog.Add($"{action.source.unitName} moved {action.source.tilesMovedThisRound} tile(s) this round; " +
                          $"Brutal Strike needs {ActionValidator.BrutalStrikeMinMoveTiles}. " +
                          $"{action.source.unitName} defends instead (+2 Defense).");
            ApplyDefendFallback(action.source);
            return false;
        }

        ActionValidator.TargetFailure failure = GetResolutionTargetFailure(action);
        if (failure == ActionValidator.TargetFailure.None) return true;

        string invalid = $"{action.source.unitName}: {DescribeTarget(action)} is no longer a valid target " +
                         $"({DescribeTargetFailure(failure)}).";

        if (!action.definition.IsGroundTargeted())
        {
            Unit newTarget = FindRetarget(action);
            if (newTarget != null)
            {
                CombatLog.Add($"{invalid} Retargeting to {newTarget.unitName}.");
                action.target = newTarget;
                return true;
            }
        }
        else
        {
            Vector2Int? newTile = FindGroundRetarget(action);
            if (newTile.HasValue)
            {
                CombatLog.Add($"{invalid} Retargeting to tile {newTile.Value}.");
                action.movePosition = newTile;
                return true;
            }
        }

        //No valid target: convert to Defend (no costs paid; the converted action still counts for Disabled exertion)
        CombatLog.Add($"{invalid} No valid target for {action.definition.DisplayName}. " +
                      $"{action.source.unitName} defends instead (+2 Defense).");
        ApplyDefendFallback(action.source);
        return false;
    }

    //Automatic retarget (GDD 4.8.5): units that pass the shared target check from the acting unit's current
    //position. Order: nearest (movement-cost distance), then HP (ActionDefinition.retargetHP), then random.
    //The acting unit itself is only the final fallback, when no other unit qualifies. Null = no valid candidate
    Unit FindRetarget(CombatAction action)
    {
        Unit source = action.source;
        ActionDefinition def = action.definition;
        Vector2Int from = GetPosition(source);
        bool lowestHPFirst = def.PrefersLowestHPOnRetarget;

        Unit best = null;
        int bestDistance = 0, bestHP = 0, bestRoll = 0;

        foreach (Unit candidate in manager.GetAllUnits())
        {
            if (candidate == source || candidate == action.target) continue;
            if (ActionValidator.CheckUnitTarget(source, def, candidate, this) != ActionValidator.TargetFailure.None)
                continue;

            int distance = DistanceUtility.MovementCostDistance(from, GetPosition(candidate));
            int hp = GetCurrentHP(candidate);
            int roll = Random.Range(0, 10000); //random last tie-break: highest roll wins

            bool better;
            if (best == null) better = true;
            else if (distance != bestDistance) better = distance < bestDistance;
            else if (hp != bestHP) better = lowestHPFirst ? hp < bestHP : hp > bestHP;
            else better = roll > bestRoll;

            if (better)
            {
                best = candidate;
                bestDistance = distance;
                bestHP = hp;
                bestRoll = roll;
            }
        }

        //Final fallback: the acting unit itself, when it passes the shared target check (ally actions, range permitting)
        if (best == null &&
            ActionValidator.CheckUnitTarget(source, def, source, this) == ActionValidator.TargetFailure.None)
            best = source;

        return best;
    }

    //Ground-target retarget (GDD 4.8.5): the valid tile closest to the original tile, in range from the acting unit's
    //current position (ties: closer to the acting unit). Same closest-valid-tile helper as movement.
    //Break Window never retargets: only the planned window qualifies. Null = no valid tile
    Vector2Int? FindGroundRetarget(CombatAction action)
    {
        if (!action.movePosition.HasValue || action.definition.actionID == ActionIds.BreakWindow) return null;

        GridManager grid = GridManager.Instance;
        Vector2Int from = GetPosition(action.source);
        var candidates = new Dictionary<Vector2Int, int>();

        for (int x = 0; x < grid.width; x++)
        {
            for (int y = 0; y < grid.height; y++)
            {
                Vector2Int tile = new Vector2Int(x, y);
                if (ActionValidator.CheckGroundTarget(action.source, action.definition, tile, this) ==
                    ActionValidator.TargetFailure.None)
                    candidates[tile] = DistanceUtility.MovementCostDistance(from, tile);
            }
        }

        return MovementResolver.FindClosestTile(candidates, action.movePosition.Value);
    }

    //Defend fallback (GDD 4.8.5): the converted action doesn't execute and pays nothing (no PP, material component,
    //class resource, use or cooldown: ExecuteAction and OnResolved never run). The unit gains ActionIds.DefendFallback's
    //+2 dodge Defense until the end phase. A converted concentration power never starts; a maintained one continues
    void ApplyDefendFallback(Unit unit)
    {
        ActionDefinition defend = ActionDatabase.Definitions[ActionIds.DefendFallback];
        ActionContext ctx = new ActionContext
        {
            attacker = unit,
            finalTarget = unit,
            definition = defend,
            logRolls = true
        };
        new GenericAction(defend).Execute(ctx, this);
    }

    //Which shared target rule a planned action now fails, from the acting unit's current position. None = valid,
    //or the action has nothing to re-check (moves resolve through ResolveMove; Self and untargeted actions)
    ActionValidator.TargetFailure GetResolutionTargetFailure(CombatAction action)
    {
        var def = action.definition;

        if (def.IsMove()) return ActionValidator.TargetFailure.None;

        if (def.IsGroundTargeted())
        {
            if (!action.movePosition.HasValue) return ActionValidator.TargetFailure.Ineligible;
            return ActionValidator.CheckGroundTarget(action.source, def, action.movePosition.Value, this);
        }

        if (!def.requiresTarget || def.targetType == TargetType.Self || def.targetType == TargetType.None)
            return ActionValidator.TargetFailure.None;

        return ActionValidator.CheckUnitTarget(action.source, def, action.target, this);
    }

    static string DescribeTarget(CombatAction action)
    {
        if (action.target != null) return action.target.unitName;
        return action.movePosition.HasValue ? $"tile {action.movePosition.Value}" : "its target tile";
    }

    static string DescribeTargetFailure(ActionValidator.TargetFailure failure)
    {
        switch (failure)
        {
            case ActionValidator.TargetFailure.Down:          return "down";
            case ActionValidator.TargetFailure.OutOfRange:    return "out of range";
            case ActionValidator.TargetFailure.NoLineOfSight: return "no line of sight";
            case ActionValidator.TargetFailure.NotDetected:   return "not detected";
            default:                                          return "no longer eligible";
        }
    }

    ActionContext BuildContext(CombatAction action)
    {
        return new ActionContext
        {
            attacker = action.source,
            originalTarget = action.target,
            finalTarget = action.target,

            baseDamage = 0,
            modifiedDamage = 0,

            action = action,
            temporaryEffects = action.temporaryEffects,
            definition = action.definition,
            isMaximized = action.maximize,
            logRolls = !isSimulation
        };
    }

    public void ApplyFinalResult(ActionContext ctx)
    {
        if (ctx.finalTarget == null) return;

        if (IsUnitDead(ctx.finalTarget)) return;

        int damage = Mathf.RoundToInt(ctx.modifiedDamage);

        if (isSimulation)
        {
            var simTarget = simUnits[ctx.finalTarget];

            ctx.simulatedDamage = damage;

            int prevHP = simTarget.currentHP;
            simTarget.currentHP -= damage;

            int deathThreshold = ctx.finalTarget.GetDeathThreshold();
            ctx.willKillTarget = prevHP > deathThreshold && simTarget.currentHP <= deathThreshold;
            return;
        }

        var target = ctx.finalTarget;

        int prev = target.currentHP;
        int damageReduction = target.GetDamageReduction(); //read before the hit (it can discharge Inertial Barrier)

        target.TakeDamage(damage);

        int actual = prev - target.currentHP;

        //Say why a hit did less than rolled: DR, Kinetic Absorption or temporary HP (temp HP also logs its own line).
        //Invulnerable training targets print their own breakdown.
        string reduction = "";
        if (actual < damage && !target.isInvulnerableTarget)
            reduction = damageReduction > 0
                ? $" ({damage} before DR {damageReduction})"
                : $" ({damage} before reduction)";

        CombatLog.Add($"{target.unitName} takes {actual} damage{reduction}. HP: {target.currentHP}");

        //Massive damage (d20 Modern): a single hit at or above the threshold that leaves the target above 0 HP
        //forces a Resolve save, DC 15. Failure drops it straight to -1 HP and dying.
        //A hit that already took the target to 0 or lower skips the check
        if (actual >= target.GetMassiveDamageThreshold() && target.currentHP > 0)
        {
            var saveRoll = target.RollSave(Unit.SaveType.Resolve);
            CombatLog.Add($"{target.unitName} massive damage check: rolled {saveRoll} vs DC 15", saveRoll.Record(15));

            if (saveRoll < 15)
            {
                if (target.isInvulnerableTarget)
                {
                    CombatLog.Add($"[Target] {target.unitName}: fails massive damage save — would drop to -1 HP and dying (ignored, training target).");
                }
                else
                {
                    target.currentHP = -1;
                    CombatLog.Add($"{target.unitName} fails massive damage save — drops to -1 HP!");

                    //General enemies (no dying rules) are dead at -1: Kill() fires OnDeath, which removes the
                    //unit's model and label and runs the defeat path (same as DropToDying)
                    if (target.IsDead())
                    {
                        target.Kill();
                    }
                    else
                    {
                        if (!target.CanAct()) target.EndConcentration("incapacitated");
                        target.OnHealthChanged?.Invoke(target);
                    }
                }
            }
        }

        //Rampage and Savage Momentum: this hit dropped the target (dead, or from above 0 HP to 0 or below)
        ctx.droppedTarget = target.IsDead() || (prev > 0 && target.currentHP <= 0);

        if (target.IsDead())
        {
            HandleUnitDeath(target, ctx.attacker);
        }
        else if (target.IsDying())
        {
            HandleUnitDying(target);
        }
        else if (target.IsDisabled())
        {
            HandleUnitDisabled(target);
        }
    }

    List<StatusEffect> CollectEffects(ActionContext ctx)
    {
        List<StatusEffect> allEffects = new List<StatusEffect>();

        //Runtime effects
        if (ctx.attacker != null)
            allEffects.AddRange(ctx.attacker.activeEffects);

        if (ctx.finalTarget != null)
            allEffects.AddRange(ctx.finalTarget.activeEffects);

        //Source-based effects
        if (ctx.attacker != null)
        {
            foreach (var source in ctx.attacker.effectSources)
            {
                allEffects.AddRange(source.GetEffects(ctx.attacker));
            }
        }

        if (ctx.finalTarget != null)
        {
            foreach (var source in ctx.finalTarget.effectSources)
            {
                allEffects.AddRange(source.GetEffects(ctx.finalTarget));
            }
        }

        //Temporary effects
        if (ctx.temporaryEffects != null)
            allEffects.AddRange(ctx.temporaryEffects);

        return allEffects;
    }

    bool ResolveHit(ActionContext ctx)
    {
        if (ctx.finalTarget == null) return false;

        int roll = Random.Range(1, 21);

        var attackType = ctx.definition.attackType;

        int accuracy = 0;

        switch (attackType)
        {
            case ActionDefinition.AttackType.Melee:
                accuracy = ctx.attacker.GetAccuracy(true);
                break;

            case ActionDefinition.AttackType.Ranged:
                accuracy = ctx.attacker.GetAccuracy(false);
                break;

            default:
                Debug.LogWarning($"ResolveHit called with non-attack action: {ctx.definition.actionID}");
                return false;
        }

        if (ctx.attacker.sourceCharacterData != null &&
            ctx.attacker.sourceCharacterData.HasItemEquipped(EquipmentSlot.MainHand))
        {
            ItemInstance weaponInstance = ctx.attacker.sourceCharacterData.GetEquippedItem(EquipmentSlot.MainHand);

            var weapon = weaponInstance != null ? ItemDatabase.Get(weaponInstance.definitionId) : null;
            if (weapon != null)
            {
                //M32 (D4): proficient if any of the character's classes lists the weapon. Classless units aren't checked,
                //as before. TEMP: moves onto the proficiency feats in M34
                var classIds = ctx.attacker.sourceCharacterData.GetClassesInOrder();
                if (classIds.Count > 0 &&
                    !classIds.Exists(id => ClassDatabase.Get(id)?.IsProficientWith(weapon.weaponTag) == true))
                {
                    accuracy -= 4;
                    CombatLog.Add($"{ctx.attacker.unitName} is not proficient with {weapon.displayName} (-4 accuracy)");
                }
            }
        }

        //BAB from class progression (players) or progression profile + statBonuses (enemies), same source Volley Fire uses
        int bab = ctx.attacker.GetBAB();

        int attackTotal = roll + accuracy + bab + ctx.attackRollModifier;

        int defense = ctx.finalTarget.GetDefense();

        bool isMeleeAttack = attackType == ActionDefinition.AttackType.Melee;

        //d20: a natural 1 always misses, a natural 20 always hits (critical threats are deferred until criticals exist)
        bool hit = roll == 20 || (roll != 1 && attackTotal >= defense);

        //M33: the attack roll in the player log, with its parts as a record: the d20, the attack bonus (BAB included),
        //what accuracy carried beyond it (the weapon proficiency penalty) and situational modifiers
        if (!isSimulation)
        {
            var record = new StatBreakdown($"{ctx.attacker.unitName}'s attack roll");
            record.AddBase("d20", roll);

            var bonus = StatBreakdowns.Attack(ctx.attacker, isMeleeAttack);
            record.AddLines(bonus);

            int notProficient = accuracy + bab - bonus.total;
            if (notProficient != 0) record.AddPart("Not proficient", notProficient);
            if (ctx.attackRollModifier != 0) record.AddPart("Situational", ctx.attackRollModifier);
            record.total = attackTotal;

            record.SetVersus($"{ctx.finalTarget.unitName}'s Defense" + (ctx.finalTarget.IsFlatFooted ? " (flat-footed)" : ""),
                             defense, StatBreakdowns.Defense(ctx.finalTarget),
                             (hit ? "hit" : "miss") +
                             (roll == 20 ? " (natural 20: automatic hit)" : roll == 1 ? " (natural 1: automatic miss)" : ""));

            CombatLog.Add($"{ctx.attacker.unitName} attacks {ctx.finalTarget.unitName}: {attackTotal} vs Defense {defense} " +
                          $"— {(hit ? "hit" : "miss")}", record);
        }

        //Miss chance: rolled only on a hit; the attacker's and target's sources don't stack, highest applies.
        //Every roll is logged with its source, whether it turns the hit into a miss or not
        if (hit)
        {
            int outgoing = ctx.attacker.GetMissChance(true, out string outgoingSource);
            int incoming = ctx.finalTarget.GetMissChance(false, out string incomingSource);

            bool fromAttacker = outgoing >= incoming;
            int missChance = fromAttacker ? outgoing : incoming;

            if (missChance > 0)
            {
                string source = fromAttacker
                    ? $"{ctx.attacker.unitName}'s {ActionDefinition.FormatActionName(outgoingSource)}"
                    : $"{ctx.finalTarget.unitName}'s {ActionDefinition.FormatActionName(incomingSource)}";

                int percentile = Random.Range(1, 101);
                hit = percentile > missChance;

                if (!isSimulation)
                    CombatLog.Add($"Miss chance ({source}, {missChance}%): rolled {percentile} — " +
                                  $"{(hit ? "the hit stands" : "miss")}");
            }
        }

        if (hit)
        {
            if (attackType == ActionDefinition.AttackType.Melee)
                AudioEventBus.Fire(AudioEventIds.Combat.MeleeHit);
            else if (attackType == ActionDefinition.AttackType.Ranged)
                AudioEventBus.Fire(AudioEventIds.Combat.RangedHit);
        }
        else
        {
            if (attackType == ActionDefinition.AttackType.Melee)
                AudioEventBus.Fire(AudioEventIds.Combat.MeleeMiss);
            else if (attackType == ActionDefinition.AttackType.Ranged)
                AudioEventBus.Fire(AudioEventIds.Combat.RangedMiss);
        }

        return hit;
    }

    //One line per hit: base roll, each labelled contributor and the total, before DR and temporary HP
    //(ApplyFinalResult logs those). Anything that changed damage without a label shows as "other"
    void LogDamageBreakdown(ActionContext ctx)
    {
        if (isSimulation) return;

        var parts = new List<string> { $"roll [ {ctx.baseDamage} ]" };
        parts.AddRange(ctx.damageParts);

        int other = ctx.modifiedDamage - ctx.baseDamage - ctx.itemizedDamage;
        if (other != 0) parts.Add($"other [ {other} ]");

        //M33: the same parts as a record, so hovering the line shows them as a breakdown
        var record = new StatBreakdown($"{ctx.attacker.unitName}'s damage");
        record.AddBase("Damage roll", ctx.baseDamage);
        foreach (var (label, amount) in ctx.damagePartValues) record.AddPart(label, amount);
        if (other != 0) record.AddPart("Other", other);
        record.total = ctx.modifiedDamage;
        record.note = "Before damage reduction and temporary HP";

        CombatLog.Add($"{ctx.attacker.unitName} damage: {string.Join(" + ", parts)} = {ctx.modifiedDamage}", record);
    }

    void InitializeDamage(ActionContext ctx)
    {
       int baseDamage = RollBaseDamage(ctx);

        ctx.baseDamage = baseDamage;
        ctx.modifiedDamage += baseDamage;
    }

    int RollBaseDamage(ActionContext ctx)
    {
        //Try to read damage from equipped weapon
        if (ctx.attacker.sourceCharacterData != null &&
            ctx.attacker.sourceCharacterData.HasItemEquipped(EquipmentSlot.MainHand))
        {
            ItemInstance weaponInstance = ctx.attacker.sourceCharacterData.GetEquippedItem(EquipmentSlot.MainHand);

            var weapon = weaponInstance != null ? ItemDatabase.Get(weaponInstance.definitionId) : null;
            if (weapon != null)
            {
                int total = 0;
                for (int i = 0; i < weapon.damageDiceCount; i++)
                    total += ctx.isMaximized ? weapon.damageDiceSides : Random.Range(1, weapon.damageDiceSides + 1);

                total += weapon.damageBonus;
                ctx.damageDice.Add(new Vector2Int(weapon.damageDiceCount, weapon.damageDiceSides));

                if (!isSimulation)
                    CombatLog.Add($"{ctx.attacker.unitName} rolls {weapon.displayName}{(ctx.isMaximized ? " (maximized)" : "")}: {total}");
                return total;
            }
        }

        //Fallback: unarmed strike, die from the unarmed feat chain
        int sides = ctx.attacker.GetUnarmedDamageDie();
        int unarmedRoll = ctx.isMaximized ? sides : Random.Range(1, sides + 1);
        ctx.damageDice.Add(new Vector2Int(1, sides));
        if (!isSimulation)
            CombatLog.Add($"{ctx.attacker.unitName} rolls unarmed (1d{sides}){(ctx.isMaximized ? " (maximized)" : "")}: {unarmedRoll}");
        return unarmedRoll;
    }

    public Unit GetUnitAt(Vector2Int pos)
    {
        if (isSimulation)
        {
            foreach (var kvp in simUnits)
            {
                if (kvp.Value.isDead) continue;
                if (kvp.Value.position == pos) return kvp.Key;
            }
            return null;
        }

        return GridManager.Instance.GetUnitAt(pos);
    }

    void ResolveWindowBreak(ActionContext ctx)
    {
        if (!ctx.action.movePosition.HasValue) return;

        Vector2Int attackerPos = ctx.attacker.position;
        Vector2Int targetPos = ctx.action.movePosition.Value;

        //Must be adjacent
        if (!DistanceUtility.IsAdjacent(attackerPos, targetPos)) return;

        Vector2Int diff = targetPos - attackerPos;

        // Determine edge ownership and which edge to break
        // North edge: owned by the southern tile
        // East edge: owned by the western tile
        if (diff == Vector2Int.up)
        {
            GridManager.Instance.SetWindowBroken(attackerPos, true);
        }
        else if (diff == Vector2Int.down)
        {
            GridManager.Instance.SetWindowBroken(targetPos, true);
        }
        else if (diff == Vector2Int.right)
        {
            GridManager.Instance.SetWindowBroken(attackerPos, false);
        }
        else if (diff == Vector2Int.left)
        {
            GridManager.Instance.SetWindowBroken(targetPos, false);
        }

        CombatLog.Add($"{ctx.attacker.unitName} breaks the window at {targetPos}");
    }

    public void ResolveInterruptOAs(List<OARecord> queue)
    {
        //Sort by initiative descending: highest acts first
        queue.Sort((a, b) => b.priority.CompareTo(a.priority));

        foreach (OARecord record in queue)
        {
            //Re-check conditions, earlier OAs in this queue may have changed state
            if (!record.attacker.CanAct()) continue;
            if (!record.attacker.oaState.CanTakeOA()) continue;
            if (record.target.IsDead()) continue;

            //Find the attacker's default melee action
            ActionDefinition meleeAction = record.attacker.GetAllActions()
                .Find(a => a.attackType == ActionDefinition.AttackType.Melee);

            if (meleeAction == null) continue;

            record.attacker.oaState.RecordOA();

            CombatAction oaAction = new CombatAction(
                record.attacker,
                record.target,
                meleeAction,
                manager
            );

            CombatLog.Add($"{record.attacker.unitName} takes an opportunity attack against {record.target.unitName}!");
            AudioEventBus.Fire(AudioEventIds.Combat.OATriggered);
            ExecuteAction(oaAction);
        }
    }

    //Marks planned reaction powers and arms them on their unit for this round
    //Marks planned reactions and arms them on their unit for this round
    void ArmReactions(List<CombatAction> actions)
    {
        foreach (var action in actions)
        {
            if (!action.definition.IsReaction) continue;

            action.isReaction = true;
            if (isSimulation) continue;

            action.source.armedReaction = action;
            if (!action.source.isEnemy)
                CombatLog.Add($"{action.source.unitName} readies {action.definition.DisplayName}.");
        }
    }

    //Fires the reactor's armed reaction if it matches the trigger. Shares the OA counter.
    //Resolves before the triggering attack or effect, so its protection applies to it.
    public void TryFireReaction(Unit reactor, ReactionTrigger trigger, Unit source)
    {
        if (isSimulation || reactor == null) return;

        CombatAction reaction = reactor.armedReaction;
        if (reaction == null || reaction.definition.reactionTrigger != trigger) return;

        if (source != null && source.isEnemy == reactor.isEnemy) return; //hostile sources only
        if (!reactor.CanAct() || reactor.IsActionBlocked()) return;
        if (reactor.oaState != null && !reactor.oaState.CanTakeOA()) return;

        reactor.armedReaction = null;
        reactor.oaState?.RecordOA();

        CombatLog.Add($"{reactor.unitName} reacts with {reaction.definition.DisplayName}!");
        if (reaction.definition is PsionicPowerDefinition)
            AudioEventBus.Fire(AudioEventIds.Combat.PsionicManifest);

        ExecuteAction(reaction);
    }

    //Threateners that would take an attack of opportunity against this action (empty if it doesn't provoke)
    private List<OARecord> CollectProvocationOAs(ActionContext ctx)
    {
        var oaQueue = new List<OARecord>();
        var def = ctx.definition;

        bool isRanged = def.attackType == ActionDefinition.AttackType.Ranged;
        if (!isRanged && !def.provokesOA) return oaQueue;

        //Collect all enemy units threatening the actor's current tile(s)
        List<Unit> threateners = ThreatZoneManager.GetThreateningUnits(
            ctx.attacker.position, isEnemy: !ctx.attacker.isEnemy);

        foreach (Unit threatener in threateners)
        {
            //A threatener that cannot detect the mover cannot take an OA against them.
            if (!DetectionStateManager.CanTarget(threatener, ctx.attacker)) continue;

            //Skip if the threatener is hidden from the target and has not opted
            //in to taking OAs while hidden
            if (DetectionStateManager.Get(ctx.attacker, threatener) == DetectionState.Hidden
                && !threatener.oaState.reactWhileHidden)
                continue;

            if (threatener.oaState.CanTakeOA())
                oaQueue.Add(new OARecord(threatener, ctx.attacker, ctx.attacker.position));
        }

        return oaQueue;
    }

    private void CheckActionProvocation(ActionContext ctx)
    {
        var oaQueue = CollectProvocationOAs(ctx);
        if (oaQueue.Count > 0)
            ResolveInterruptOAs(oaQueue);
    }

    public void ResolveForcedMove(Unit target, Vector2Int direction, int magnitude)
    {
        if (target == null || target.IsDead()) return;

        // Juggernaut check: reduce displacement if target has JuggernautEffect
        // and the source is not Large or larger (source is the attacker in context)
        foreach (var effect in target.activeEffects)
        {
            if (effect is JuggernautEffect)
            {
                magnitude -= 1; //1 tile = 5 feet per Juggernaut rank
                break;
            }
        }

        if (magnitude <= 0)
        {
            CombatLog.Add($"{target.unitName} resists forced movement (Juggernaut)");
            return;
        }

        Vector2Int destination = target.position + direction * magnitude;

        //Walk back along the displacement path until we find a valid tile
        while (magnitude > 0)
        {
            destination = target.position + direction * magnitude;

            if (GridManager.Instance.IsWithinBounds(destination) &&
                !IsTileOccupied(destination, target))
                break;

            magnitude--;
        }

        if (magnitude <=0)
        {
            CombatLog.Add($"{target.unitName} forced movement blocked");
            return;
        }

        if (isSimulation)
        {
            simUnits[target].position = destination;
            return;
        }

        GridManager.Instance.MoveUnit(target, destination);
        ThreatZoneManager.UpdateUnit(target);
        CombatLog.Add($"{target.unitName} is forced back to {destination}");
    }

    //Returns false if the action is lost: actor killed by an OA,
    //or a psionic concentration check failed (power points stay spent)
    private bool ResolveProvocation(ActionContext ctx, CombatAction action)
    {
        var power = ctx.definition as PsionicPowerDefinition;

        if (power != null)
            AudioEventBus.Fire(AudioEventIds.Combat.PsionicManifest);

        //Synesthesia and similar: manifesting at all requires a concentration check
        if (power != null)
        {
            int manifestDC = ctx.attacker.GetManifestConcentrationDC(power);
            if (manifestDC > 0)
            {
                bool held = false;
                ConcentrationManager.RequestConcentrationCheck(ctx.attacker, manifestDC,
                    success => held = success);
                if (!held) return false;
            }
        }

        //Defensive Manifesting stance: while threatened, a concentration check replaces provoking.
        //Not threatened: nothing to avoid, so no check
        if (power != null &&
            (ctx.attacker.activeEffects.Exists(e => e.effectName == ConcentrationManager.DefensiveManifestingEffectName) ||
             (ctx.attacker.sourceCharacterData != null && ctx.attacker.sourceCharacterData.defensiveManifesting)) &&
            CollectProvocationOAs(ctx).Count > 0)
        {
            bool defensiveSuccess = false;
            ConcentrationManager.RequestDefensiveCheck(ctx.attacker, power.powerLevel,
                success => defensiveSuccess = success);
            return defensiveSuccess;
        }

        int hpBefore = ctx.attacker.currentHP;

        CheckActionProvocation(ctx);

        //Killed or dropped to dying by an OA: the action is lost
        if (!ctx.attacker.CanAct())
        {
            if (!ctx.attacker.IsDead())
                CombatLog.Add($"{ctx.attacker.unitName} collapses before completing {ctx.definition.DisplayName}.");
            return false;
        }

        //Damaged while manifesting: concentration check or the power is lost
        int damageTaken = hpBefore - ctx.attacker.currentHP;
        if (power != null && damageTaken > 0)
        {
            bool held = false;
            ConcentrationManager.RequestDamagedCheck(ctx.attacker, damageTaken, power.powerLevel,
                success => held = success);
            return held;
        }

        return true;
    }
}