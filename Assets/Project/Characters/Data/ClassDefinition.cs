using UnityEngine;
using System.Collections.Generic;

public class ClassDefinition
{
    //Identity
    public string classId;
    public string displayName;
    public string rulesText; //Class screen description pane and tooltips; unset shows "Description pending" (sourcebook class passes)
    public string flavorText; //M33: optional flavor, shown under the rules text in a different style
    public StatType statBias;

    //Combat Progression
    public enum BABProgression { Full, ThreeQuarters, Half}
    public BABProgression babProgression;

    //HP growth: hit die size (6, 8, 10, 12). Level 1 is the maximum, later levels roll (GetHitDieResult)
    public int hitDie;

    //Skill growth
    public int skillRanksPerLevel;

    //Saving Throw Progression
    public enum SaveProgression { Good, Poor}
    public SaveProgression resolveSave;
    public SaveProgression responseSave;
    public SaveProgression focusSave;

    //Feat Cadence
    //List of levels that award a feat point
    public List<int> featCadence;

    //Class bonus feats: base list (every class feat level) plus additions unlocked by a taken path option
    public List<string> bonusFeatIds = new List<string>();
    public Dictionary<string, List<string>> pathBonusFeatIds = new Dictionary<string, List<string>>();

    //True if featId may be taken with a class bonus feat pick (bonusFeatPointsAvailable) by this character.
    //pendingOptionIds: path options chosen this level but not applied yet (the pregen route split in
    //LevelUpDraft.FromPlan). Enforced by the pregen route bypass and the level-up Class bonus feats screen
    public bool IsBonusFeatAllowed(CharacterData data, string featId, List<string> pendingOptionIds = null)
    {
        if (bonusFeatIds.Contains(featId)) return true;

        foreach (var kvp in pathBonusFeatIds)
        {
            bool pathTaken = data.takenChoiceOptionIds.Contains(kvp.Key) ||
                             (pendingOptionIds != null && pendingOptionIds.Contains(kvp.Key));
            if (pathTaken && kvp.Value.Contains(featId))
                return true;
        }

        return false;
    }

    //Class Skills
    public List<SkillType> classSkills;

    //Weapon proficiencies
    public List<WeaponTag> weaponProficiencies;

    //Feats every class grants (current and future classes): equipped at build, no feat point
    public static readonly List<string> UniversalClassFeatIds = new List<string>
    {
        FeatIds.SimpleWeaponsProficiency,
    };

    //Level Table
    public Dictionary<int, List<ClassLevelEntry>> levelTable;

    //M33: each level-10 path option's Apotheosis (a passive or action ID), for the Class screen and the path options.
    //Null = not implemented yet (Artillerist). Set in each class's Create()
    public Dictionary<string, string> apotheosisIds = new Dictionary<string, string>();
    public ResourceDefinition resource;

    //Psionic dependencies
    public bool isPsionicClass = false;
    public StatType psionicKeyAbility = StatType.Insight;
    public Dictionary<int, int> powerPointProgression;
    public ManifestationType manifestationType;
    //Powers Discovered: class level -> powers known per power level (index 0 = 0-level ... 9 = 9th)
    public Dictionary<int, int[]> powersDiscovered;
    //Powers this class is able to learn
    public List<string> powerListIds = new List<string>();

    public class ClassLevelEntry
    {
        public List<string> actionUnlockIds;
        public List<string> passiveIds;
        public string choiceNodeId;
        public string prerequisiteOptionId; // null = always applies
        public List<int> bonusPowerSlots; //each entry = one extra power known of that power level
        public List<string> grantedItemIds; //class feature items created at this level (Power Crystal)

        public ClassLevelEntry(
            List<string> actionUnlockIds = null,
            List<string> passiveIds = null,
            string choicNodeId = null,
            string prerequisiteOptionId = null,
            List<int> bonusPowerSlots = null,
            List<string> grantedItemIds = null)
        {
            this.actionUnlockIds = actionUnlockIds ?? new List<string>();
            this.passiveIds = passiveIds ?? new List<string>();
            this.choiceNodeId = choicNodeId;
            this.prerequisiteOptionId = prerequisiteOptionId;
            this.bonusPowerSlots = bonusPowerSlots ?? new List<int>();
            this.grantedItemIds = grantedItemIds ?? new List<string>();
        }
    }

    //Constructor
    public ClassDefinition(
        string classId,
        string diplayName,
        StatType statBias,
        BABProgression babProgression,
        int hitDie,
        int skillRanksPerLevel,
        SaveProgression resolveSave,
        SaveProgression responseSave,
        SaveProgression focusSave,
        List<int> featCadence,
        List<SkillType> classSkills = null,
        List<WeaponTag> weaponProficiencies = null,
        Dictionary<int, List<ClassLevelEntry>> levelTable = null)
    {
        this.classId = classId;
        this.displayName = diplayName;
        this.statBias = statBias;
        this.babProgression = babProgression;
        this.hitDie = hitDie;
        this.skillRanksPerLevel = skillRanksPerLevel;
        this.resolveSave = resolveSave;
        this.responseSave = responseSave;
        this.focusSave  = focusSave;
        this.featCadence = featCadence ?? new List<int>();
        this.classSkills = classSkills ?? new List<SkillType>();
        this.weaponProficiencies = weaponProficiencies ?? new List<WeaponTag>();
        this.levelTable = levelTable ?? new Dictionary<int, List<ClassLevelEntry>>();
    }

