using UnityEngine;
using System.Collections.Generic;
using System.Linq;

//M31: a custom character's creation choices, held apart from any character until built. The creation screens (Identity,
//Genotype, Background) and, inside the level-up session, the Class and Attributes screens edit it. Apply writes it to a
//level-0 character the same way a respec rebuilds one, ready for level 1 in a multi-level session
public class CharacterCreationDraft
{
    public string characterId; //generated once, so every rebuild during creation keeps it
    public string name = "";
    public string portraitId = "";
    public string speciesId;
    public string backgroundId;
    public string backgroundFeatChoice = "";
    public List<SkillType> backgroundSkillChoices = new List<SkillType>();
    public string classId; //M32: the level-1 Class screen's default (and its last pick); the class is applied when level 1 is taken

    //Base scores before genotype modifiers (25-point buy, Step 9). A 10 costs nothing
    public int power = 10;
    public int agility = 10;
    public int endurance = 10;
    public int cognition = 10;
    public int insight = 10;
    public int presence = 10;

    //Names used by the rest of the squad, set by the caller (New Game: the squad being built; replacement: the other five)
    public List<string> takenNames = new List<string>();

    //Where a flexible species bonus goes (Promethean +2); cleared when the species changes
    public StatType? speciesBonusAttribute;

    //M31: true for a new character (the Ability Increase screen runs the point buy on the first level). A respec draft
    //(Step 17) sets it false: base scores are kept and only the +1 ability increases are re-chosen
    public bool pointBuy = true;

    //Defaults are the first definition of each kind (ClassDatabase.Get throws on a null key, so a class is always set)
    public CharacterCreationDraft()
    {
        characterId = CharacterData.NewCustomId();
        speciesId = SpeciesDatabase.Definitions.Values.First(s => s.IsAvailableForCreation).speciesId;
        SetBackground(BackgroundDatabase.Definitions.Keys.First()); //also fills automatic picks (Academic: all 3 skills)
        classId = ClassDatabase.Definitions.Keys.First();
    }

    //M31 respec (D8): the character's identity as a draft, with the class at the new-character default (the constructor's
    //first class) and no point buy: name, portrait, species, background picks, base scores and the species bonus are kept.
    //The level-up session's Class screen then offers every class, and ability increases are re-chosen level by level
    public static CharacterCreationDraft ForRespec(CharacterData character)
    {
        return new CharacterCreationDraft
        {
            characterId = character.characterId,
            name = character.name,
            portraitId = character.portraitId,
            speciesId = character.speciesId,
            backgroundId = character.backgroundId,
            backgroundFeatChoice = character.backgroundFeatChoice ?? "",
            backgroundSkillChoices = new List<SkillType>(character.backgroundSkillChoices),
            power = character.power,
            agility = character.agility,
            endurance = character.endurance,
            cognition = character.cognition,
            insight = character.insight,
            presence = character.presence,
            speciesBonusAttribute = character.speciesBonusAttribute,
            pointBuy = false
        };
    }

    //Identity rule (M31-05): a name is required and unique in the squad, ignoring case. takenNames is filled by the caller
    public bool IsNameValid(out string reason)
    {
        string trimmed = (name ?? "").Trim();

        if (trimmed.Length == 0)
        {
            reason = "Enter a name.";
            return false;
        }

        foreach (var taken in takenNames)
        {
            if (string.Equals(taken?.Trim(), trimmed, System.StringComparison.OrdinalIgnoreCase))
            {
                reason = $"Another squad member is already named {taken}.";
                return false;
            }
        }

        reason = null;
        return true;
    }

    //Background feat options: the background's bonus feats that have a definition (Psychic's Wild Talent has none yet)
    public static List<string> GetBackgroundFeatOptions(BackgroundDefinition background)
    {
        var options = new List<string>();
        if (background == null) return options;

        foreach (var id in background.bonusFeatIds)
            if (FeatDatabase.Definitions.ContainsKey(id))
                options.Add(id);

        return options;
    }

    //Changing background clears its picks. A pick count covering the whole skill list (Academic) takes every skill, and a
    //single feat option is taken outright
    public void SetBackground(string id)
    {
        backgroundId = id;
        backgroundSkillChoices.Clear();
        backgroundFeatChoice = "";

        var background = BackgroundDatabase.Get(id);
        if (background == null) return;

        if (background.bonusSkillChoices >= background.bonusClassSkills.Count)
            backgroundSkillChoices.AddRange(background.bonusClassSkills);

        var feats = GetBackgroundFeatOptions(background);
        if (feats.Count == 1)
            backgroundFeatChoice = feats[0];
    }

