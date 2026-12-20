using UnityEngine;

public class JuggernautGroundbreakerEffect : IActionEffect, IRulesTextSource
{
    private const string DcClass = ClassIds.Dreadnought;
    private const StatType DcAbility = StatType.Power;
    public void Execute(ActionContext ctx, CombatResolver resolver)
    {
        if (resolver.IsSimulation) return;

        if (ctx.attacker == null) return;

        int dc = ctx.attacker.GetClassFeatureDC(DcClass, DcAbility); //M32: Dreadnought level
        var dcParts = StatBreakdowns.ClassFeatureDC(ctx.attacker, DcClass, DcAbility, "Groundbreaker DC"); //M33: for the log records

        foreach (Unit unit in resolver.GetAllUnits())
        {
            if (resolver.IsUnitDead(unit)) continue;
            if (unit.isEnemy == ctx.attacker.isEnemy) continue;

            int dist = DistanceUtility.MovementCostDistance(
                resolver.GetPosition(ctx.attacker),
                resolver.GetPosition(unit));

            if (dist > 1) continue;

            var saveRoll = unit.RollSave(Unit.SaveType.Resolve);
            CombatLog.Add($"{unit.unitName} Groundbreaker save: {saveRoll} vs DC {dc}", saveRoll.Record(dc, dcParts));

            if (saveRoll < dc)
            {
                if (!resolver.IsSimulation)
                {
                    // TODO: Replace with ProneEffect when authored (M22)
                    unit.AddEffect(new SlowedEffect());
                    CombatLog.Add($"{unit.unitName} is knocked prone by Groundbreaker!");
                }
            }
            else
            {
                CombatLog.Add($"{unit.unitName} resists Groundbreaker.");
            }
        }
    }

    //M33: {dc} in the rules text, from the same class and ability Execute uses
    public void AddRulesValues(RulesValues values)
    {
        values.AddClassFeatureDC("dc", DcClass, DcAbility, "Groundbreaker DC");
    }
}
