using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Text;
using TMPro;

//Level-up Class screen (M32). Every class is selectable: classes the character has show their next class level, the rest
//level 1. Selecting a class restarts the level with it (LevelUpUIController.SelectClass: picks cleared, preview rebuilt);
//the default is the class with the most levels, ties to the most recent (D12). The description shows what that class level
//gives, the single-class milestones still reachable, and one factual line for each Apotheosis this pick puts out of reach
//(D5). On a favored class level (the starting class, or any class at character level 1) a pair of buttons below the
//description picks the favored class bonus (+1 HP or +1 skill rank, D11); the player can't continue without one
public class ClassScreen : LevelUpScreen
{
    [SerializeField] private Transform classListContainer;
    [SerializeField] private Button classButtonTemplate;      //inactive template, cloned per class and per favored bonus button
    [SerializeField] private Transform favoredBonusContainer; //M32: DescriptionPane, so the buttons sit below the description

    private readonly List<Button> spawnedButtons = new List<Button>();
    private readonly List<Button> spawnedFavoredButtons = new List<Button>();

    public override LevelUpUIController.Screen ScreenId => LevelUpUIController.Screen.Class;

    public override void Show(LevelUpUIController session)
    {
        ClearButtons();

        var character = session.Character;

        foreach (var classDef in ClassDatabase.Definitions.Values)
        {
            bool selected = classDef.classId == session.ChosenClassId;
            int nextClassLevel = character.GetClassLevel(classDef.classId) + 1;

            var button = Instantiate(classButtonTemplate, classListContainer);
            button.gameObject.SetActive(true);
            spawnedButtons.Add(button);

            var label = button.GetComponentInChildren<TMP_Text>();
            if (label != null)
            {
                string text = $"{classDef.displayName} {nextClassLevel}";
                label.text = selected ? $"<b>{text}</b>    (selected)" : text;
            }

            var captured = classDef;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => session.SelectClass(captured.classId));
            TooltipTrigger.Attach(button, "def:" + captured.classId, session.PreviewUnit); //M33
        }

        if (string.IsNullOrEmpty(session.ChosenClassId)) return;

        var chosen = ClassDatabase.Get(session.ChosenClassId);
        if (chosen == null) return;

        int chosenLevel = character.GetClassLevel(chosen.classId) + 1;
        session.ShowDescription($"{chosen.displayName} {chosenLevel}", Describe(session, chosen));

