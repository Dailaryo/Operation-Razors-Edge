using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

//M31 creation Background screen: the backgrounds, then the selected background's skill picks (its pick count from its
//list) and feat pick (one of its defined feats). Rules live on CharacterCreationDraft (SetBackground, IsBackgroundValid).
//Skills chosen here become class skills; one the class already has becomes +1 competence instead, which the
//Summary shows once the class is chosen (D2)
public class BackgroundScreen : CreationScreen
{
    [SerializeField] private Transform backgroundListContainer;
    [SerializeField] private Transform skillListContainer;
    [SerializeField] private Transform featListContainer;
    [SerializeField] private Button buttonTemplate; //inactive template, cloned for every list
    [SerializeField] private TMP_Text picksText; //pick counts and the competence rule

    private readonly List<Button> spawnedButtons = new List<Button>();
    private CharacterCreationUIController session;

    public override CharacterCreationUIController.Screen ScreenId => CharacterCreationUIController.Screen.Background;

    public override void Show(CharacterCreationUIController session)
    {
        this.session = session;
        Rebuild();
        DescribeBackground();
    }

    public override bool CanContinue(CharacterCreationUIController session, out string reason)
    {
        return session.Draft.IsBackgroundValid(out reason);
    }

    void Rebuild()
    {
        foreach (var button in spawnedButtons)
            Destroy(button.gameObject);
        spawnedButtons.Clear();

        var draft = session.Draft;

        foreach (var bg in BackgroundDatabase.Definitions.Values)
        {
            var captured = bg;
            bool selected = bg.backgroundId == draft.backgroundId;
            AddButton(backgroundListContainer, selected ? $"<b>{bg.displayName}</b>    (selected)" : bg.displayName,
                () => SelectBackground(captured), "def:" + captured.backgroundId);
        }

        var current = BackgroundDatabase.Get(draft.backgroundId);
        if (current == null)
        {
            if (picksText != null) picksText.text = "";
            return;
        }

        int required = Mathf.Min(current.bonusSkillChoices, current.bonusClassSkills.Count);
        foreach (var skill in current.bonusClassSkills)
        {
            var captured = skill;
            bool chosen = draft.backgroundSkillChoices.Contains(skill);
            string name = SkillName(skill);
            AddButton(skillListContainer, chosen ? $"<b>{name}</b>    (chosen)" : name, () => ToggleSkill(captured, required),
                "def:skill:" + captured);
        }

        var feats = CharacterCreationDraft.GetBackgroundFeatOptions(current);
        foreach (var featId in feats)
        {
            var captured = featId;
            bool chosen = draft.backgroundFeatChoice == featId;
            string name = FeatDatabase.Get(featId).displayName;
            AddButton(featListContainer, chosen ? $"<b>{name}</b>    (chosen)" : name, () => SelectFeat(captured), "def:" + captured);
        }

        if (picksText != null)
        {
            int chosenCount = draft.backgroundSkillChoices.Count;
            string skills = required >= current.bonusClassSkills.Count
                ? $"Skills: all {required} granted."
                : $"Skills: choose {required} ({chosenCount} chosen).";

            picksText.text = skills + " Each becomes a class skill; if your class already has it, it becomes a +1 " +
                             "competence bonus instead (shown on the Summary Page).\n" +
                             (feats.Count > 0 ? "Feat: choose one." : "Feat: none for this background.");
        }
    }

    void AddButton(Transform container, string text, UnityEngine.Events.UnityAction onClick, string tooltipId = null)
    {
        var button = Instantiate(buttonTemplate, container);
        button.gameObject.SetActive(true);
        spawnedButtons.Add(button);

        var label = button.GetComponentInChildren<TMP_Text>();
        if (label != null) label.text = text;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(onClick);

        if (tooltipId != null) TooltipTrigger.Attach(button, tooltipId); //M33: hover shows the option's description
    }

    void SelectBackground(BackgroundDefinition bg)
    {
        if (bg.backgroundId != session.Draft.backgroundId)
            session.Draft.SetBackground(bg.backgroundId);

        Rebuild();
        DescribeBackground();
        session.Refresh();
    }

    //Toggles a pick. Nothing is added once the pick count is reached, and a fully granted list (Academic) can't be changed;
    //either way the skill's description is shown
    void ToggleSkill(SkillType skill, int required)
    {
        var draft = session.Draft;
        var background = BackgroundDatabase.Get(draft.backgroundId);
        bool allGranted = background != null && required >= background.bonusClassSkills.Count;

        if (!allGranted)
        {
            if (draft.backgroundSkillChoices.Contains(skill))
                draft.backgroundSkillChoices.Remove(skill);
            else if (draft.backgroundSkillChoices.Count < required)
                draft.backgroundSkillChoices.Add(skill);
        }

        Rebuild();
        session.ShowDescription(SkillName(skill), SkillDescription(skill));
        session.Refresh();
    }

    void SelectFeat(string featId)
    {
        session.Draft.backgroundFeatChoice = featId;

        Rebuild();
        var feat = FeatDatabase.Get(featId);
        session.ShowDescription(feat.displayName, feat.rulesText, featId);
        session.Refresh();
    }

    void DescribeBackground()
    {
        var bg = BackgroundDatabase.Get(session.Draft.backgroundId);
        if (bg != null)
            session.ShowDescription(bg.displayName, bg.rulesText, bg.backgroundId); //M33: ID so the pane shows its flavor
    }

    static string SkillName(SkillType skill) =>
        SkillDatabase.Definitions.TryGetValue(skill.ToString(), out var def) ? def.displayName : skill.ToString();

    static string SkillDescription(SkillType skill) =>
        SkillDatabase.Definitions.TryGetValue(skill.ToString(), out var def) ? def.rulesText : null;
}
