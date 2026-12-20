using UnityEngine;
using System.Collections.Generic;

//Why an action can't be planned right now (M33 3.3): the one check the action bar greys buttons with, and the reason
//its tooltip shows. Null = available. Covers ActionValidator's checks that don't depend on a target; the validator
//still runs at planning and resolution
public static class ActionAvailability
{
    //planned: this unit's actions already planned this round. maximizeArmed: Maximize Power is armed for the unit
    public static string GetUnavailableReason(Unit unit, ActionDefinition action, List<CombatAction> planned,
                                              bool maximizeArmed)
    {
        if (unit.IsActionBlocked()) return "Can't act right now";

        int maxUses = action.GetUsesPerCombat(unit);
        if (maxUses > 0 && unit.GetCombatUses(action) >= maxUses)
            return $"No uses left this combat ({maxUses}/{maxUses} used)";

        //CombatCooldown (-1) = used this combat; above 0 = rounds until it can be used again
        if (unit.cooldowns.TryGetValue(action, out int cooldown) && cooldown != 0)
            return cooldown < 0 ? "Already used this combat"
                : $"Usable again in {cooldown} {(cooldown == 1 ? "round" : "rounds")}";

        if (action.actionID == ActionIds.BrutalStrike &&
            ActionValidator.GetPlannedMoveDistance(unit, planned, null) < ActionValidator.BrutalStrikeMinMoveTiles)
            return $"Needs a planned move of {ActionValidator.BrutalStrikeMinMoveTiles} or more tiles first";

        if (action.actionID == ActionIds.KnockoutPunch && !unit.IsUnarmed())
            return "Unarmed attacks only";

        //Class resources are spent at resolution: count what earlier planned actions already commit (ActionValidator)
        int cost = unit.GetEffectiveResourceCost(action);
        if (cost > 0)
        {
            int committed = 0;
            foreach (var prior in planned)
                if (prior.definition.resourceId == action.resourceId)
                    committed += unit.GetEffectiveResourceCost(prior.definition);

            if (!unit.HasResource(action.resourceId, committed + cost))
            {
                var pool = unit.GetResource(action.resourceId);
                string name = pool != null ? pool.definition.displayName : SourceNames.Get(action.resourceId);
                int left = pool != null ? pool.current - committed : 0;
                return $"Not enough {name} ({left} left after planned actions, {cost} needed)";
            }
        }

        if (action is PsionicPowerDefinition power)
        {
            ActionValidator.GetCommittedPowerPoints(unit, planned, null, out int committedPP, out int committedFreeUses);

            var check = AugmentationProcessor.Validate(unit, power, null, committedPP, committedFreeUses);
            if (!check.isValid) return check.failureReason;

            if (maximizeArmed)
            {
                if (!power.hasVariableDice) return "Maximize Power only affects powers that roll dice";

                var maximized = AugmentationProcessor.Validate(unit, power, null, committedPP, committedFreeUses,
                    maximized: true);
                if (!maximized.isValid) return "Maximized: " + maximized.failureReason;
            }
        }

        return null;
    }
}