using System.Collections.Generic;
using UnityEngine;

public class GridCollapseEffect : IActionEffect, IRulesTextSource
{
    private const string DcClass = ClassIds.Technosavant;
    private const StatType DcAbility = StatType.Cognition;
    public void Execute(ActionContext ctx, CombatResolver resolver)
    {
        if (ctx.attacker == null || resolver.IsSimulation) return;

        ctx.attacker.SetCooldown(ctx.definition, Unit.CombatCooldown);

        var enemies = new List<Unit>();

        foreach (Unit unit in resolver.GetAllUnits())
        {
            if (resolver.IsUnitDead(unit)) continue;
            if (unit.isEnemy == ctx.attacker.isEnemy) continue;

            int dist = DistanceUtility.MovementCostDistance(
                ctx.attacker.position, resolver.GetPosition(unit));

            if (dist <= 8) enemies.Add(unit);
        }

        // Sort by distance — target closest 3
        enemies.Sort((a, b) =>
            DistanceUtility.MovementCostDistance(ctx.attacker.position, resolver.GetPosition(a))
            .CompareTo(
            DistanceUtility.MovementCostDistance(ctx.attacker.position, resolver.GetPosition(b))));

        int targets = Mathf.Min(3, enemies.Count);

        int dc = ctx.attacker.GetClassFeatureDC(DcClass, DcAbility); //Class feature DC: Technosavant level
        var dcParts = StatBreakdowns.ClassFeatureDC(ctx.attacker, DcClass, DcAbility, "Grid Collapse DC"); //M33: for the log records

        for (int i = 0; i < targets; i++)
        {
            Unit target = enemies[i];
            var saveTotal = target.RollSave(Unit.SaveType.Focus);
            int margin = dc - saveTotal.total;

            if (saveTotal < dc)
            {
                if (!resolver.IsSimulation)
                {
                    target.AddEffect(new LoseNextActionEffect());
                    CombatLog.Add($"{target.unitName}: Grid Collapse — loses next action.", saveTotal.Record(dc, dcParts));

                    if (margin >= 5)
                    {
                        target.AddEffect(new DiagnosedEffect());
                        CombatLog.Add($"{target.unitName}: Grid Collapse — also Diagnosed.");
                    }
                }
            }
            else
            {
                CombatLog.Add($"{target.unitName} resists Grid Collapse.", saveTotal.Record(dc, dcParts));
            }
        }
    }

    //M33: {dc} in the rules text, from the same class and ability Execute uses
    public void AddRulesValues(RulesValues values)
    {
        values.AddClassFeatureDC("dc", DcClass, DcAbility, "Grid Collapse DC");
    }
}