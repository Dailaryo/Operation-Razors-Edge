using UnityEngine;

public class AcrobaticMovementActionEffect : IActionEffect, IRulesTextSource
{
    public void Execute(ActionContext ctx, CombatResolver resolver)
    {
        //Rolls and results happen once, in the execution phase; planning replays (move highlights, validation) skip them
        if (resolver.IsSimulation) return;

        if (ctx.attacker == null) return;

        //CMD style DC: 10 + threatening unit's Power mod + Agility mod
        //For now uses originalTarget as the threatening unit if present,
        //otherwise defaults to DC 10
        int dc = 10;

        if (ctx.originalTarget != null)
        {
            dc = 10 + ctx.originalTarget.GetModifier(StatType.Power)
                + ctx.originalTarget.GetModifier(StatType.Agility);
        }

        var context = new SkillCheckContext
        {
            checkId = SkillCheckIds.AcrobaticMovementDC,
            attacker = ctx.attacker,
            defender = ctx.originalTarget,
            callerContext = SkillCheckContext.CallerContext.Combat,
            showPreview = false,
            dcOverride = dc,
            onResult = result =>
            {
                if (!result.success) return;
                if (!resolver.IsSimulation)
                    ctx.attacker.provokeImmunity = true;
            }
        };

        SkillCheckExecutor.Execute(context);
    }

    //M33: {dc} in the rules text. It depends on the threatening enemy, so it shows as a formula
    public void AddRulesValues(RulesValues values)
    {
        values.Add("dc", "10 + the threatening enemy's POW and AGI modifiers (10 with no threat)");
    }
}