    //Background rule:exactly the background's pick count of skills from its list, and one feat when it offers any
    public bool IsBackgroundValid(out string reason)
    {
        var background = BackgroundDatabase.Get(backgroundId);
        if (background == null)
        {
            reason = "Choose a background.";
            return false;
        }

        int required = Mathf.Min(background.bonusSkillChoices, background.bonusClassSkills.Count);
        int chosen = backgroundSkillChoices.Count(s => background.bonusClassSkills.Contains(s));
        if (chosen != required)
        {
            reason = $"Choose {required} skill(s) from the {background.displayName} list ({chosen} chosen).";
            return false;
        }

        var feats = GetBackgroundFeatOptions(background);
        if (feats.Count > 0 && !feats.Contains(backgroundFeatChoice))
        {
            reason = "Choose a background feat.";
            return false;
        }

        reason = null;
        return true;
    }

    //Point buy (D1): Pathfinder costs, base scores 7 to 18 before species modifiers, 25 points. A 10 costs nothing.
    //The pregens use the same buy
    public const int PointBuyBudget = 25;
    public const int MinBaseScore = 7;
    public const int MaxBaseScore = 18;

    private static readonly Dictionary<int, int> PointCosts = new Dictionary<int, int>
    {
        { 7, -4 }, { 8, -2 }, { 9, -1 }, { 10, 0 }, { 11, 1 }, { 12, 2 },
        { 13, 3 }, { 14, 5 }, { 15, 7 }, { 16, 10 }, { 17, 13 }, { 18, 17 }
    };

    public static readonly StatType[] Attributes =
    {
        StatType.Power, StatType.Agility, StatType.Endurance,
        StatType.Cognition, StatType.Insight, StatType.Presence
    };

    public static int GetPointCost(int baseScore) => PointCosts.TryGetValue(baseScore, out int cost) ? cost : 0;

    public int GetBaseScore(StatType attribute)
    {
        switch (attribute)
        {
            case StatType.Power: return power;
            case StatType.Agility: return agility;
            case StatType.Endurance: return endurance;
            case StatType.Cognition: return cognition;
            case StatType.Insight: return insight;
            case StatType.Presence: return presence;
            default: return 10;
        }
    }

    public void SetBaseScore(StatType attribute, int value)
    {
        value = Mathf.Clamp(value, MinBaseScore, MaxBaseScore);
        switch (attribute)
        {
            case StatType.Power: power = value; break;
            case StatType.Agility: agility = value; break;
            case StatType.Endurance: endurance = value; break;
            case StatType.Cognition: cognition = value; break;
            case StatType.Insight: insight = value; break;
            case StatType.Presence: presence = value; break;
        }
    }

    public int PointsSpent => Attributes.Sum(a => GetPointCost(GetBaseScore(a)));
    public int PointsLeft => PointBuyBudget - PointsSpent;

    //+1 is allowed below 18 when the next step's extra cost fits the points left
    public bool CanRaise(StatType attribute)
    {
        int score = GetBaseScore(attribute);
        return score < MaxBaseScore && GetPointCost(score + 1) - GetPointCost(score) <= PointsLeft;
    }

    //-1 is allowed above 7 (lowering always returns points)
    public bool CanLower(StatType attribute) => GetBaseScore(attribute) > MinBaseScore;

    //The species grants a bonus the player places (Promethean +2)
    public bool HasFlexibleSpeciesBonus => (SpeciesDatabase.Get(speciesId)?.flexibleAttributeBonus ?? 0) > 0;

    //Scores in range, within budget, and any flexible species bonus placed.  Unspent points are allowed (the screen warns)
    public bool IsPointBuyValid(out string reason)
    {
        foreach (var attribute in Attributes)
        {
            int score = GetBaseScore(attribute);
            if (score < MinBaseScore || score > MaxBaseScore)
            {
                reason = $"{attribute} must be between {MinBaseScore} and {MaxBaseScore} before species modifiers.";
                return false;
            }
        }

        if (PointsLeft < 0)
        {
            reason = $"Over the {PointBuyBudget}-point budget by {-PointsLeft}.";
            return false;
        }

        if (HasFlexibleSpeciesBonus && !speciesBonusAttribute.HasValue)
        {
            reason = "Choose your attribute for your species bonus (click its name).";
            return false;
        }

        reason = null;
        return true;
    }

    //A new level-0 character built from the draft
    public CharacterData Build()
    {
        var data = new CharacterData(characterId, name, 0);
        Apply(data);
        return data;
    }

    //Writes the draft to a character and rebuilds it to level 0 (species and background; M32: no class until level 1, D9).
    //Called again whenever a creation choice changes, so the same character object is kept throughout
    public void Apply(CharacterData data)
    {
        data.name = name;
        data.portraitId = portraitId;
        data.speciesId = speciesId;
        data.backgroundId = backgroundId;
        data.backgroundFeatChoice = backgroundFeatChoice;
        data.backgroundSkillChoices = new List<SkillType>(backgroundSkillChoices);
        data.speciesBonusAttribute = speciesBonusAttribute;

        data.power = power;
        data.agility = agility;
        data.endurance = endurance;
        data.cognition = cognition;
        data.insight = insight;
        data.presence = presence;

        data.isEnemy = false;
        data.followsRoute = false; //custom characters never have a route

        CharacterBuilder.BuildToLevel(data, 0);
    }
}