    //BAB Calculation
    public int GetBAB(int level)
    {
        return CalculateBAB(babProgression, level);
    }

    //Shared BAB curve: also used by EnemyFactory progression profiles (no ClassDefinition instance)
    public static int CalculateBAB(BABProgression progression, int level)
    {
        switch (progression)
        {
            case BABProgression.Full: return level;
            case BABProgression.ThreeQuarters: return Mathf.FloorToInt(level * 0.75f);
            case BABProgression.Half: return Mathf.FloorToInt(level * 0.5f);
            default: return 0;
        }
    }

    //This class's class skills: its list, plus Autohypnosis and Psicraft for a psionic class
    public List<SkillType> GetClassSkillList()
    {
        var list = new List<SkillType>(classSkills);
        if (isPsionicClass)
        {
            if (!list.Contains(SkillType.Autohypnosis)) list.Add(SkillType.Autohypnosis);
            if (!list.Contains(SkillType.Psicraft)) list.Add(SkillType.Psicraft);
        }
        return list;
    }

    //Adds this class's skills to the character's class skills (first level in the class, ApplyFirstLevel)
    public void ApplyClassSkills(CharacterData data)
    {
        foreach (var skill in GetClassSkillList())
            if (!data.classSkills.Contains(skill))
                data.classSkills.Add(skill);
    }

    //Equips the feats every class grants (UniversalClassFeatIds) on the first level in the class (ApplyFirstLevel)
    public void ApplyClassFeats(CharacterData data)
    {
        foreach (var featId in UniversalClassFeatIds)
            if (!data.equippedFeatIds.Contains(featId))
                data.equippedFeatIds.Add(featId);
    }

    //M32 (D9, D13): the first level in this class, at any character level. The background has already made its skill
    //picks class skills at level 0; a pick this class also lists gains +1 competence once. Psionic Affinity applies on the
    //character's first psionic class level (D8).
    //DEFERRED (sourcebook passes): class weapon proficiency feats are granted here on any first level; class armor
    //proficiency feats only when data.level == 1 (starting class, D4)
    void ApplyFirstLevel(CharacterData data)
    {
        ApplyClassSkills(data);

        if (!string.IsNullOrEmpty(data.backgroundId))
            BackgroundDatabase.Get(data.backgroundId)?.ApplyClassOverlap(data, GetClassSkillList());

        ApplyClassFeats(data);

        if (isPsionicClass && CountPsionicLevels(data) == 1 && !string.IsNullOrEmpty(data.speciesId))
        {
            int bonus = SpeciesDatabase.Get(data.speciesId)?.manifesterLevelBonus ?? 0;
            if (bonus > 0)
            {
                data.manifesterLevel += bonus;
                if (!data.isPreview)
                    Debug.Log($"{data.name}: first psionic class level, species adds +{bonus} manifester level");
            }
        }
    }

    //Levels the character has in psionic classes (classHistory already includes the level being applied)
    static int CountPsionicLevels(CharacterData data)
    {
        int count = 0;
        foreach (var id in data.classHistory)
            if (ClassDatabase.Get(id)?.isPsionicClass == true)
                count++;
        return count;
    }

