using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static LevelUpStats;

//M30 level-up Confirm screen: everything this level-up will write, read from the draft and the preview, as section
//headers followed by their items. Clicking an item shows its description. Also lists what is lost with nothing left to
//take (class bonus feat picks, power slots) and class choices carried to a later level. Anything still to choose, or
//any problem, is on the problems line and keeps Confirm disabled (LevelUpUIController.RefreshNavigation).
//Rows reuse FeatRow (name button only; the pick button is hidden)
public class ConfirmScreen : LevelUpScreen
{
    [SerializeField] private TMP_Text countersText;
    [SerializeField] private Transform rowContainer; //the scroll view's content
    [SerializeField] private FeatRow rowTemplate;    //inactive template row

    public override LevelUpUIController.Screen ScreenId => LevelUpUIController.Screen.Confirm;

    private readonly List<FeatRow> spawnedRows = new List<FeatRow>();
    private LevelUpUIController session;

    public override void Show(LevelUpUIController session)
    {
        this.session = session;

        foreach (var row in spawnedRows)
            Destroy(row.gameObject);
        spawnedRows.Clear();

        var before = session.Character;
        var after = session.Preview;
        var leveled = session.LeveledBase;
        var draft = session.Draft;
        var classDef = LevelUpDraft.GetLevelClass(leveled); //M32: the class this level is taken in

        if (countersText != null)
            countersText.text = $"{before.name}: level {before.level} -> {after.level}    " +
                                (classDef != null ? $"({classDef.displayName} {leveled.GetClassLevel(classDef.classId)})" : "");

        //Pregen route: confirming another class, or picks that differ from it, takes the pregen off its route for good
        if (session.LeavesRoute)
        {
            AddHeader("Pregen route");
            AddItem($"This class or these picks differ from {before.name}'s route. Confirming takes {before.name} off the " +
                    "route for good: no pre-selected picks at later levels.");
        }

        //Character
        AddHeader("Character");

        GetUnitStats(before, out int hpBefore, out int ppBefore);
        GetUnitStats(after, out int hpAfter, out int ppAfter);
        AddItem($"Hit points: {hpBefore} -> {hpAfter}");

        if (after.HasPsionicClass)
            AddItem($"Power points: {ppBefore} -> {ppAfter}");

        if (draft.abilityIncrease.HasValue)
        {
            var stat = draft.abilityIncrease.Value;
            AddItem($"Ability Increase: {stat} {before.GetAttributeScore(stat)} -> {after.GetAttributeScore(stat)}");
        }

        //Skill Ranks
        if (draft.skillRanks.Count > 0)
        {
            AddHeader("Skill Ranks");
            foreach (var kvp in draft.skillRanks)
            {
                var def = SkillDatabase.Definitions[kvp.Key.ToString()];
                after.skillRanks.TryGetValue(kvp.Key, out int ranks);
                AddItem($"{def.displayName} +{kvp.Value}   (ranks {ranks})", def.displayName, def.description);
            }
        }

        //Class Features
        if (draft.classFeatureIds.Count > 0)
        {
            AddHeader("Class Features");
            foreach (var id in draft.classFeatureIds)
            {
                var passive = PassiveDatabase.Get(id);
                if (passive == null) continue;
                AddItem($"{passive.displayName} ({passive.mutationCost} MP)", passive.displayName, passive.description);
            }
        }

        //Class choices, including those carried to a later level (Confirm needs every selectable choice made, so
        //whatever is still pending has no option available yet)
        int carried = after.pendingChoiceNodeIds.Count;
        if (draft.choiceOptionIds.Count > 0 || carried > 0)
        {
            AddHeader("Class Choices");
            foreach (var optionId in draft.choiceOptionIds)
            {
                var option = FindOption(optionId, out var node);
                if (option == null) continue;
                AddItem($"{node.displayName}: {option.displayName}", option.displayName, option.description);
            }

            if (carried > 0)
                AddItem($"{carried} class choice(s) carried to a later level: no option available yet");
        }

        //Feats: picks, plus granted feats taken automatically this level
        var autoGranted = new List<string>();
        foreach (var id in after.equippedFeatIds)
            if (leveled.unlockedFeatIds.Contains(id) && !leveled.equippedFeatIds.Contains(id) && !autoGranted.Contains(id))
                autoGranted.Add(id);

        if (draft.generalFeatIds.Count > 0 || draft.bonusFeatIds.Count > 0 || autoGranted.Count > 0 || draft.ForfeitedBonusPicks > 0)
        {
            AddHeader("Feats");
            foreach (var id in autoGranted)
                AddFeat(id, "granted, taken automatically");
            foreach (var id in draft.generalFeatIds)
                AddFeat(id, null);
            foreach (var id in draft.bonusFeatIds)
                AddFeat(id, "class bonus");

            if (draft.ForfeitedBonusPicks > 0)
                AddItem($"{draft.ForfeitedBonusPicks} class bonus feat pick(s) lost: no class bonus feat left to take");
        }

        //Powers
        if (draft.powerIds.Count > 0 || draft.ForfeitedPowerSlots > 0)
        {
            AddHeader("Powers");
            foreach (var id in draft.powerIds)
            {
                var power = PowerDatabase.Get(id);
                if (power == null) continue;

                var replaced = FindReplacedTier(leveled, after, power);
                string text = power.DisplayName + (replaced != null ? $"    (replaces {replaced.DisplayName})" : "");
                AddItem(text, power.DisplayName, PowersScreen.Describe(power));
            }

            if (draft.ForfeitedPowerSlots > 0)
                AddItem($"{draft.ForfeitedPowerSlots} power slot(s) lost: no power left to learn");
        }
    }

    void AddFeat(string featId, string note)
    {
        var feat = FeatDatabase.Get(featId);
        if (feat == null) return;
        AddItem(feat.displayName + (note != null ? $"   ({note})" : ""), feat.displayName, feat.description);
    }

    void AddHeader(string text)
    {
        var row = SpawnRow();
        if (row.nameLabel != null)
            row.nameLabel.text = $"<b>{text}</b>";
        row.nameButton.onClick.RemoveAllListeners();
    }

    //title null: a plain string line with no description to show
    void AddItem(string text, string title = null, string description = null)
    {
        var row = SpawnRow();
        if (row.nameLabel != null)
            row.nameLabel.text = $"    {text}";

        row.nameButton.onClick.RemoveAllListeners();
        if (title != null)
            row.nameButton.onClick.AddListener(() => session.ShowDescription(title, description));
    }

    FeatRow SpawnRow()
    {
        var row = Instantiate(rowTemplate, rowContainer);
        row.gameObject.SetActive(true);
        row.pickButton.gameObject.SetActive(false);
        spawnedRows.Add(row);
        return row;
    }

    static ChoiceNodeDefinition.ChoiceOption FindOption(string optionId, out ChoiceNodeDefinition node)
    {
        foreach (var candidate in ChoiceNodeDatabase.Definitions.Values)
        {
            var option = candidate.options.Find(o =>  o.optionId == optionId);
            if (option != null)
            {
                node = candidate;
                return option;
            }
        }

        node = null;
        return null;
    }

    //The known lower tier this power's level-up removes (known before, gone after)
    static PsionicPowerDefinition FindReplacedTier(CharacterData before, CharacterData after, PsionicPowerDefinition power)
    {
        foreach (var id in before.knownPowerIds)
        {
            if (after.knownPowerIds.Contains(id)) continue;
            var known = PowerDatabase.Get(id);
            if (known != null && known.IsLowerTierOf(power)) return known;
        }
        return null;
    }
}
