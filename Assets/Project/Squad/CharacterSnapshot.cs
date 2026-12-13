using System.Collections.Generic;
using UnityEngine;
using static CharacterData;

public class CharacterSnapshot
{
    //Any field added here must also be added to CharacterSaveData, SnapshotSaveData and CharacterData.ResetToLevelOne()
    //Captured fields
    public int hpDamage;
    public int baseMaxHP;
    public List<int> hitDieRolls;
    public List<CharacterData.FavoredClassBonus> favoredClassBonuses; //M32: the choice at each level, removed with the level
    public List<string> classHistory; //M32: a rollback can remove a level, and the class it was taken in
    public int level;
    public int xp;
    public int xpToNextLevel;
    public int featPointsAvailable;
    public int bonusFeatPointsAvailable;
    public int skillRanksAvailable;

    public List<string> equippedFeatIds;
    public List<string> pendingChoiceNodeIds;

    public int manifesterLevel;
    public int psionicResistance;
    public int cyberneticCapacityBonus;
    public int mutationPointsSpent;
    public List<string> unlockedFeatIds;
    public List<string> takenChoiceOptionIds;
    public List<string> unlockedActions;
    public List<string> unlockedPassiveIds;
    public List<string> knownPowerIds;
    public List<int> forfeitedPowerSlots;
    public List<string> preparedPowerIds;
    public List<SkillType> classSkills;
    public List<StatModifier> backgroundSkillBonuses;

    public Dictionary<SkillType, int> skillRanks;
    public Dictionary<EquipmentSlot, ItemInstance> cyberneticItemIds;
    public Dictionary<StatType, int> abilityScoreIncreases;

    //Factory
    public static CharacterSnapshot Capture(CharacterData data)
    {
        var snap = new CharacterSnapshot();
        snap.hpDamage = data.hpDamage;
        snap.baseMaxHP = data.baseMaxHP;
        snap.hitDieRolls = new List<int>(data.hitDieRolls);
        snap.favoredClassBonuses = new List<CharacterData.FavoredClassBonus>(data.favoredClassBonuses);
        snap.classHistory = new List<string>(data.classHistory);
        snap.level = data.level;
        snap.xp = data.xp;
        snap.xpToNextLevel = data.xpToNextLevel;
        snap.featPointsAvailable = data.featPointsAvailable;
        snap.bonusFeatPointsAvailable = data.bonusFeatPointsAvailable;
        snap.skillRanksAvailable = data.skillRanksAvailable;

        snap.equippedFeatIds = new List<string>(data.equippedFeatIds);
        snap.pendingChoiceNodeIds = new List<string>(data.pendingChoiceNodeIds);

        snap.manifesterLevel = data.manifesterLevel;
        snap.psionicResistance = data.psionicResistance;
        snap.cyberneticCapacityBonus = data.cyberneticCapacityBonus;
        snap.mutationPointsSpent = data.mutationPointsSpent;
        snap.unlockedFeatIds = new List<string>(data.unlockedFeatIds);
        snap.takenChoiceOptionIds = new List<string>(data.takenChoiceOptionIds);
        snap.unlockedActions = new List<string>(data.unlockedActions);
        snap.unlockedPassiveIds = new List<string>(data.unlockedPassiveIds);
        snap.knownPowerIds = new List<string>(data.knownPowerIds);
        snap.forfeitedPowerSlots = new List<int>(data.forfeitedPowerSlots);
        snap.preparedPowerIds = new List<string>(data.preparedPowerIds);
        snap.classSkills = new List<SkillType>(data.classSkills);
        snap.backgroundSkillBonuses = new List<StatModifier>(data.backgroundSkillBonuses);

        snap.skillRanks = new Dictionary<SkillType, int>();
        foreach (var kvp in data.skillRanks)
            snap.skillRanks[kvp.Key] = kvp.Value;

        snap.abilityScoreIncreases = new Dictionary<StatType, int>();
        foreach (var kvp in data.abilityScoreIncreases)
            snap.abilityScoreIncreases[kvp.Key] = kvp.Value;

        snap.cyberneticItemIds = new Dictionary<EquipmentSlot, ItemInstance>();
        foreach (var kvp in data.equippedItemIds)
        {
            if (CharacterData.IsCyberneticSlot(kvp.Key))
                snap.cyberneticItemIds[kvp.Key] = new ItemInstance
                {
                    instanceId = kvp.Value.instanceId,
                    definitionId = kvp.Value.definitionId,
                    installedModIds = new List<string>(kvp.Value.installedModIds),
                    customDisplayName = kvp.Value.customDisplayName,
                };
        }

        return snap;
    }

    //Restore
    public void Restore(CharacterData target)
    {
        target.hpDamage = hpDamage;
        target.baseMaxHP = baseMaxHP;
        target.hitDieRolls = new List<int>(hitDieRolls);
        target.classHistory = new List<string>(classHistory ?? new List<string>());
        target.favoredClassBonuses = new List<CharacterData.FavoredClassBonus>(
            favoredClassBonuses ?? new List<CharacterData.FavoredClassBonus>());
        target.level = level;
        target.xp = xp;
        target.xpToNextLevel = xpToNextLevel;
        target.featPointsAvailable = featPointsAvailable;
        target.bonusFeatPointsAvailable = bonusFeatPointsAvailable;
        target.skillRanksAvailable = skillRanksAvailable;

        target.equippedFeatIds = new List<string>(equippedFeatIds);
        target.pendingChoiceNodeIds = new List<string>(pendingChoiceNodeIds);

        target.manifesterLevel = manifesterLevel;
        target.psionicResistance = psionicResistance;
        target.cyberneticCapacityBonus = cyberneticCapacityBonus;
        target.mutationPointsSpent = mutationPointsSpent;
        target.unlockedFeatIds = new List<string>(unlockedFeatIds);
        target.takenChoiceOptionIds = new List<string>(takenChoiceOptionIds);
        target.unlockedActions = new List<string>(unlockedActions);
        target.unlockedPassiveIds = new List<string>(unlockedPassiveIds);
        target.knownPowerIds = new List<string>(knownPowerIds);
        target.forfeitedPowerSlots = new List<int>(forfeitedPowerSlots ?? new List<int>());
        target.preparedPowerIds = new List<string>(preparedPowerIds);
        target.classSkills = new List<SkillType>(classSkills);
        target.backgroundSkillBonuses = new List<StatModifier>(backgroundSkillBonuses);

        target.skillRanks = new Dictionary<SkillType, int>();
        foreach (var kvp in skillRanks)
            target.skillRanks[kvp.Key] = kvp.Value;

        target.abilityScoreIncreases = new Dictionary<StatType, int>();
        foreach (var kvp in abilityScoreIncreases)
            target.abilityScoreIncreases[kvp.Key] = kvp.Value;

        // Collect cybernetic keys to remove first
        var cyberSlotsToClear = new List<EquipmentSlot>();
        foreach (var kvp in target.equippedItemIds)
        {
            if (CharacterData.IsCyberneticSlot(kvp.Key))
                cyberSlotsToClear.Add(kvp.Key);
        }
        foreach (var slot in cyberSlotsToClear)
            target.equippedItemIds.Remove(slot);

        // Then write snapshot cybernetics back
        foreach (var kvp in cyberneticItemIds)
            target.equippedItemIds[kvp.Key] = new ItemInstance
            {
                instanceId = kvp.Value.instanceId,
                definitionId = kvp.Value.definitionId,
                installedModIds = new List<string>(kvp.Value.installedModIds),
                customDisplayName = kvp.Value.customDisplayName,
            };
    }
}
