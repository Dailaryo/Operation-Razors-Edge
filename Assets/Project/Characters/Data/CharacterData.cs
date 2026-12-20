using UnityEngine;
using System.Collections.Generic;

public class CharacterData
{
    public string characterId;
    public string name;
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
    //M32 (D10): the next level's hit die roll for each class offered, made the first time the level-up session selects
    //that class and used when the level applies, so switching classes, cancelling or reopening can't re-roll it.
    //All are spent with the level
    public Dictionary<string, int> pendingHitDieRolls = new Dictionary<string, int>();

    //M32: the class taken at each character level, in order (index 0 = level 1). The only record of a character's classes:
    //class levels, the starting (favored) class and display order are all derived from it. Empty at level 0
    public List<string> classHistory = new List<string>();

    //The class at character level 1 (the favored class); null at level 0
    public string StartingClassId => classHistory.Count > 0 ? classHistory[0] : null;

    //M32 (3.6): the favored class bonus taken at each character level, alongside classHistory (index 0 = level 1). None on
    //levels outside the favored class. The +1 HP / +1 rank is already in baseMaxHP / skill ranks; this records the choice
    public enum FavoredClassBonus { None, HitPoint, SkillRank }
    public List<FavoredClassBonus> favoredClassBonuses = new List<FavoredClassBonus>();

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
    public void ApplyBankedLevel(string levelClassId, bool autoApplyRoute)
    {
        if (!CanLevelUp) return;

        xp -= xpToNextLevel;
        LevelUp(levelClassId, autoApplyRoute);
        xpToNextLevel = CharacterProgression.GetXPToNextLevel(level);
    }

    //M30 respec: re-takes one of the levels a respec removed, through the level-up screens. No XP is spent: the respec
    //keeps the character's XP and only rebuilds the choices (RespecManager)
    public void ApplyRespecLevel(string levelClassId)
    {
        if (level >= CharacterProgression.MaxLevel) return;

        LevelUp(levelClassId, autoApplyRoute: false);
        xpToNextLevel = CharacterProgression.GetXPToNextLevel(level);
    }