        if (IsFavoredLevel(session))
            AddFavoredBonusButtons(session);
    }

    //M32 (D11): a favored class level needs its bonus before the Skill Ranks screen (a +1 rank is spent there)
    public override bool CanContinue(LevelUpUIController session, out string reason)
    {
        if (IsFavoredLevel(session) && session.Draft.favoredClassBonus == CharacterData.FavoredClassBonus.None)
        {
            reason = "Choose the favored class bonus: +1 HP or +1 skill rank.";
            return false;
        }

        reason = null;
        return true;
    }

    //The favored bonus buttons live in the shared description pane, so they go when this screen does
    void OnDisable()
    {
        ClearButtons();
    }

    static bool IsFavoredLevel(LevelUpUIController session)
    {
        return session.LeveledBase != null && session.LeveledBase.IsFavoredClassLevel(session.NewLevel);
    }

    void ClearButtons()
    {
        foreach (var button in spawnedButtons)
            if (button != null) Destroy(button.gameObject);
        spawnedButtons.Clear();

        foreach (var button in spawnedFavoredButtons)
            if (button != null) Destroy(button.gameObject);
        spawnedFavoredButtons.Clear();
    }

    void AddFavoredBonusButtons(LevelUpUIController session)
    {
        var container = favoredBonusContainer != null ? favoredBonusContainer : classListContainer;
        AddFavoredButton(session, container, CharacterData.FavoredClassBonus.HitPoint, "Favored class bonus: +1 HP");
        AddFavoredButton(session, container, CharacterData.FavoredClassBonus.SkillRank, "Favored class bonus: +1 skill rank");
    }

    void AddFavoredButton(LevelUpUIController session, Transform container, CharacterData.FavoredClassBonus bonus, string text)
    {
        var button = Instantiate(classButtonTemplate, container);
        button.gameObject.SetActive(true);
        spawnedFavoredButtons.Add(button);

        var label = button.GetComponentInChildren<TMP_Text>();
        if (label != null)
            label.text = session.Draft.favoredClassBonus == bonus ? $"<b>{text}</b>    (selected)" : text;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => session.SetFavoredClassBonus(bonus));
    }

    //What the next level in this class gives, the class's progression, and the single-class milestones (3.7)
    static string Describe(LevelUpUIController session, ClassDefinition classDef)
    {
        var character = session.Character;
        int classLevel = character.GetClassLevel(classDef.classId) + 1;
        int newLevel = session.NewLevel;
        var sb = new StringBuilder();

        sb.AppendLine(string.IsNullOrWhiteSpace(classDef.rulesText) ? "Description pending" : classDef.rulesText);
        sb.AppendLine();

        //This class level
        sb.AppendLine($"<b>{classDef.displayName} {classLevel}</b> (character level {newLevel})");
        sb.AppendLine($"Hit die: d{classDef.hitDie}{(newLevel <= 1 ? " (maximum at level 1)" : "")}");
        sb.AppendLine($"Skill ranks: {character.GetSkillRanksPerLevel(classDef)} " +
                      $"(class {classDef.skillRanksPerLevel} + Cognition modifier, minimum 1)");
        sb.AppendLine($"Base attack {Signed(BabGain(classDef, classLevel))}, " +
                      $"Resolve {Signed(SaveGain(classDef, classDef.resolveSave, classLevel))}, " +
                      $"Response {Signed(SaveGain(classDef, classDef.responseSave, classLevel))}, " +
                      $"Focus {Signed(SaveGain(classDef, classDef.focusSave, classLevel))}");

        var features = GetFeatures(character, classDef, classLevel);
        sb.AppendLine("Features: " + (features.Count > 0 ? string.Join(", ", features) : "none"));

        if (classDef.featCadence.Contains(classLevel))
            sb.AppendLine("Class bonus feat pick");

        if (classDef.resource != null)
        {
            int before = classLevel > 1 ? classDef.resource.GetMaxAtLevel(classLevel - 1) : 0;
            int after = classDef.resource.GetMaxAtLevel(classLevel);
            if (after != before)
                sb.AppendLine($"{classDef.resource.displayName} maximum: {before} -> {after}");
        }

        if (classDef.isPsionicClass)
            sb.AppendLine("Manifester level +1");

        if (classLevel == 1)
        {
            var skills = new List<string>();
            foreach (var skill in classDef.GetClassSkillList())
                skills.Add(SkillName(skill));
            sb.AppendLine("Class skills: " + (skills.Count > 0 ? string.Join(", ", skills) : "none") +
                          " (background picks on this list gain +1 competence)");
        }

        //Progression
        sb.AppendLine();
        sb.AppendLine($"Base attack: {BabText(classDef.babProgression)}");
        sb.AppendLine($"Saves: Resolve {classDef.resolveSave}, Response {classDef.responseSave}, Focus {classDef.focusSave}");
        if (classDef.isPsionicClass)
            sb.AppendLine($"Psionic class (key ability: {classDef.psionicKeyAbility})");

        //Single-class milestones still reachable with every remaining level in this class
        int levelsLeft = CharacterProgression.MaxLevel - newLevel;
        if (classLevel < 10 && classLevel + levelsLeft >= 10)
            sb.AppendLine($"Path at {classDef.displayName} 10");
        if (classLevel < 20 && classLevel + levelsLeft >= 20)
            sb.AppendLine($"Apotheosis at {classDef.displayName} 20: {ApotheosisLinks(character, classDef)}");

        //D5: one factual line for each Apotheosis this pick puts out of reach (no warning)
        foreach (var otherId in character.GetClassesInOrder())
        {
            if (otherId == classDef.classId) continue;

            int otherLevel = character.GetClassLevel(otherId);
            bool reachableBefore = otherLevel + (CharacterProgression.MaxLevel - character.level) >= 20;
            bool reachableAfter = otherLevel + (CharacterProgression.MaxLevel - newLevel) >= 20;
            if (reachableBefore && !reachableAfter)
            {
                string otherName = ClassDatabase.Get(otherId)?.displayName ?? otherId;
                sb.AppendLine($"{otherName} Apotheosis can no longer be reached (needs {otherName} 20)");
            }
        }

        return sb.ToString();
    }

    //M33: each path's Apotheosis as a link (the pane fills [[id]]), or only the taken path's once one is chosen.
    //A path without one yet shows "pending"
    static string ApotheosisLinks(CharacterData character, ClassDefinition classDef)
    {
        bool pathTaken = false;
        foreach (var pathId in classDef.apotheosisIds.Keys)
            if (character.takenChoiceOptionIds.Contains(pathId)) pathTaken = true;

        var parts = new List<string>();
        foreach (var kvp in classDef.apotheosisIds)
        {
            if (pathTaken && !character.takenChoiceOptionIds.Contains(kvp.Key)) continue;

            string apotheosis = kvp.Value != null ? $"[[{kvp.Value}]]" : "pending";
            parts.Add($"{SourceNames.Get(kvp.Key)}: {apotheosis}");
        }
        return parts.Count > 0 ? string.Join(", ", parts) : "pending";
    }

    //Level table entries at this class level: actions, passives, class choices and items (path-gated ones on the taken path)
    static List<string> GetFeatures(CharacterData character, ClassDefinition classDef, int classLevel)
    {
        var features = new List<string>();
        if (classDef.levelTable == null || !classDef.levelTable.TryGetValue(classLevel, out var entries)) return features;

        foreach (var entry in entries)
        {
            if (entry.prerequisiteOptionId != null && !character.takenChoiceOptionIds.Contains(entry.prerequisiteOptionId))
                continue;

            foreach (var id in entry.actionUnlockIds)
                features.Add(ActionDatabase.Get(id)?.DisplayName ?? id);
            foreach (var id in entry.passiveIds)
                features.Add(PassiveDatabase.Get(id)?.displayName ?? id);
            if (entry.choiceNodeId != null)
                features.Add("Choice: " + (ChoiceNodeDatabase.Get(entry.choiceNodeId)?.displayName ?? entry.choiceNodeId));
            foreach (var id in entry.grantedItemIds)
                features.Add(ItemDatabase.Get(id)?.displayName ?? id);
        }

        return features;
    }

    //Whole-number gains at this class level (D1). Class level 0 (no levels yet) has no bonus at all
    static int BabGain(ClassDefinition classDef, int classLevel)
    {
        return classDef.GetBAB(classLevel) - (classLevel > 1 ? classDef.GetBAB(classLevel - 1) : 0);
    }

    static int SaveGain(ClassDefinition classDef, ClassDefinition.SaveProgression progression, int classLevel)
    {
        return classDef.GetSaveBonus(progression, classLevel) -
               (classLevel > 1 ? classDef.GetSaveBonus(progression, classLevel - 1) : 0);
    }

    static string Signed(int value) => value >= 0 ? $"+{value}" : value.ToString();

    static string BabText(ClassDefinition.BABProgression progression)
    {
        switch (progression)
        {
            case ClassDefinition.BABProgression.Full: return "full (+1 per level)";
            case ClassDefinition.BABProgression.ThreeQuarters: return "three-quarters";
            default: return "half";
        }
    }

    static string SkillName(SkillType skill) =>
        SkillDatabase.Definitions.TryGetValue(skill.ToString(), out var def) ? def.displayName : skill.ToString();
}