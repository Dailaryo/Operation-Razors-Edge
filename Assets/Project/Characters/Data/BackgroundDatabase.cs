using UnityEngine;
using System.Collections.Generic;

public static class BackgroundDatabase
{
    public static Dictionary<string, BackgroundDefinition> Definitions =
        new Dictionary<string, BackgroundDefinition>()
        {
            { BackgroundIds.Academic, new BackgroundDefinition(
                backgroundId: BackgroundIds.Academic,
                displayName: "Academic",
                rulesText:  "Class skills: [[skill:ComputerUse]], [[skill:Investigate]] and [[skill:Knowledge]].", //M33 placeholder (step 19)
                flavor: "Implanted memories drawn from years of institutional research and technical study. " +
                             "Academics apply theoretical knowledge under pressure and excel at synthesizing " +
                             "information from disparate sources.",
                bonusClassSkills: new List<SkillType>
                {
                    SkillType.ComputerUse,
                    SkillType.Investigate,
                    SkillType.Knowledge
                },
                bonusSkillChoices: 3
            )},
            { BackgroundIds.Gladiator, new BackgroundDefinition(
                backgroundId: BackgroundIds.Gladiator,
                displayName:  "Gladiator",
                rulesText:  $"Bonus feat (choose one): [[{FeatIds.Brawl}]] or [[{FeatIds.CombatMartialArts}]]. Class skill (choose one): [[skill:Intimidate]], [[skill:Athletics]] or [[skill:SenseMotive]].", //M33 placeholder (step 19)
                flavor:  "Implanted memory construct encoding the skills, reflexes, and psychological conditioning of an " +
                              "arena fighter. The implant provides muscle memory and confidence; the reality-check comes from " +
                              "first contact.",
                bonusFeatIds: new List<string>
                {
                    FeatIds.Brawl,
                    FeatIds.CombatMartialArts
                },
                bonusClassSkills: new List<SkillType>
                {
                    SkillType.Intimidate,
                    SkillType.Athletics,
                    SkillType.SenseMotive
                },
                bonusSkillChoices: 1
            )},
            { BackgroundIds.Criminal, new BackgroundDefinition(
                backgroundId: BackgroundIds.Criminal,
                displayName:  "Criminal",
                rulesText:  $"Bonus feat: [[{FeatIds.PersonalFirearmsProficiency}]]. Class skills (choose two): [[skill:Stealth]], [[skill:DisableDevice]], [[skill:Bluff]] or [[skill:Knowledge]].", //M33 placeholder (step 19)
                flavor:  "Implanted memory construct encoding the operational habits, reflexes, and tradecraft of a " +
                              "career criminal. The instincts are genuine; the history is fabricated. Covers larceny, " +
                              "surveillance evasion, and the baseline social engineering that keeps you out of custody.",
                bonusFeatIds: new List<string>
                {
                    FeatIds.PersonalFirearmsProficiency
                },
                bonusClassSkills: new List<SkillType>
                {
                    SkillType.Stealth,
                    SkillType.DisableDevice,
                    SkillType.Bluff,
                    SkillType.Knowledge
                },
                bonusSkillChoices: 2
            )},
            { BackgroundIds.Military, new BackgroundDefinition(
                backgroundId: BackgroundIds.Military,
                displayName:  "Military",
                rulesText:  $"Bonus feat (choose one): [[{FeatIds.Brawl}]], [[{FeatIds.CombatMartialArts}]], [[{FeatIds.ArmorProficiencyLight}]] or [[{FeatIds.PersonalFirearmsProficiency}]]. Class skills (choose two): [[skill:Athletics]], [[skill:Demolitions]], [[skill:Stealth]], [[skill:Knowledge]], [[skill:Navigate]] or [[skill:Survival]].", //M33 placeholder (step 19)
                flavor:  "Implanted memory construct encoding the training, tactical vocabulary, and chain-of-command " +
                              "instincts of a career soldier. The discipline is genuine; the service record is fabricated. " +
                              "Unit-cohesion reflexes emerged from the implant as a side effect — whether by design or " +
                              "accident depends on who built it.",
                bonusFeatIds: new List<string>
                {
                    FeatIds.Brawl,
                    FeatIds.CombatMartialArts,
                    FeatIds.ArmorProficiencyLight,
                    FeatIds.PersonalFirearmsProficiency
                },
                bonusClassSkills: new List<SkillType>
                {
                    SkillType.Athletics,
                    SkillType.Demolitions,
                    SkillType.Stealth,
                    SkillType.Knowledge,
                    SkillType.Navigate,
                    SkillType.Survival
                },
                bonusSkillChoices: 2
            )},
            { BackgroundIds.Doctor, new BackgroundDefinition(
                backgroundId: BackgroundIds.Doctor,
                displayName:  "Doctor",
                rulesText:  "Class skills (choose two): [[skill:ComputerUse]], [[skill:Knowledge]], [[skill:Investigate]] or [[skill:TreatInjury]].", //M33 placeholder (step 19)
                flavor:  "Implanted memory construct encoding the expertise, reflexes, and clinical judgment of a " +
                              "practicing physician. The medical skills are genuine and deeply integrated. " +
                              "The residency, the patients, the years of training — fabricated.",
                bonusClassSkills: new List<SkillType>
                {
                    SkillType.ComputerUse,
                    SkillType.Knowledge,
                    SkillType.Investigate,
                    SkillType.TreatInjury,
                },
                bonusSkillChoices: 2
            )},
            { BackgroundIds.Psychic, new BackgroundDefinition(
                backgroundId: BackgroundIds.Psychic,
                displayName:  "Psychic",
                rulesText:  $"Bonus feat: [[{FeatIds.IronFocus}]] (Wild Talent is not available yet). Class skills (choose two): [[skill:Bluff]], [[skill:Diplomacy]], [[skill:Intimidate]], [[skill:Knowledge]] or [[skill:SenseMotive]].", //M33 placeholder (step 19)
                flavor:     "Implanted memory construct encoding the perceptual habits, social fluency, and reflexive " +
                              "people-reading of someone who has lived on the edge of social legitimacy. Whether the original " +
                              "memories hold genuine psionic ability or a skilled performance of it is rarely clear, even to " +
                              "the bearer.",
                bonusFeatIds: new List<string>
                {
                    FeatIds.WildTalent, //Deferred: no FeatDefinition yet. Do not select until Wild Talent is authored
                    FeatIds.IronFocus
                },
                bonusClassSkills: new List<SkillType>
                {
                    SkillType.Bluff,
                    SkillType.Diplomacy,      //absorbs Gather Information
                    SkillType.Intimidate,
                    SkillType.Knowledge,
                    SkillType.SenseMotive
                },
                bonusSkillChoices: 2
            )},
        };

    public static BackgroundDefinition Get(string id)
    {
        if (Definitions.TryGetValue(id, out BackgroundDefinition background)) return background;

        Debug.LogWarning($"[BackgroundDatabase] Background not found: {id}");
        return null;
    }
}
