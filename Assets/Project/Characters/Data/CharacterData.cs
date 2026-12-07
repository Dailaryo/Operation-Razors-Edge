using UnityEngine;
using System.Collections.Generic;

public class CharacterData
{
    public string characterId;
    public string name;
    public string classId;
    public string backgroundId;
    public string speciesId;
    public string lootTableId;
    public string portraitId; //M31: PortraitMapping key. Identity: never reset by ResetToLevelOne; saved with identity (Step 16)

    // Background choice selections — set by pregen builders / character creation UI
    public string backgroundFeatChoice = "";
    public List<SkillType> backgroundSkillChoices = new List<SkillType>();

    //M31: where a flexible species bonus went (Promethean +2; SpeciesDefinition.flexibleAttributeBonus). Identity:
    //chosen at creation, kept by respec, saved with identity (Step 16). null = none
    public StatType? speciesBonusAttribute;

    public int baseMaxHP;
    public int moveSpeed = 6;
    public int hpDamage = 0;
    public int level = 1;
    public int xp = 0;
    public int xpToNextLevel = 1000;
    public int featPointsAvailable = 0;
    public int bonusFeatPointsAvailable = 0; //Class bonus feat picks (class feat cadence): class bonus list feats only
    public int skillRanksAvailable = 0;
    public int manifesterLevel = 0;
    public int powerPointsSpent = 0;
    public int mutationPointsSpent = 0; //Helix Warrior: Mutation Points spent on purchases (pool = class resource max)
    public int zeroLevelUsesSpent = 0;
    public int psionicResistance = 0;
    public int respecCount = 0;
    public bool followsRoute = true; //M30: a pregen still on its pre-written route (pre-selected picks); cleared for good by a deviating level-up or a respec. No effect without a route
    public int cyberneticCapacityBonus = 0;
    public int deathRound = -1; // Set when unit dies; -1 means alive. Used by miracle actions.

    //M30 HP: each level's hit die result in level order (level 1 = the die maximum), so an Endurance change
    //recalculates HP from the original rolls
    public List<int> hitDieRolls = new List<int>();
    //Rolled when a level-up session first opens for the next level and used when that level applies (0 = none),
    //so cancelling and reopening can't re-roll it
    public int pendingHitDieRoll = 0;

    public int power;
    public int agility;
    public int endurance;
    public int cognition;
    public int insight;
    public int presence;

    public bool isPreview = false; //M30: level-up session preview copy (CloneForPreview); never saved
    public bool isIncapacitated = false;
    public bool incapacitatedWithoutRollback = false; //Microcosm: Hub restore skips the snapshot rollback
    public bool defensiveManifesting = false; //Stance: while threatened, manifest defensively (concentration
                                              //check instead of provoking). Toggle UI deferred
    public bool isEnemy = false;
    public bool IsMindless => GetAttributeScore(StatType.Cognition) < 3;

    public List<string> unlockedActions = new List<string>();
    public List<string> baseActionIds = new List<string>();
    public List<string> equippedFeatIds = new List<string>();
    public List<string> unlockedFeatIds = new List<string>();
    public List<string> takenChoiceOptionIds = new List<string>();
    public List<string> pendingChoiceNodeIds = new List<string>(); 
    public List<string> knownPowerIds = new List<string>();
    public List<int> forfeitedPowerSlots = new List<int>(); //M30: power slots lost with nothing left to learn (one entry per slot: its power level)
    public List<string> preparedPowerIds = new List<string>();
    public List<string> unlockedPassiveIds = new List<string>();

    public List<SkillType> classSkills = new List<SkillType>();

    public List<StatModifier> backgroundSkillBonuses = new List<StatModifier>();

    public Dictionary<SkillType, int> skillRanks = new Dictionary<SkillType, int>();
    public Dictionary<EquipmentSlot, ItemInstance> equippedItemIds = new Dictionary<EquipmentSlot, ItemInstance>();
    public Dictionary<StatType, int> abilityScoreIncreases = new Dictionary<StatType, int>();

    public ReachProfile reachProfile = ReachProfile.Default;

    public Unit.SizeCategory size = Unit.SizeCategory.Medium;

