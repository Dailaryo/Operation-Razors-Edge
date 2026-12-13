using System.Collections.Generic;
using UnityEngine;

//M30: one level's choices, held apart from the character until they are applied. Built by the level-up screens
//(the player's picks) and by the pregen route (FromPlan: the bypass now, the screens' defaults later).
//ApplyTo is the single place a level's choices are validated and written.
//Apply order: favored class bonus, ability increase, skill ranks, class features, choices, feats, powers
//  - favored class bonus first: a +1 skill rank is spent with this level's ranks
//  - ability increase first: a Cognition increase adds retroactive skill ranks, and attribute prerequisites see it
//  - class features before choices: a Helix upgrade pick can need this level's purchase
//  - choices before feats: a path chosen this level adds its feats to the class bonus list
//  - choices before powers: path options can add power slots
//An unspendable class bonus pick is lost after the feats are applied (ForfeitedBonusPicks)
//An open power slot with nothing left to learn at its level is lost after the powers are applied (ForfeitedPowerSlots)
//A class choice with no selectable option stays pending for a later level instead of holding this one (CountResolvableChoices)
public class LevelUpDraft
{
    public StatType? abilityIncrease;
    public Dictionary<SkillType, int> skillRanks = new Dictionary<SkillType, int>(); //ranks added this level
    public List<string> generalFeatIds = new List<string>(); //character-level picks; granted feats aren't listed (taken automatically)
    public List<string> bonusFeatIds = new List<string>(); //class bonus picks: class bonus list for the path only
    public List<string> classFeatureIds = new List<string>(); //Class features purchased with class resources; currently only Helix Warrior mutations
    public List<string> choiceOptionIds = new List<string>();
    public List<string> powerIds = new List<string>(); //applied in passes, so a pick that needs a slot freed by a tier upgrade can come first
    public CharacterData.FavoredClassBonus favoredClassBonus = CharacterData.FavoredClassBonus.None; //M32: favored class levels only

    //Class bonus picks lost by the last ApplyTo because no eligible bonus-list feat was left (0 = none)
    public int ForfeitedBonusPicks { get; private set; }

    //Power slots lost by the last ApplyTo because nothing was left to learn at their level (0 = none)
    public int ForfeitedPowerSlots { get; private set; }

    //Builds a draft from a pregen route entry for a character that has just gained the level (LevelUp applied).
    //Granted feats in the route are skipped (they're taken automatically). The rest are split with the route rule:
    //a feat on the class bonus list for the path takes a bonus pick while one is left; everything else a general pick
    public static LevelUpDraft FromPlan(PregenLevelPlan step, CharacterData data)
    {
        var draft = new LevelUpDraft
        {
            abilityIncrease = step.asi,
            skillRanks = new Dictionary<SkillType, int>(step.skillRanks),
            classFeatureIds = new List<string>(step.mutations), //TEMP: mutations are only class features purchased at level up until sourcebook class passes
            choiceOptionIds = new List<string>(step.choiceOptions),
            powerIds = new List<string>(step.powers),
            //Only a favored class level takes the route's choice (routes are single class, so every level is one)
            favoredClassBonus = data.IsFavoredClassLevel(data.level) ? step.favoredClassBonus : CharacterData.FavoredClassBonus.None
        };

        var classDef = GetLevelClass(data);
        int bonusLeft = data.bonusFeatPointsAvailable;

        foreach (var featId in step.feats)
        {
            //Granted feats are taken automatically (ApplyFeats), so they aren't picks
            if (data.unlockedFeatIds.Contains(featId)) continue;

            if (bonusLeft > 0 && classDef != null && classDef.IsBonusFeatAllowed(data, featId, step.choiceOptions))
            {
                draft.bonusFeatIds.Add(featId);
                bonusLeft--;
            }
            else
            {
                draft.generalFeatIds.Add(featId);
            }
        }

        return draft;
    }

