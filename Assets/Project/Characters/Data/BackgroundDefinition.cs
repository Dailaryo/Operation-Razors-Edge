using UnityEngine;
using System.Collections.Generic;

public class BackgroundDefinition
{
    //Identity
    public string backgroundId;
    public string displayName;
    public string rulesText;
    public string flavorText; //M33: optional flavor, shown under the rules text in a different style

    //Bonus feats granted at creation
    public List<string> bonusFeatIds;

    public List<SkillType> bonusClassSkills;

    // Number of skills the player may choose from bonusClassSkills (-1 sentinel = full list)
    public int bonusSkillChoices;

    //Flat stat bonuses applied at creation
    public List<StatModifier> statBonuses;

    //Passive effect source - null if background has no ongoing effect
    public IEffectSource effectSource;

    public BackgroundDefinition(
        string backgroundId,
        string displayName,
        string rulesText,
        List<string> bonusFeatIds = null,
        List<SkillType> bonusClassSkills = null,
        int bonusSkillChoices = -1,
        List<StatModifier> statBonuses = null,
        IEffectSource effectSource = null,
        string flavor = null) //M33: flavor text (step 18)
    {
        this.backgroundId = backgroundId;
        this.displayName = displayName;
        this.rulesText = rulesText;
        this.flavorText = flavor;
        this.bonusFeatIds = bonusFeatIds ?? new List<string>();
        this.bonusClassSkills = bonusClassSkills ?? new List<SkillType>();
        this.bonusSkillChoices = bonusSkillChoices < 0
            ? this.bonusClassSkills.Count
            : bonusSkillChoices;
        this.statBonuses = statBonuses ?? new List<StatModifier>();
        this.effectSource = effectSource;
    }

    //Called once at character creation - mutates CharacterData only
    //Applies the player's chosen feat (backgroundFeatChoice) and chosen skills
    //(backgroundSkillChoices), rather than granting every option unconditionally.
    public void Apply(CharacterData data)
    {
        // Apply chosen feat (always exactly 1 if any feat options exist)
        if (!string.IsNullOrEmpty(data.backgroundFeatChoice))
        {
            if (!data.unlockedFeatIds.Contains(data.backgroundFeatChoice))
                data.unlockedFeatIds.Add(data.backgroundFeatChoice);
        }

        // Apply chosen skills (up to bonusSkillChoices from bonusClassSkills). M32 (D13): every pick becomes a class skill
        // here, at level 0 before any class; the +1 competence for a class that also lists it comes with that class's
        // first level (ApplyClassOverlap)
        foreach (var skill in data.backgroundSkillChoices)
        {
            if (!bonusClassSkills.Contains(skill)) continue; // guard against invalid choices

            if (!data.classSkills.Contains(skill))
                data.classSkills.Add(skill);
        }
    }

    //M32 (D13): run on the first level in each class (ClassDefinition.ApplyFirstLevel). A background skill pick that the
    //class also lists gains +1 competence, once: a later class listing it again adds nothing
    public void ApplyClassOverlap(CharacterData data, List<SkillType> classSkillList)
    {
        foreach (var skill in data.backgroundSkillChoices)
        {
            if (!bonusClassSkills.Contains(skill) || !classSkillList.Contains(skill)) continue;

            string source = backgroundId + "_" + skill;
            if (data.backgroundSkillBonuses.Exists(m => m.source == source)) continue;

            data.backgroundSkillBonuses.Add(new StatModifier(
                SkillResolver.GetSkillStatType(skill),
                1,
                1f,
                source,
                StatModifier.BonusType.Competence));
        }
    }
}
