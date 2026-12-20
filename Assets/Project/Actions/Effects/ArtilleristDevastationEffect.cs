using UnityEngine;

public class ArtilleristDevastationEffect : IActionEffect, IRulesTextSource
{
    private const string DcClass = ClassIds.Dreadnought;
    private const StatType DcAbility = StatType.Power;
    public void Execute(ActionContext ctx, CombatResolver resolver)
    {
        if (resolver.IsSimulation) return;

        if (ctx.attacker == null || ctx.finalTarget == null) return;

        Vector2Int epicenter = resolver.GetPosition(ctx.finalTarget);

        int level = ctx.attacker.GetClassLevel(ClassIds.Dreadnought); //M32: Dreadnought level (DC and Shaken source level)
        int dc = ctx.attacker.GetClassFeatureDC(DcClass, DcAbility);
        var dcParts = StatBreakdowns.ClassFeatureDC(ctx.attacker, DcClass, DcAbility, "Devastation DC"); //M33: for the log records

        CombatLog.Add($"{ctx.attacker.unitName} calls Devastation on {epicenter}!");

        foreach (Unit unit in resolver.GetAllUnits())
        {
            if (resolver.IsUnitDead(unit)) continue;
            if (unit.isEnemy == ctx.attacker.isEnemy) continue;

            Vector2Int unitPos = resolver.GetPosition(unit);
            int dist = DistanceUtility.MovementCostDistance(epicenter, unitPos);
            if (dist > 5) continue;

            var saveRoll = unit.RollSave(Unit.SaveType.Resolve);
            CombatLog.Add($"{unit.unitName} Devastation save: {saveRoll} vs DC {dc}", saveRoll.Record(dc, dcParts));

            if (saveRoll < dc)
            {
                if (!resolver.IsSimulation)
                {
                    var slowed = new SlowedEffect();
                    slowed.duration = 3;
                    unit.AddEffect(slowed);

                    var shaken = new ShakenEffect();
                    shaken.duration = 3;
                    shaken.sourceLevel = level;
                    unit.AddEffect(shaken);

                    CombatLog.Add($"{unit.unitName} is Slowed and Shaken by Devastation!");
                }
            }
            else
            {
                CombatLog.Add($"{unit.unitName} resists Devastation.");
            }
        }
    }

    //M33: {dc} in the rules text, from the same class and ability Execute uses
    public void AddRulesValues(RulesValues values)
    {
        values.AddClassFeatureDC("dc", DcClass, DcAbility, "Devastation DC");
    }
}
