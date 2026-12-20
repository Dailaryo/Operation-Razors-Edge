using UnityEngine;
using System.Collections.Generic;

public static class SkillCheckExecutor
{
    public static event System.Action<SkillCheckPreviewUI.SkillCheckPreview> OnPreviewRequested;

    public static void Execute(SkillCheckContext context)
    {
        //Step 1: Load definition
        var skillCheck = SkillCheckDatabase.Get(context.checkId);
        if (skillCheck == null) return;

        //Step 2: Validate trained-only gate
        if (!skillCheck.allowUntrained && !SkillResolver.CanAttempt(context.attacker, skillCheck.skill))
        {
            var failResult = new SkillCheckResult
            {
                skill = skillCheck.skill,
                success = false,
                tier = 0
            };
            context.onResult?.Invoke(failResult);
            return;
        }

        //Step 3: Preview
        if (context.showPreview)
        {
            int modifier = SkillResolver.GetSkillTotal(context.attacker, skillCheck.skill);
            int dcModifier = skillCheck.checkMode == SkillCheckDefinition.CheckMode.FixedDC
                ? DifficultySettings.GetSkillCheckDCModifier() : 0;
            int dc = context.dcOverride ?? (skillCheck.fixedDC + dcModifier);

            var preview = new SkillCheckPreviewUI.SkillCheckPreview
            {
                skill = skillCheck.skill,
                skillDisplayName = SkillDatabase.Definitions[skillCheck.skill.ToString()].displayName,
                modifier = modifier,
                dc = dc,
                isOpposed = skillCheck.checkMode == SkillCheckDefinition.CheckMode.Opposed,
                autoSuccess = skillCheck.checkMode == SkillCheckDefinition.CheckMode.FixedDC && modifier >= dc,
                minimumRoll = (skillCheck.checkMode == SkillCheckDefinition.CheckMode.FixedDC && modifier < dc)
                    ?Mathf.Clamp(dc-modifier, 1, 20 ) : 0,
                unit = context.attacker, //M33
                dcParts = DCBreakdown(skillCheck, context.dcOverride), //M33
                description = skillCheck.description
            };

            OnPreviewRequested?.Invoke(preview);
        }

        //Step 4: Roll
        SkillCheckResult result;
        switch (skillCheck.checkMode)
        {
            case SkillCheckDefinition.CheckMode.FixedDC:
                int dc = context.dcOverride ?? (skillCheck.fixedDC + DifficultySettings.GetSkillCheckDCModifier());
                result = SkillResolver.Resolve(context.attacker, skillCheck.skill, dc, skillCheck.allowUntrained);
                break;

            case SkillCheckDefinition.CheckMode.Opposed:
                if (context.defenderTotalOverride.HasValue)
                {
                    //Attacker always rolls (an opposed check has no automatic success); defender total is supplied by caller
                    result = SkillResolver.Resolve(context.attacker, skillCheck.skill, context.defenderTotalOverride.Value,
                                                   allowAutoSuccess: false);
                    result.dc = context.defenderTotalOverride.Value;

                    //Opposed: ties go to the defender (Resolve's success is "meets the DC")
                    result.success = result.total > result.dc;

                    //The defender's side is a saving throw: a natural 20 always saves (the check fails),
                    //a natural 1 always fails (the check succeeds)
                    if (context.defenderNaturalRoll == 20) result.success = false;
                    else if (context.defenderNaturalRoll == 1) result.success = true;
                }
                else
                {
                    result = SkillResolver.ResolveOpposed(
                        context.attacker, skillCheck.skill,
                        context.defender, skillCheck.opposedSkill);
                }
                break;

            default:
                Debug.LogWarning($"[SkillCheckExecutor] CheckMode {skillCheck.checkMode} not handled");
                return;
        }

        //Step 5: Grade tier
        result.tier = 0;
        int highestMet = -1;

        for (int i = 0; i < skillCheck.tiers.Count; i++)
        {
            var t = skillCheck.tiers[i];
            if (t.tier == 0) continue; //Skip failure tier
            if (result.success && result.total >= t.minimumTotal && t.tier > highestMet)
            {
                highestMet = t.tier;
                result.tier = t.tier;
            }
        }

        //Step 6: Auto-consequences
        if (result.tier >= skillCheck.narrativeFlagTier && !string.IsNullOrEmpty(skillCheck.narrativeFlagId))
        {
            NarrativeFlagManager.SetFlag(skillCheck.narrativeFlagId, result.tier);

            string journalText = skillCheck.tiers.Find(t => t.tier == result.tier)?.journalText;
            if (!string.IsNullOrEmpty(journalText))
                NarrativeJournal.AddEntry(skillCheck.narrativeFlagId, journalText);
        }

        //Step 7: Log
                //Combat and medical checks both happen mid-encounter: show the roll, then the effect's own outcome line follows
        if (context.callerContext == SkillCheckContext.CallerContext.Combat
            || context.callerContext == SkillCheckContext.CallerContext.Medical)
        {
            string logLine;
            var tieredEntry = skillCheck.tiers.Find(t => t.tier == result.tier);

            if (tieredEntry != null && !string.IsNullOrEmpty(tieredEntry.logText))
                logLine = tieredEntry.logText;
            else
                logLine = $"{context.attacker.unitName} {skillCheck.description}: " +
                          $"{result.total} vs {result.dc} — " +
                          $"{(result.success ? "Success" : "Failure")}";

            if (context.defenderNaturalRoll == 1 || context.defenderNaturalRoll == 20)
                logLine += $" (defender's save: natural {context.defenderNaturalRoll})";

            CombatLog.Add(logLine, Record(skillCheck, context, result)); //M33: roll record (step 17)
        }
        else if (context.callerContext == SkillCheckContext.CallerContext.Dialogue
            && context.showPreview)
        {
            //Only log player-initiated dialogue checks, passive checks run silently
            CombatLog.Add($"[Dialogue] {context.attacker.unitName} {skillCheck.description}: " +
                  $"{result.total} vs {result.dc} — " +
                  $"{(result.success ? "Success" : "Failure")}", Record(skillCheck, context, result)); //M33
        }
        else if (context.callerContext == SkillCheckContext.CallerContext.Psionic)
        {
            CombatLog.Add($"[Concentration] {context.attacker.unitName} {skillCheck.description}: " +
                          $"{result.total} vs {result.dc} — " +
                          $"{(result.success ? "Success" : "Failure")}", Record(skillCheck, context, result)); //M33
        }

        //Step 8: Fire callback
        context.onResult?.Invoke(result);
    }