    public event System.Action OnCharacterChanged;

    public CharacterData(string id, string name, int hp)
    {
        this.characterId = id;
        this.name = name;
        this.portraitId = id; //M31: pregens (and enemies) default to their own ID; custom characters set it at creation
        this.baseMaxHP = hp;
        baseActionIds = new List<string>(ActionIds.Universal);
    }

    //M31: a unique ID for a custom character. Pregens keep their fixed PregenIds values
    public static string NewCustomId()
    {
        return "custom_" + System.Guid.NewGuid().ToString("N");
    }

    //M31 (D13): a pregen is a squad character whose ID has a pre-written route; custom characters have none.
    //Not for use while PregenDatabase is still initializing (pregen Build() runs inside its static initializer)
    public bool IsPregen => !isEnemy && PregenDatabase.GetPlan(characterId) != null;

    //M30: XP banks; a level applies only when the player completes its level-up (ApplyBankedLevel)
    public void GainXP(int amount)
    {
        xp += amount;
    }

    //Enough XP banked for the next level. Computed, not stored: the save already keeps xp and xpToNextLevel
    public bool CanLevelUp => !isEnemy && level < CharacterProgression.MaxLevel && xp >= xpToNextLevel;

    //Spends one level's worth of banked XP and applies exactly one level. Called when the player
    //completes a level-up (one level at a time, so per-level rules always see the right level)
    public void ApplyBankedLevel(bool autoApplyRoute)
    {
        if (!CanLevelUp) return;

        xp -= xpToNextLevel;
        LevelUp(autoApplyRoute);
        xpToNextLevel = CharacterProgression.GetXPToNextLevel(level);
    }

    //M30 respec: re-takes one of the levels a respec removed, through the level-up screens. No XP is spent: the respec
    //keeps the character's XP and only rebuilds the choices (RespecManager)
    public void ApplyRespecLevel()
    {
        if (level >= CharacterProgression.MaxLevel) return;

        LevelUp(autoApplyRoute: false);
        xpToNextLevel = CharacterProgression.GetXPToNextLevel(level);
    }

    public void LevelUp(bool autoApplyRoute)
    {
        level++;

        if (CharacterProgression.IsFeatLevel(level))
        {
            featPointsAvailable++;
            CombatLog.Add($"{name} earned a feat point (character level)! ({featPointsAvailable}available)");
        }

        if (CharacterProgression.IsASILevel(level))
        {
            CombatLog.Add($"{name} reached an Ability Score increase level ({level})!");
        }

        var classDef = ClassDatabase.Get(classId);
        if (classDef != null)
        {
            //A pending roll (made when the level-up session opened) is used once; otherwise the class rolls
            int? hitDieRoll = pendingHitDieRoll > 0 ? pendingHitDieRoll : (int?)null;
            pendingHitDieRoll = 0;
            classDef.ApplyLevelUp(this, level, hitDieRoll);
            if (!isPreview)
                AudioEventBus.Fire(AudioEventIds.GameFlow.LevelUp);
            skillRanksAvailable += GetSkillRanksPerLevel(classDef);
        }
        else
        {
            //Fallback if no class assigned - keeps hardcoded behavior during transition
            baseMaxHP += 10;
            CombatLog.Add($"{name} leveled up to {level} [no class]");
        }

        var speciesDef = SpeciesDatabase.Get(speciesId);
        if (speciesDef != null)
            speciesDef.ApplyLevelUp(this);

        //Ability unlock hook
        //Future: ClassDefinition.GetUnlocksAtLevel(level) populates this
        OnLevelUp?.Invoke(this, level);

        //Pregen route applied automatically only for non-interactive builds (pregen Build, Debug Squad Level,
        //Debug Grant XP with auto-apply on). The level-up screens apply the player's picks instead
        if (autoApplyRoute)
            PregenProgression.ApplyPlannedLevel(this, level);

        CombatLog.Add($"{name} leveled up to {level}");
    }

    public bool HasFeat(string featId)
    {
        return equippedFeatIds.Contains(featId);
    }