    //Writes the draft to a character that has just gained the level. Every pick that can't be applied is skipped
    //and described in problems. Returns true when everything applied
    public bool ApplyTo(CharacterData data, List<string> problems)
    {
        int before = problems.Count;
        ForfeitedBonusPicks = 0;
        ForfeitedPowerSlots = 0;

        ApplyFavoredClassBonus(data, problems);
        ApplyAbilityIncrease(data, problems);
        ApplySkillRanks(data, problems);
        ApplyClassFeatures(data, problems);
        ApplyChoices(data, problems);
        ApplyFeats(data, problems);
        ForfeitUnspendableBonusPicks(data);
        ApplyPowers(data, problems);
        ForfeitUnlearnablePowerSlots(data);

        return problems.Count == before;
    }

    //M32: the class this level was taken in (the draft always applies to a character that has just gained the level).
    //Class bonus feat picks are limited to its bonus list (3.3)
    public static ClassDefinition GetLevelClass(CharacterData data)
    {
        string classId = data.GetClassAtLevel(data.level);
        return string.IsNullOrEmpty(classId) ? null : ClassDatabase.Get(classId);
    }

    //M32 (3.6): +1 HP or +1 skill rank on a level taken in the favored (starting) class. Applied first, so the rank is
    //available to the skill ranks applied next (and to the Skill Ranks screen's preview)
    void ApplyFavoredClassBonus(CharacterData data, List<string> problems)
    {
        if (favoredClassBonus == CharacterData.FavoredClassBonus.None) return;

        if (!data.IsFavoredClassLevel(data.level))
        {
            problems.Add("favored class bonus chosen on a level not taken in the favored class");
            return;
        }

        data.SetFavoredClassBonus(data.level, favoredClassBonus);

        if (favoredClassBonus == CharacterData.FavoredClassBonus.HitPoint)
            data.baseMaxHP += 1;
        else
            data.skillRanksAvailable += 1;
    }

    //What the level still leaves open after ApplyTo (empty = the level is complete). The level-up Confirm
    //requires an empty list; the route bypass warns with it
    public List<string> GetUnresolved(CharacterData data)
    {
        var unresolved = new List<string>();

        if (data.featPointsAvailable > 0) unresolved.Add($"{data.featPointsAvailable} feat pick(s)");
        if (data.bonusFeatPointsAvailable > 0) unresolved.Add($"{data.bonusFeatPointsAvailable} class bonus feat pick(s)");
        if (data.skillRanksAvailable > 0) unresolved.Add($"{data.skillRanksAvailable} skill rank(s)");
        if (data.IsFavoredClassLevel(data.level) && favoredClassBonus == CharacterData.FavoredClassBonus.None)
            unresolved.Add("favored class bonus");
        int choicesLeft = CountResolvableChoices(data);
        if (choicesLeft > 0) unresolved.Add($"{choicesLeft} class choice(s)");
        if (CharacterProgression.IsASILevel(data.level) && !abilityIncrease.HasValue) unresolved.Add("ability score increase");
        if (PowerProgression.HasPendingPicks(data)) unresolved.Add("power pick(s)");

        return unresolved;
    }

    //Same picks as another draft (the pregen route check at Confirm). Order doesn't matter, and feats compare as one
    //list: the route's general/bonus split is a rule, not a pick
    public bool Matches(LevelUpDraft other)
    {
        if (other == null) return false;
        if (abilityIncrease != other.abilityIncrease) return false;

        if (skillRanks.Count != other.skillRanks.Count) return false;
        foreach (var kvp in skillRanks)
            if (!other.skillRanks.TryGetValue(kvp.Key, out int ranks) || ranks != kvp.Value) return false;

        return favoredClassBonus == other.favoredClassBonus &&
               SameItems(AllFeats(), other.AllFeats()) &&
               SameItems(classFeatureIds, other.classFeatureIds) &&
               SameItems(choiceOptionIds, other.choiceOptionIds) &&
               SameItems(powerIds, other.powerIds);
    }

    List<string> AllFeats()
    {
        var all = new List<string>(generalFeatIds);
        all.AddRange(bonusFeatIds);
        return all;
    }

    static bool SameItems(List<string> a, List<string> b)
    {
        if (a.Count != b.Count) return false;

        var rest = new List<string>(b);
        foreach (var item in a)
            if (!rest.Remove(item)) return false;

        return true;
    }

