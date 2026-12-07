using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Text;
using TMPro;

//Level-up Class screen. A new character or a respec (session.CanChangeClass) picks freely from every class, starting
//from the new-character default; a pick sets the creation draft's class and rebuilds the character
//(LevelUpUIController.RebuildFromCreation). A standard level-up keeps the current class until the Multiclassing
//milestone (M32), when every class becomes selectable there too, defaulting to the highest-level class.
//Descriptions show the class's progression and level-1 features
public class ClassScreen : LevelUpScreen
{
    [SerializeField] private Transform classListContainer;
    [SerializeField] private Button classButtonTemplate; //inactive template, cloned once per class

    private readonly List<Button> spawnedButtons = new List<Button>();

    public override LevelUpUIController.Screen ScreenId => LevelUpUIController.Screen.Class;

    public override void Show(LevelUpUIController session)
    {
        foreach (var button in spawnedButtons)
            Destroy(button.gameObject);
        spawnedButtons.Clear();

        string currentClassId = session.Character.classId;
        bool canChange = session.CanChangeClass;

        foreach (var classDef in ClassDatabase.Definitions.Values)
        {
            bool isCurrent = classDef.classId == currentClassId;

            var button = Instantiate(classButtonTemplate, classListContainer);
            button.gameObject.SetActive(true);
            spawnedButtons.Add(button);

            var label = button.GetComponentInChildren<TMP_Text>();
            if (label != null)
            {
                if (canChange)
                    label.text = isCurrent ? $"<b>{classDef.displayName}</b>    (selected)" : classDef.displayName;
                else
                    label.text = isCurrent
                        ? $"{classDef.displayName} (current class)"
                        : $"{classDef.displayName} (Multiclassing coming)";
            }

            //DEFERRED (M32 Multiclassing): standard level-ups make every class selectable, defaulting to the highest-level class
            button.interactable = canChange || isCurrent;

            var captured = classDef;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => OnClassClicked(session, captured));
        }

        var current = ClassDatabase.Get(currentClassId);
        if (current != null)
            session.ShowDescription(current.displayName, Describe(current));
    }

    void OnClassClicked(LevelUpUIController session, ClassDefinition classDef)
    {
        if (session.CanChangeClass && classDef.classId != session.Character.classId)
        {
            session.CreationDraft.classId = classDef.classId;
            session.RebuildFromCreation(); //redraws this screen, which describes the new class
            return;
        }

        session.ShowDescription(classDef.displayName, Describe(classDef));
    }

    //Description, then the progression a player picks a class by: hit die, base attack and saves, skill ranks, class
    //skills, resource and the level-1 features (path-gated entries excluded)
    public static string Describe(ClassDefinition classDef)
    {
        var sb = new StringBuilder();
        sb.AppendLine(string.IsNullOrWhiteSpace(classDef.description) ? "Description pending" : classDef.description);
        sb.AppendLine();

        sb.AppendLine($"Hit die: d{classDef.hitDie}");
        sb.AppendLine($"Base attack: {BabText(classDef.babProgression)}");
        sb.AppendLine($"Saves: Resolve {classDef.resolveSave}, Response {classDef.responseSave}, Focus {classDef.focusSave}");
        sb.AppendLine($"Skill ranks per level: {classDef.skillRanksPerLevel} + Cognition modifier (minimum 1)");

        var skills = new List<string>();
        foreach (var skill in classDef.classSkills)
            skills.Add(SkillName(skill));
        if (classDef.isPsionicClass)
        {
            skills.Add(SkillName(SkillType.Autohypnosis));
            skills.Add(SkillName(SkillType.Psicraft));
        }
        sb.AppendLine("Class skills: " + (skills.Count > 0 ? string.Join(", ", skills) : "none"));

        if (classDef.resource != null)
            sb.AppendLine($"{classDef.resource.displayName}: {classDef.resource.GetMaxAtLevel(1)} at level 1");

        if (classDef.isPsionicClass)
            sb.AppendLine($"Psionic class (key ability: {classDef.psionicKeyAbility})");

        var features = new List<string>();
        if (classDef.levelTable != null && classDef.levelTable.TryGetValue(1, out var entries))
        {
            foreach (var entry in entries)
            {
                if (entry.prerequisiteOptionId != null) continue;

                if (entry.actionUnlockIds != null)
                    foreach (var id in entry.actionUnlockIds)
                        features.Add(ActionDatabase.Get(id)?.DisplayName ?? id);

                if (entry.passiveIds != null)
                    foreach (var id in entry.passiveIds)
                        features.Add(PassiveDatabase.Get(id)?.displayName ?? id);
            }
        }
        sb.AppendLine("Level 1 features: " + (features.Count > 0 ? string.Join(", ", features) : "none"));

        return sb.ToString();
    }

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