    //M30 level-up preview: a deep copy the level-up session levels and applies its draft to, so the screens show
    //the result of earlier picks without touching this character. Event subscribers are not copied, and
    //isPreview suppresses side effects outside the character (sounds, squad inventory)
    public CharacterData CloneForPreview()
    {
        var copy = (CharacterData)MemberwiseClone();
        copy.OnCharacterChanged = null;
        copy.OnLevelUp = null;
        copy.isPreview = true;

        copy.backgroundSkillChoices = new List<SkillType>(backgroundSkillChoices);
        copy.unlockedActions = new List<string>(unlockedActions);
        copy.baseActionIds = new List<string>(baseActionIds);
        copy.equippedFeatIds = new List<string>(equippedFeatIds);
        copy.unlockedFeatIds = new List<string>(unlockedFeatIds);
        copy.takenChoiceOptionIds = new List<string>(takenChoiceOptionIds);
        copy.pendingChoiceNodeIds = new List<string>(pendingChoiceNodeIds);
        copy.knownPowerIds = new List<string>(knownPowerIds);
        copy.forfeitedPowerSlots = new List<int>(forfeitedPowerSlots);
        copy.preparedPowerIds = new List<string>(preparedPowerIds);
        copy.unlockedPassiveIds = new List<string>(unlockedPassiveIds);
        copy.classSkills = new List<SkillType>(classSkills);
        copy.backgroundSkillBonuses = new List<StatModifier>(backgroundSkillBonuses);
        copy.skillRanks = new Dictionary<SkillType, int>(skillRanks);
        copy.equippedItemIds = new Dictionary<EquipmentSlot, ItemInstance>(equippedItemIds);
        copy.abilityScoreIncreases = new Dictionary<StatType, int>(abilityScoreIncreases);
        copy.hitDieRolls = new List<int>(hitDieRolls);

        return copy;
    }

    //Hit points from the stored hit die rolls at a given Endurance modifier (minimum 1 per level, d20)
    public int GetHitPointsFromRolls(int enduranceModifier)
    {
        int total = 0;
        foreach (int roll in hitDieRolls)
            total += ClassDefinition.GetHitPointsForRoll(roll, enduranceModifier);
        return total;
    }

    public System.Action<CharacterData, int> OnLevelUp;

    public int GetSkillRanksPerLevel(ClassDefinition classDef)
    {
        int cogMod = CharacterProgression.GetAbilityModifier(GetAttributeScore(StatType.Cognition));
        return Mathf.Max(1, classDef.skillRanksPerLevel + cogMod);
    }

    public int GetCyberneticCapacity()
    {
        int enduranceMod = CharacterProgression.GetAbilityModifier(GetAttributeScore(StatType.Endurance));
        //Cybertaker's +1 is read from the feat list, not accumulated, so throwaway Units (portrait cards) can't stack it
        int cybertakerBonus = equippedFeatIds.Contains(FeatIds.Cybertaker) ? 1 : 0;
        return Mathf.Max(1, 2 + enduranceMod + cybertakerBonus);
    }

    public bool HasItemEquipped(EquipmentSlot slot)
    {
        return equippedItemIds.ContainsKey(slot);
    }

    public ItemInstance GetEquippedItem(EquipmentSlot slot)
    {
        equippedItemIds.TryGetValue(slot, out ItemInstance instance);
        return instance;
    }

    public int GetEquippedCyberneticCount()
    {
        int count = 0;

        foreach (EquipmentSlot slot in System.Enum.GetValues(typeof(EquipmentSlot)))
        {
            if (IsCyberneticSlot(slot) && equippedItemIds.ContainsKey(slot))
                count++;
        }

        return count;
    }

    public float GetMaxCarryWeight()
    {
        // Approximates Table 4-11 (d20 Modern Core, p.121) medium load capacity
        // Anchored at STR 10 = 66 lb, doubling every 5 STR points
        // Max error vs. table: 13 lb at extreme low STR, <3 lb for STR 5-20
        int str = Mathf.Max(1, GetAttributeScore(StatType.Power));
        return Mathf.Round(66f * Mathf.Pow(2f, (str - 10f) / 5f));
    }