    void ApplyAbilityIncrease(CharacterData data, List<string> problems)
    {
        if (!abilityIncrease.HasValue) return;

        if (!CharacterProgression.IsASILevel(data.level))
        {
            problems.Add($"ability increase on a non-increase level ({data.level})");
            return;
        }

        CharacterProgression.ApplyAbilityScoreIncreases(data, abilityIncrease.Value);
    }

    void ApplySkillRanks(CharacterData data, List<string> problems)
    {
        foreach (var kvp in skillRanks)
        {
            SkillType skill = kvp.Key;
            int add = kvp.Value;
            data.skillRanks.TryGetValue(skill, out int current);

            if (!SkillResolver.IsSkillAvailable(data, skill))
            { problems.Add($"{SkillName(skill)} isn't available to this character"); continue; }

            if (add > data.skillRanksAvailable)
            { problems.Add($"{SkillName(skill)}: {add} rank(s) planned, only {data.skillRanksAvailable} available"); continue; }

            //Pathfinder rule: ranks in a skill can never exceed character level
            if (current + add > data.level)
            { problems.Add($"{SkillName(skill)}: {current + add} ranks would exceed the level cap of {data.level}"); continue; }

            data.skillRanks[skill] = current + add;
            data.skillRanksAvailable -= add;
        }
    }

    //Applied in passes so a feat whose prerequisite is another feat in this draft is taken once that one is.
    //Granted feats (background, species) are taken automatically in the same passes as soon as they can be (a granted
    //feat can be another pick's prerequisite). One that can't be taken yet stays granted for a later level, unreported;
    //one already owned another way (Simple Weapons Proficiency, which every class gives) simply never applies
    void ApplyFeats(CharacterData data, List<string> problems)
    {
        var classDef = GetLevelClass(data); //M32: bonus picks are limited to the class taken this level

        var pending = new List<(string featId, bool bonus, bool auto)>();
        foreach (var id in data.unlockedFeatIds) pending.Add((id, false, true));
        foreach (var id in generalFeatIds)
            if (!data.unlockedFeatIds.Contains(id)) pending.Add((id, false, false));
        foreach (var id in bonusFeatIds) pending.Add((id, true, false));

        var reasons = new Dictionary<int, string>();
        bool progress = true;

        while (pending.Count > 0 && progress)
        {
            progress = false;
            reasons.Clear();

            for (int i = pending.Count - 1; i >= 0; i--)
            {
                if (TryTakeFeat(data, classDef, pending[i].featId, pending[i].bonus, out string reason))
                {
                    pending.RemoveAt(i);
                    progress = true;
                }
                else
                {
                    reasons[i] = reason;
                }
            }
        }

        for (int i = 0; i < pending.Count; i++)
            if (!pending[i].auto)
                problems.Add($"{FeatName(pending[i].featId)}: {(reasons.TryGetValue(i, out var r) ? r : "not applied")}");
    }
    //A class bonus pick with no eligible feat left (every feat on the class bonus list for the path is taken, or its
    //prerequisites aren't met) is lost rather than blocking the level. Runs after the choices (path lists) and feats
    void ForfeitUnspendableBonusPicks(CharacterData data)
    {
        if (data.bonusFeatPointsAvailable <= 0 || HasSelectableBonusFeat(data)) return;

        ForfeitedBonusPicks = data.bonusFeatPointsAvailable;
        data.bonusFeatPointsAvailable = 0;
        if (!data.isPreview)
            Debug.Log($"{data.name}: no class bonus feat can be taken, so {ForfeitedBonusPicks} class bonus feat pick(s) are lost.");
    }

    //Any feat on the class bonus list for the path that this character could take with a bonus pick.
    //Granted feats are taken free, so they don't count
    public static bool HasSelectableBonusFeat(CharacterData data)
    {
        var classDef = GetLevelClass(data);
        if (classDef == null) return false;

        foreach (var feat in FeatDatabase.Definitions.Values)
        {
            if (data.unlockedFeatIds.Contains(feat.featId)) continue;
            if (!classDef.IsBonusFeatAllowed(data, feat.featId)) continue;
            if (feat.CanTake(data, out _)) return true;
        }

        return false;
    }

