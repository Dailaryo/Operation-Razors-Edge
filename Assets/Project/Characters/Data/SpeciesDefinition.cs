using UnityEngine;
using System.Collections.Generic;

public class SpeciesDefinition
{
    //Identity
    public string speciesId;
    public string displayName;
    public string rulesText;
    public string flavorText; //M33: optional flavor, shown under the rules text in a different style

    //Bonus feats (if applicable)
    public List<string> bonusFeatIds;
    public List<string> passiveIds;

    //Flat stat bonuses applied at creation
    public List<StatModifier> statBonuses;

    //Awareness checks against units of this species (every current genotype is Human)
    public KnowledgeCategory knowledgeCategory = KnowledgeCategory.Human;

    //M31: character creation offers this species only once this narrative flag is set (empty = always available, as for
    //the starting genotypes). Same rule as ZoneDefinition.unlockCondition. Set in SpeciesDatabase with an object
    //initializer. Enemies and existing characters ignore it
    public string unlockCondition = "";

    public bool IsAvailableForCreation =>
        string.IsNullOrEmpty(unlockCondition) || NarrativeFlagManager.HasFlag(unlockCondition);

    //M31: racial bonus to one attribute the player chooses at creation (Promethean +2), stored on the character as
    //CharacterData.speciesBonusAttribute. 0 = none. Set in SpeciesDatabase with an object initializer
    public int flexibleAttributeBonus = 0;

    //M32 (D8): manifester levels added on the character's first psionic class level, whenever it is taken (Phytonian
    //Psionic Affinity: +1 for penetration and the augmentation cap, NOT save DCs). Set in SpeciesDatabase with an object
    //initializer. Applied by ClassDefinition.ApplyFirstLevel
    public int manifesterLevelBonus = 0;

    //Action and Effect sources
    public IActionSource actionSource;
    public IEffectSource effectSource;

    //Optional hooks for species-specific behavior at character creation / level-up
    public System.Action<CharacterData> onApply;
    public System.Action<CharacterData> onLevelUp;

    public SpeciesDefinition(
        string speciesId,
        string displayName,
        string rulesText,
        List<string> bonusFeatIds = null,
        List<string> passiveIds = null,
        List<StatModifier> statBonuses = null,
        IActionSource actionSource = null,
        IEffectSource effectSource = null,
        string flavor = null) //M33: flavor text (step 18)
    {
        this.speciesId = speciesId;
        this.displayName = displayName;
        this.rulesText = rulesText;
        this.flavorText = flavor;
        this.bonusFeatIds = bonusFeatIds ?? new List<string> ();
        this.passiveIds = passiveIds ?? new List<string> ();
        this.statBonuses = statBonuses ?? new List<StatModifier> ();
        this.actionSource = actionSource;
        this.effectSource = effectSource;
    }

    public virtual void Apply(CharacterData data)
    {
        foreach (var featId in bonusFeatIds)
        {
            if (!data.unlockedFeatIds.Contains(featId))
                data.unlockedFeatIds.Add(featId);
        }

        onApply?.Invoke(data);
    }

    // Called by CharacterData.LevelUp() after classDef.ApplyLevelUp().
    // Default invokes onLevelUp if set. Override in species with level-scaling traits.
    public virtual void ApplyLevelUp(CharacterData data)
    {
        onLevelUp?.Invoke(data);
    }

    //Fixed modifiers plus the player-chosen bonus (flexibleAttributeBonus) when it was placed on this attribute
    public int GetAttributeBonus(StatType attribute, StatType? chosenBonusAttribute)
    {
        int flexible = flexibleAttributeBonus > 0 && chosenBonusAttribute == attribute ? flexibleAttributeBonus : 0;
        return GetAttributeBonus(attribute) + flexible;
    }

    //Sum of this species' modifiers to one core attribute (applied at the data level)
    public int GetAttributeBonus(StatType attribute)
    {
        int total = 0;
        foreach (var mod in statBonuses)
        {
            if (mod.stat == attribute)
                total += mod.flatBonus;
        }
        return total;
    }
}
