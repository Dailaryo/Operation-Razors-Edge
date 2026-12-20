using System.Collections.Generic;
using UnityEngine;

public class CascadeBurstEffect : IActionEffect, IRulesTextSource
{
    private const string DcClass = ClassIds.Technosavant;
    private const StatType DcAbility = StatType.Cognition;
    public void Execute(ActionContext ctx, CombatResolver resolver)
    {
        if (resolver.IsSimulation) return;

        if (ctx.attacker == null) return;

        int dc = ctx.attacker.GetClassFeatureDC(DcClass, DcAbility); //Class feature DC: Technosavant level
        var dcParts = StatBreakdowns.ClassFeatureDC(ctx.attacker, DcClass, DcAbility, "Cascade Burst DC"); //M33: for the log records

        foreach (Unit unit in resolver.GetAllUnits())
        {
            if (resolver.IsUnitDead(unit)) continue;
            if (unit.isEnemy == ctx.attacker.isEnemy) continue;

            int dist = DistanceUtility.MovementCostDistance(
                ctx.attacker.position, resolver.GetPosition(unit));

            if (dist > 4) continue;

            var saveTotal = unit.RollSave(Unit.SaveType.Focus);

            if (saveTotal < dc)
            {
                if (!resolver.IsSimulation)
                {
                    unit.AddEffect(new CascadeBurstDebuffEffect());
                    CombatLog.Add($"{unit.unitName} is disrupted by Cascade Burst.", saveTotal.Record(dc, dcParts));
                }
            }
            else
            {
                CombatLog.Add($"{unit.unitName} resists Cascade Burst.", saveTotal.Record(dc, dcParts));
            }
        }
    }

    //M33: {dc} in the rules text, from the same class and ability Execute uses
    public void AddRulesValues(RulesValues values)
    {
        values.AddClassFeatureDC("dc", DcClass, DcAbility, "Cascade Burst DC");
    }
}