    //Pending class choices that can be made now: for each pending choice, its pending picks up to the number of
    //options currently selectable. A choice with no selectable option (for example a mutation upgrade with no base
    //mutation owned) stays pending for a later level and doesn't hold the level
    public static int CountResolvableChoices(CharacterData data)
    {
        var entries = new Dictionary<string, int>();
        foreach (var nodeId in data.pendingChoiceNodeIds)
            entries[nodeId] = entries.TryGetValue(nodeId, out int n) ? n + 1 : 1;

        int count = 0;
        foreach (var kvp in entries)
        {
            var node = ChoiceNodeDatabase.Get(kvp.Key);
            if (node == null) continue;
            count += Mathf.Min(kvp.Value, node.GetAvailableOptions(data.takenChoiceOptionIds, data).Count);
        }

        return count;
    }

    static bool TryTakeFeat(CharacterData data, ClassDefinition classDef, string featId, bool bonus, out string reason)
    {
        var feat = FeatDatabase.Get(featId);
        if (feat == null) { reason = "not found"; return false; }

        //Granted feats (background/species, held in unlockedFeatIds) are free
        bool granted = data.unlockedFeatIds.Contains(featId);

        if (!granted && bonus)
        {
            if (data.bonusFeatPointsAvailable <= 0) { reason = "no class bonus feat pick left"; return false; }
            if (classDef == null || !classDef.IsBonusFeatAllowed(data, featId))
            { reason = "not on the class bonus feat list"; return false; }
        }
        else if (!granted && data.featPointsAvailable <= 0)
        {
            reason = "no feat picks left";
            return false;
        }

        if (!feat.CanTake(data, out reason)) return false;

        data.equippedFeatIds.Add(featId);
        if (granted) data.unlockedFeatIds.Remove(featId);
        else if (bonus) data.bonusFeatPointsAvailable--;
        else data.featPointsAvailable--;

        return true;
    }

    //TEMP (sourcebook class passes): purchase schemes are Helix Warrior mutations only: a Permanent-regen class resource
    //whose pool is the resource maximum at that class's level (M32: Helix Warrior level, 3.5). 0 = no purchase scheme
    public static int GetClassFeaturePool(CharacterData data)
    {
        int pool = 0;
        foreach (var classId in data.GetClassesInOrder())
        {
            var resource = ClassDatabase.Get(classId)?.resource;
            if (resource != null && resource.regenMode == ClassDefinition.ResourceDefinition.RegenMode.Permanent)
                pool += resource.GetMaxAtLevel(data.GetClassLevel(classId));
        }
        return pool;
    }

    //Owned outright, or replaced by an upgrade tier (an upgrade choice removes the base passive, e.g. Rapid Healing
    //becomes Rapid Healing (Enhanced)), so the base can't be bought again
    public static bool IsClassFeatureOwned(CharacterData data, string passiveId)
    {
        if (data.unlockedPassiveIds.Contains(passiveId)) return true;

        foreach (var id in data.unlockedPassiveIds)
            if (PassiveDatabase.Supersedes(id, passiveId)) return true;

        return false;
    }

    //Any purchaseable class feature this character doesn't own and can affor with the points left
    //TEMP: Only cover Helix Warrior mutations, will need generalization during sourcebook class passes
    public static bool HasAffordableClassFeature(CharacterData data)
    {
        int left = GetClassFeaturePool(data) - data.mutationPointsSpent;

        foreach (var passive in PassiveDatabase.Definitions.Values)
            if (passive.mutationCost > 0 && passive.mutationCost <= left && !IsClassFeatureOwned(data, passive.passiveId))
                return true;

        return false;
    }