    //M32: levelClassId is the class this level is taken in
    public void LevelUp(string levelClassId, bool autoApplyRoute)
    {
        level++;

        if (CharacterProgression.IsFeatLevel(level))
        {
            featPointsAvailable++;
            if (!isPreview) Debug.Log($"{name} earned a feat point (character level)! ({featPointsAvailable} available)");
        }

        if (CharacterProgression.IsASILevel(level))
        {
            if (!isPreview) Debug.Log($"{name} reached an Ability Score increase level ({level})!");
        }
        var classDef = string.IsNullOrEmpty(levelClassId) ? null : ClassDatabase.Get(levelClassId);
        if (classDef != null)
        {
            //M32: the level is recorded first, so the class level below counts it
            classHistory.Add(levelClassId);
            favoredClassBonuses.Add(FavoredClassBonus.None); //set by the level's draft (LevelUpDraft.ApplyFavoredClassBonus)
            int classLevel = GetClassLevel(levelClassId);

            //A pending roll for this class (made when the level-up session first selected it) is used once; otherwise the
            //class rolls. Every class's pending roll is spent with the level (M32 D10)
            int? hitDieRoll = pendingHitDieRolls.TryGetValue(levelClassId, out int pending) && pending > 0
                ? pending : (int?)null;
            pendingHitDieRolls.Clear();
            classDef.ApplyLevelUp(this, classLevel, hitDieRoll); 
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

    //M32 class levels, all derived from classHistory

    //Levels taken in a class (0 if none)
    public int GetClassLevel(string id)
    {
        int count = 0;
        foreach (var taken in classHistory)
            if (taken == id) count++;
        return count;
    }

    public bool HasClass(string id) => classHistory.Contains(id);

    //Every class the character has, in the order first taken (display order: "Dreadnought 6 / Telepath 2")
    public List<string> GetClassesInOrder()
    {
        var result = new List<string>();
        foreach (var taken in classHistory)
            if (!result.Contains(taken)) result.Add(taken);
        return result;
    }

    //The class taken at a character level (1-based); null outside the history
    public string GetClassAtLevel(int characterLevel)
    {
        return characterLevel >= 1 && characterLevel <= classHistory.Count ? classHistory[characterLevel - 1] : null;
    }

    //M32 (3.6): a level taken in the starting (favored) class gives a +1 HP or +1 skill rank
    public bool IsFavoredClassLevel(int characterLevel)
    {
        string classAtLevel = GetClassAtLevel(characterLevel);
        return classAtLevel != null && classAtLevel == StartingClassId;
    }

    //The favored class bonus chosen at a level (None if not a favored class level or not chosen yet)
    public FavoredClassBonus GetFavoredClassBonus(int characterLevel)
    {
        int index = characterLevel - 1;
        return index >= 0 && index < favoredClassBonuses.Count ? favoredClassBonuses[index] : FavoredClassBonus.None;
    }

    //Records a level's choices. Pads with None so the list always lines up with the levels (older saves may be short)
    public void SetFavoredClassBonus(int characterLevel, FavoredClassBonus bonus)
    {
        int index = characterLevel - 1;
        if (index < 0) return;
        while (favoredClassBonuses.Count <= index)
            favoredClassBonuses.Add(FavoredClassBonus.None);
        favoredClassBonuses[index] = bonus;
    }

    //M32 (D12): the class a level-up selects by default: the most levels, ties to the class taken most recently. Null at
    //level 0. Also the class a debug rebuild takes past the stored history (CharacterBuilder)
    public string GetDefaultLevelUpClassId()
    {
        string best = null;
        int bestLevel = 0;

        //Newest to oldest with a strict >, so a tie keeps the class whose latest level is most recent
        for (int i = classHistory.Count - 1; i >= 0; i--)
        {
            int classLevel = GetClassLevel(classHistory[i]);
            if (classLevel > bestLevel)
            {
                best = classHistory[i];
                bestLevel = classLevel;
            }
        }

        return best;
    }

    //M32 (3.10): classes in the order first taken with their levels, e.g. "Dreadnought 6* / Telepath 2". The favored
    //(starting) class is marked with (FC) once the character has a second class. "No class" at level 0
    public string GetClassSummary()
    {
        var classes = GetClassesInOrder();
        if (classes.Count == 0) return "No class";

        var parts = new List<string>();
        foreach (var id in classes)
        {
            string name = ClassDatabase.Get(id)?.displayName ?? id;
            string mark = classes.Count > 1 && id == StartingClassId ? "(FC)" : "";
            parts.Add($"{name} {GetClassLevel(id)}{mark}");
        }

        return string.Join(" / ", parts);
    }

    //M32: the psionic classes the character has, in the order first taken (power points, powers known, power list,
    //key ability). Only one exists today (Telepath)
    public List<ClassDefinition> GetPsionicClasses()
    {
        var result = new List<ClassDefinition>();
        foreach (var id in GetClassesInOrder())
        {
            var classDef = ClassDatabase.Get(id);
            if (classDef != null && classDef.isPsionicClass)
                result.Add(classDef);
        }

        return result;
    }

    public bool HasPsionicClass => GetPsionicClasses().Count > 0;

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
        copy.classHistory = new List<string>(classHistory);
        copy.favoredClassBonuses = new List<FavoredClassBonus>(favoredClassBonuses);
        copy.pendingHitDieRolls = new Dictionary<string, int>(pendingHitDieRolls); //the preview's level-up clears its own copy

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

    //M32: skill ranks every level taken so far gives at the current Cognition: each level's class ranks per level +
    //Cognition modifier, minimum 1 per level. Retroactive ranks from a Cognition increase are the change in this total
    public int GetSkillRanksFromLevels()
    {
        int total = 0;
        foreach (var classId in classHistory)
        {
            var classDef = ClassDatabase.Get(classId);
            if (classDef != null)
                total += GetSkillRanksPerLevel(classDef);
        }
        return total;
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
        GetAttributeScoreParts(attribute, out int baseScore, out int species);
        return baseScore + species;
    }

    //A core attribute score's parts (M33 breakdowns): the base score (level-up increases included) and the species
    //modifier. Species modifiers are part of the score; pregen and creation values are stored before them
    public void GetAttributeScoreParts(StatType attribute, out int baseScore, out int species)
    {
        switch (attribute)
        {
            case StatType.Power: baseScore = power; break;
            case StatType.Agility: baseScore = agility; break;
            case StatType.Endurance: baseScore = endurance; break;
            case StatType.Cognition: baseScore = cognition; break;
            case StatType.Insight: baseScore = insight; break;
            case StatType.Presence: baseScore = presence; break;
            default: baseScore = 0; break;
        }

        //Level-up ability increases are stored apart from the base score (respec clears and replays them, saves keep
        //them as their own list), but for the player they raise the base score itself, so they count as part of it
        abilityScoreIncreases.TryGetValue(attribute, out int increases);
        baseScore += increases;

        species = 0;
        if (!string.IsNullOrEmpty(speciesId))
        {
            var def = SpeciesDatabase.Get(speciesId);
            if (def != null)
                species = def.GetAttributeBonus(attribute, speciesBonusAttribute);
        }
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
        classHistory.Clear(); //M32: rebuilt level by level (BuildToLevel replays a copy; respec starts empty)
        favoredClassBonuses.Clear();
        pendingHitDieRolls.Clear(); //respec re-rolls
    }

    public void NotifyChanged()
    {
        OnCharacterChanged?.Invoke();
    }
}