    //LevelUp Application
    //Called by CharacterData.LevelUp() - mutates CharacterData only. M32: data.level is the new character level (Hit Dice
    //rules); classLevel is the new level in this class (feat cadence, level table)
    public void ApplyLevelUp(CharacterData data, int classLevel, int? hitDieRoll = null)
    {
        //HP (M30): the hit die result is stored per level, so an Endurance change recalculates from the original rolls
        int roll = GetHitDieResult(data, data.level, hitDieRoll); //Hit Dice rule: character level (level 1 = maximum)
        int endMod = CharacterProgression.GetAbilityModifier(data.GetAttributeScore(StatType.Endurance));
        int hpGain = GetHitPointsForRoll(roll, endMod);

        data.hitDieRolls.Add(roll);
        data.baseMaxHP += hpGain;

        if (!data.isEnemy && !data.isPreview)
            Debug.Log($"{data.name} HP: d{hitDie} {(data.level <= 1 ? "maximum" : "roll")} {roll} " +
                          $"{(endMod >= 0 ? "+" : "-")} {Mathf.Abs(endMod)} Endurance = +{hpGain} HP");

        //M32: the first level in this class, at any character level (class skills, background overlap, class feats)
        if (classLevel == 1)
            ApplyFirstLevel(data);

        //Class bonus feat cadence: a separate pick, limited to this class's bonus list (IsBonusFeatAllowed).
        //Character-level feats stay on featPointsAvailable (CharacterData.LevelUp)
        if (featCadence.Contains(classLevel))
        {
            data.bonusFeatPointsAvailable++;
            if (!data.isEnemy)
                CombatLog.Add($"{data.name} earned a class bonus feat pick! ({data.bonusFeatPointsAvailable} available)");
            if (!data.isPreview)
                AudioEventBus.Fire(AudioEventIds.GameFlow.FeatEarned);
        }

        //Action unlocks - record IDs on CharacterData for ClassActionSource to read
        if (levelTable.TryGetValue(classLevel, out var entries))
        {
            foreach (var entry in entries)
            {
                //Path-gated entries (actions, passives AND choice nodes) apply only on the taken path
                if (entry.prerequisiteOptionId != null &&
                    !data.takenChoiceOptionIds.Contains(entry.prerequisiteOptionId))
                    continue;

                foreach (var id in entry.actionUnlockIds)
                    if (!data.unlockedActions.Contains(id))
                        data.unlockedActions.Add(id);

                foreach (var id in entry.passiveIds)
                    if (!data.unlockedPassiveIds.Contains(id))
                        data.unlockedPassiveIds.Add(id);

                foreach (var itemId in entry.grantedItemIds)
                    ClassItemGrants.Grant(data, classId, itemId);

                if (!data.isEnemy && entry.choiceNodeId != null)
                {
                    //One pending entry per pick: the node stays pending until every pick is made
                    var node = ChoiceNodeDatabase.Get(entry.choiceNodeId);
                    int picks = node != null ? node.GetPickCount(data) : 1;
                    for (int i = 0; i < picks; i++)
                        data.pendingChoiceNodeIds.Add(entry.choiceNodeId);
                }
            }
        }

        // Psionic progression
        if (isPsionicClass)
        {
            data.manifesterLevel++;
            if (!data.isPreview)
                Debug.Log($"{data.name}: Manifester level increased to {data.manifesterLevel}");
        }

        if (!data.isPreview)
            Debug.Log($"{data.name} leveled up to {data.level} [{displayName} {classLevel}]");
    }

    public int GetSaveBonus(SaveProgression progression, int level)
    {
        return CalculateSaveBonus(progression, level);
    }

    //Shared save curve: also used by EnemyFactory progression profiles (no ClassDefinition instance)
    public static int CalculateSaveBonus(SaveProgression progression, int level)
    {
        switch (progression)
        {
            case SaveProgression.Good: return 2 + Mathf.FloorToInt(level / 2f);
            case SaveProgression.Poor: return Mathf.FloorToInt(level / 3f);
            default: return 0;
        }
    }

    public class ResourceDefinition
    {
        public string resourceId;
        public string displayName;
        public string rulesText; //M33: tooltip text (what the pool is for, how it refills); placeholders in step 19
        public string flavorText; //M33: optional flavor, shown under the rules text in a different style

        public enum RegenMode
        {
            None, //No passive regen
            PerTurn, //regens flat amount each turn
            PerAction, //regens on specific action types
            FullOnCombatStart, //starts full, no regen during combat
            Permanent //MP is spent permanently at level-up; never refreshes
        }

        public RegenMode regenMode;
        public int baseMax;
        public int regenAmount; //meaningful for PerTurn only, 0 otherwise

        public ResourceDefinition(
        string resourceId,
        string displayName,
        RegenMode regenMode,
        int baseMax,
        int regenAmount = 0)
        {
            this.resourceId = resourceId;
            this.displayName = displayName;
            this.regenMode = regenMode;
            this.baseMax = baseMax;
            this.regenAmount = regenAmount;
        }

        // Returns the maximum resource pool at a level in this class (M32: class level, not character level).
        // Override in subclasses or via virtual dispatch if needed.
        // Default: returns baseMax for all non-scaling resources.
        public virtual int GetMaxAtLevel(int level)
        {
            return baseMax;
        }
    }

    public bool IsProficientWith(WeaponTag tag)
    {
        return weaponProficiencies.Contains(tag);
    }

    //M30 HP: one level's hit die result. Level 1 is the die maximum; later levels use the pre-rolled value
    //(level-up session) or roll now. Class-built enemies take the average instead, rounding up on odd levels
    //and down on even levels (d8: 5, 4, 5, 4)
    public int GetHitDieResult(CharacterData data, int level, int? preRolled)
    {
        if (data.isEnemy) return GetAverageHitDie(level);
        if (level <= 1) return hitDie;
        return preRolled ?? RollHitDie(level);
    }

    //Rolls this class's hit die for a level (level 1 is always the maximum)
    public int RollHitDie(int level)
    {
        return level <= 1 ? hitDie : Random.Range(1, hitDie + 1);
    }

    public int GetAverageHitDie(int level)
    {
        float average = (hitDie + 1) / 2f;
        return level % 2 == 1 ? Mathf.CeilToInt(average) : Mathf.FloorToInt(average);
    }

    //Hit points one level gives: hit die result + Endurance modifier, minimum 1 (d20)
    public static int GetHitPointsForRoll(int roll, int enduranceModifier)
    {
        return Mathf.Max(1, roll + enduranceModifier);
    }
}