    //TEMP: Helix Warrior only until sourcebook class passes
    //Helix Warrior: each mutation costs its PassiveDefinition.mutationCost from the Mutation Point pool
    //(the class resource maximum at this level). Recorded as an unlocked passive; spent MP stays on the character
    void ApplyClassFeatures(CharacterData data, List<string> problems)
    {
        if (classFeatureIds.Count == 0) return;

        int pool = GetClassFeaturePool(data);

        foreach (var passiveId in classFeatureIds)
        {
            var passive = PassiveDatabase.Get(passiveId);
            if (passive == null || passive.mutationCost <= 0)
            { problems.Add($"'{passiveId}' is not a purchasable class feature"); continue; }

            if (IsClassFeatureOwned(data, passiveId))
            { problems.Add($"class feature '{passive.displayName}' is already owned"); continue; }

            int left = pool - data.mutationPointsSpent;
            if (passive.mutationCost > left)
            { problems.Add($"class feature '{passive.displayName}' costs {passive.mutationCost} MP, only {left} of {pool} left"); continue; }

            data.mutationPointsSpent += passive.mutationCost;
            data.unlockedPassiveIds.Add(passiveId);
        }
    }

    //Each option resolves the first pending node that offers it
    void ApplyChoices(CharacterData data, List<string> problems)
    {
        foreach (var optionId in choiceOptionIds)
        {
            string nodeId = null;

            foreach (var pendingId in data.pendingChoiceNodeIds)
            {
                var node = ChoiceNodeDatabase.Get(pendingId);
                if (node != null && node.GetAvailableOptions(data.takenChoiceOptionIds, data)
                    .Exists(o => o.optionId == optionId))
                {
                    nodeId = pendingId;
                    break;
                }
            }

            if (nodeId == null)
            { problems.Add($"{ChoiceOptionName(optionId)} isn't available from any pending class choice"); continue; }

            data.takenChoiceOptionIds.Add(optionId);
            ChoiceNodeDatabase.Get(nodeId)?.options.Find(o => o.optionId == optionId)?.ApplyPassives(data);
            data.pendingChoiceNodeIds.Remove(nodeId);
        }
    }

    //Applied in passes: learning a higher tier frees its lower tier's slot, which another pick may need
    void ApplyPowers(CharacterData data, List<string> problems)
    {
        var pending = new List<string>(powerIds);
        bool progress = true;

        while (pending.Count > 0 && progress)
        {
            progress = false;
            
            for (int i = pending.Count - 1; i >= 0; i--)
            {
                if (PowerProgression.TryLearn(data, pending[i], out _))
                {
                    pending.RemoveAt(i);
                    progress = true;
                }
            }
        }

        foreach (var powerId in pending)
        {
            PowerProgression.CanLearn(data, powerId, out string reason);
            problems.Add($"can't learn {PowerName(powerId)}: {reason}");
        }
    }

    //An open power slot with nothing left to learn at its level (every class-list power of that level known, or
    //granted by a known higher tier) is lost rather than blocking the level. Runs after the powers. Recorded on the
    //character, since power slots are otherwise recalculated from the level and path
    void ForfeitUnlearnablePowerSlots(CharacterData data)
    {
        var allowance = PowerProgression.GetAllowance(data);
        var known = PowerProgression.GetKnownCounts(data);

        for (int level = 0; level < PowerProgression.PowerLevelCount; level++)
        {
            int open = allowance[level] - known[level];
            if (open <= 0) continue;

            int lost = open - Mathf.Min(open, PowerProgression.CountLearnable(data, level));
            for (int i = 0; i < lost; i++)
                data.forfeitedPowerSlots.Add(level);

            ForfeitedPowerSlots += lost;
        }

        if (ForfeitedPowerSlots > 0 && !data.isPreview)
            Debug.Log($"{data.name}: no power is left to learn for {ForfeitedPowerSlots} open power slot(s), so they are lost.");
    }

    //Player-facing names for problem messages (raw IDs only when the definition is missing)
    static string FeatName(string id) => FeatDatabase.Get(id)?.displayName ?? id;
    static string PowerName(string id) => PowerDatabase.Get(id)?.DisplayName ?? id;
    static string SkillName(SkillType skill) =>
        SkillDatabase.Definitions.TryGetValue(skill.ToString(), out var def) ? def.displayName : skill.ToString();

    static string ChoiceOptionName(string optionId)
    {
        foreach (var node in ChoiceNodeDatabase.Definitions.Values)
        {
            var option = node.options.Find(o => o.optionId == optionId);
            if (option != null) return $"{node.displayName}: {option.displayName}";
        }
        return optionId;
    }
}