    public static void RequestPreview(string checkId, Unit unit, int? dcOverride = null)
    {
        var def = SkillCheckDatabase.Get(checkId);
        if (def == null) return;

        int modifier = SkillResolver.GetSkillTotal(unit, def.skill);
        bool isOpposed = def.checkMode == SkillCheckDefinition.CheckMode.Opposed;
        int dcModifier = isOpposed ? 0 : DifficultySettings.GetSkillCheckDCModifier();
        int dc = dcOverride ?? (def.fixedDC + dcModifier);
        bool autoSuccess = !isOpposed && modifier >= dc;

        var preview = new SkillCheckPreviewUI.SkillCheckPreview
        {
            skill = def.skill,
            skillDisplayName = SkillDatabase.Definitions[def.skill.ToString()].displayName,
            modifier = modifier,
            dc = dc,
            isOpposed = isOpposed,
            autoSuccess = autoSuccess,
            minimumRoll = autoSuccess ? 0 : Mathf.Clamp(dc - modifier, 1, 20),
            unit = unit, //M33
            dcParts = DCBreakdown(def, dcOverride), //M33
            description = def.description
        };

        OnPreviewRequested?.Invoke(preview);
    }

    //M33: how the DC is built, for the preview's DC tooltip and the log record. Null for opposed checks
    public static StatBreakdown DCBreakdown(SkillCheckDefinition check, int? dcOverride)
    {
        if (check.checkMode != SkillCheckDefinition.CheckMode.FixedDC) return null;

        var breakdown = new StatBreakdown("DC");
        if (dcOverride.HasValue)
        {
            breakdown.AddBase("Set by the action", dcOverride.Value);
            breakdown.total = dcOverride.Value;
            return breakdown;
        }

        int difficulty = DifficultySettings.GetSkillCheckDCModifier();
        breakdown.AddBase("Base", check.fixedDC);
        if (difficulty != 0) breakdown.AddPart("Difficulty", difficulty);
        breakdown.total = check.fixedDC + difficulty;
        return breakdown;
    }

    //M33: the log line's record: the d20 and every skill part, against the DC or the defender's total and its parts
    static StatBreakdown Record(SkillCheckDefinition check, SkillCheckContext context, SkillCheckResult result)
    {
        var skillParts = StatBreakdowns.Skill(context.attacker, check.skill);
        if (skillParts == null) return null;

        var record = new StatBreakdown($"{context.attacker.unitName}'s {skillParts.label} check");
        if (!result.autoSuccess) record.AddBase("d20", result.roll);
        record.AddLines(skillParts);
        record.total = result.total;

        bool opposed = check.checkMode == SkillCheckDefinition.CheckMode.Opposed;
        StatBreakdown against = opposed ? DefenderParts(check, context, result) : DCBreakdown(check, context.dcOverride);
        string target = opposed ? against?.label ?? "the defender's roll" : "DC";
        string outcome = result.autoSuccess ? "automatic success (the bonus alone meets it)"
            : result.success ? "success" : "failure";

        record.SetVersus(target, result.dc, against, outcome);
        return record;
    }

    //The defender's side of an opposed check: its save's parts when a save is the opposition (Demoralize, Neural
    //Intrusion, System Override), otherwise its d20 and skill parts (Feint)
    static StatBreakdown DefenderParts(SkillCheckDefinition check, SkillCheckContext context, SkillCheckResult result)
    {
        if (context.defenderTotalOverride.HasValue) return context.defenderParts;
        if (context.defender == null) return null;

        var skill = StatBreakdowns.Skill(context.defender, check.opposedSkill);
        if (skill == null) return null;

        var parts = new StatBreakdown($"{context.defender.unitName}'s {skill.label}");
        parts.AddBase("d20", result.defenderRoll);
        parts.AddLines(skill);
        parts.total = result.dc;
        return parts;
    }
}