    public static bool IsCyberneticSlot(EquipmentSlot slot)
    {
        return slot == EquipmentSlot.Cybernetic1
            || slot == EquipmentSlot.Cybernetic2
            || slot == EquipmentSlot.Cybernetic3
            || slot == EquipmentSlot.Cybernetic4
            || slot == EquipmentSlot.Cybernetic5;
    }

    public bool TryEquipItem(EquipmentSlot slot, ItemInstance instance, out string reason)
    {
        var item = ItemDatabase.Get(instance.definitionId);
        if (item == null)
        {
            reason = $"{instance.definitionId} not found in ItemDatabase";
            return false;
        }

        if (!string.IsNullOrEmpty(instance.ownerCharacterId) && instance.ownerCharacterId != characterId)
        {
            reason = $"'{item.displayName}' is attuned to another character";
            return false;
        }

        if (IsCyberneticSlot(slot))
        {
            if (item.itemType != ItemType.Cybernetic)
            {
                reason = $"'{item.displayName}' is not a cybernetic item and cannot be equipped in a cybernetic slot";
                return false;
            }

            if (GameFlowManager.Instance == null ||
                GameFlowManager.Instance.currentState != GameFlowManager.GameState.Hub)
            {
                reason = "Cybernetics can only be modified at the Hub";
                return false;
            }
        }

        equippedItemIds[slot] = instance;
        reason = null;
        return true;
    }

    public bool TryUnequipItem(EquipmentSlot slot, out string reason)
    {
        if (!equippedItemIds.ContainsKey(slot))
        {
            reason = $"No item equipped in slot {slot}";
            return false;
        }

        if (IsCyberneticSlot(slot))
        {
            if (GameFlowManager.Instance == null ||
                GameFlowManager.Instance.currentState != GameFlowManager.GameState.Hub)
            {
                reason = "Cybernetics can only be modified at the Hub";
                return false;
            }
        }

        equippedItemIds.Remove(slot);
        reason = null;
        return true;
    }

    public int GetAttributeScore(StatType attribute)
    {
        int base_ = 0;
        switch (attribute)
        {
            case StatType.Power: base_ = power; break;
            case StatType.Agility: base_ = agility; break;
            case StatType.Endurance: base_ = endurance; break;
            case StatType.Cognition: base_ = cognition; break;
            case StatType.Insight: base_ = insight; break;
            case StatType.Presence: base_ = presence; break;
        }
        abilityScoreIncreases.TryGetValue(attribute, out int asi);

        //Species modifiers are part of the score; pregen and creation values are stored before them
        int racial = 0;
        if (!string.IsNullOrEmpty(speciesId))
        {
            var species = SpeciesDatabase.Get(speciesId);
            if (species != null)
                racial = species.GetAttributeBonus(attribute, speciesBonusAttribute);
        }

        return base_ + racial + asi;
    }

    public void ResetToLevelOne()
    {
        //Any field added here must also be added to CharacterSaveData, SnapshotSaveData and CharacterSnapshot
        level = 0;
        baseMaxHP = 0;
        hpDamage = 0;

        featPointsAvailable = 0;
        bonusFeatPointsAvailable = 0;
        skillRanksAvailable = 0;
        manifesterLevel = 0;
        powerPointsSpent = 0;
        mutationPointsSpent = 0;
        zeroLevelUsesSpent = 0;
        psionicResistance = 0;
        cyberneticCapacityBonus = 0;

        xpToNextLevel = CharacterProgression.GetXPToNextLevel(1);

        equippedFeatIds.Clear();
        unlockedFeatIds.Clear();
        skillRanks.Clear();
        takenChoiceOptionIds.Clear();
        pendingChoiceNodeIds.Clear();
        abilityScoreIncreases.Clear();
        unlockedActions.Clear();
        unlockedPassiveIds.Clear();
        knownPowerIds.Clear();
        forfeitedPowerSlots.Clear();
        preparedPowerIds.Clear();
        classSkills.Clear();
        backgroundSkillBonuses.Clear();
        hitDieRolls.Clear();
        pendingHitDieRoll = 0; //respec re-rolls
    }

    public void NotifyChanged()
    {
        OnCharacterChanged?.Invoke();
    }
}
