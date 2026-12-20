using UnityEngine;
using System.Collections.Generic;
using TMPro;

//M30 level-up Class choices screen: every pending class choice (paths, mutation upgrades, Skill Mastery, Trigger
//Power), including choices carried from earlier levels. Each choice is a header row followed by its options; an option
//row has one button: Choose / Remove. Options that can't be picked are greyed out with the reason (already taken, a
//prerequisite option, a requirement, another path taken). A choice with no selectable option carries to a later level
//and doesn't hold the player (LevelUpDraft.CountResolvableChoices). Rows reuse FeatRow (name button, pick button)
public class ClassChoicesScreen : LevelUpScreen
{
    [SerializeField] private TMP_Text countersText;
    [SerializeField] private Transform rowContainer; //the scroll view's content
    [SerializeField] private FeatRow rowTemplate;    //inactive template row

    private readonly List<FeatRow> spawnedRows = new List<FeatRow>();

    public override LevelUpUIController.Screen ScreenId => LevelUpUIController.Screen.ClassChoices;

    public override void Show(LevelUpUIController session)
    {
        foreach (var row in spawnedRows)
            Destroy(row.gameObject);
        spawnedRows.Clear();

        var preview = session.Preview;
        var leveled = session.LeveledBase;

        if (countersText != null)
            countersText.text = $"Class choices left: {LevelUpDraft.CountResolvableChoices(preview)}";

        //One block per pending choice, in the order they were gained; a choice with several picks appears once
        var nodeIds = new List<string>();
        foreach (var id in leveled.pendingChoiceNodeIds)
            if (!nodeIds.Contains(id)) nodeIds.Add(id);

        foreach (var nodeId in nodeIds)
        {
            var node = ChoiceNodeDatabase.Get(nodeId);
            if (node == null) continue;

            int picks = CountEntries(leveled.pendingChoiceNodeIds, nodeId);
            int left = CountEntries(preview.pendingChoiceNodeIds, nodeId);
            var available = node.GetAvailableOptions(preview.takenChoiceOptionIds, preview);
            int carried = left - Mathf.Min(left, available.Count);

            AddHeaderRow(session, node, picks, left, carried);

            foreach (var option in node.options)
                AddOptionRow(session, node, option, left, available);
        }
    }

    public override bool CanContinue(LevelUpUIController session, out string reason)
    {
        int left = LevelUpDraft.CountResolvableChoices(session.Preview);

        if (left > 0)
        {
            reason = $"Make your class choices first ({left} left).";
            return false;
        }

        reason = null;
        return true;
    }

    void AddHeaderRow(LevelUpUIController session, ChoiceNodeDefinition node, int picks, int left, int carried)
    {
        var row = SpawnRow();

        string text = $"<b>{node.displayName}</b>: {picks - left} of {picks} chosen" +
                      (carried > 0 ? $"   ({carried} with no option available yet: carried to a later level)" : "");

        if (row.nameLabel != null)
            row.nameLabel.text = text;

        row.pickButton.gameObject.SetActive(false);

        string description = $"{picks} pick(s). " + (node.nodeType == ChoiceNodeDefinition.NodeType.TreeBranch
            ? "A path: once an option is taken, only the options that continue it are available."
            : "Choose any option whose requirements you meet.");

        row.nameButton.onClick.RemoveAllListeners();
        row.nameButton.onClick.AddListener(() => session.ShowDescription(node.displayName, description));
    }

    void AddOptionRow(LevelUpUIController session, ChoiceNodeDefinition node, ChoiceNodeDefinition.ChoiceOption option,
                      int left, List<ChoiceNodeDefinition.ChoiceOption> available)
    {
        bool picked = session.Draft.choiceOptionIds.Contains(option.optionId);
        bool takenBefore = session.LeveledBase.takenChoiceOptionIds.Contains(option.optionId);
        bool isAvailible = available.Exists(o => o.optionId == option.optionId);
        bool canPick = !picked && left > 0 && isAvailible;

        string status;
        if (picked) status = "chosen";
        else if (takenBefore) status = "already taken";
        else if (!isAvailible) status = GetUnavailableReason(node, option, session.Preview);
        else if (left == 0) status = "no picks left";
        else status = "";

        var row = SpawnRow();

        string text = $"    {option.displayName}" + (status.Length > 0 ? $"    ({status})" : "");
        if (row.nameLabel != null)
            row.nameLabel.text = picked || canPick ? text : $"<color=#808080>{text}</color>";

        string optionId = option.optionId;

        row.pickButton.gameObject.SetActive(!takenBefore);
        row.pickButton.interactable = picked || canPick;
        if (row.pickLabel != null)
            row.pickLabel.text = picked ? "Remove" : "Choose";

        row.pickButton.onClick.RemoveAllListeners();
        if (picked)
            row.pickButton.onClick.AddListener(() => RemovePick(session, optionId));
        else
            row.pickButton.onClick.AddListener(() => AddPick(session, optionId));

        string prereqName = GetOptionName(node, option.prerequisiteOptionId);
        string description = option.rulesText + (prereqName != null ? $"\n\nRequires: {prereqName}" : "") + ApotheosisLine(optionId);

        row.nameButton.onClick.RemoveAllListeners();
        row.nameButton.onClick.AddListener(() => session.ShowDescription(option.displayName, description));
        TooltipTrigger.Attach(row.nameButton, "def:" + optionId, session.PreviewUnit); //M33
    }

    FeatRow SpawnRow()
    {
        var row = Instantiate(rowTemplate, rowContainer);
        row.gameObject.SetActive(true);
        spawnedRows.Add(row);
        return row;
    }

    //M33: a level-10 path option names its Apotheosis, linked to its description ([[id]]; the pane fills the link)
    static string ApotheosisLine(string optionId)
    {
        foreach (var classDef in ClassDatabase.Definitions.Values)
            if (classDef.apotheosisIds.TryGetValue(optionId, out string apotheosisId))
                return apotheosisId != null ? $"\n\nApotheosis: [[{apotheosisId}]]" : "\n\nApotheosis: pending";
        return "";
    }

    void AddPick(LevelUpUIController session, string optionId)
    {
        session.Draft.choiceOptionIds.Add(optionId);
        session.RefreshPreview();
        Show(session);
    }

    void RemovePick(LevelUpUIController session, string optionId)
    {
        session.Draft.choiceOptionIds.Remove(optionId);
        session.RefreshPreview();
        Show(session);
    }

    //Mirrors ChoiceNodeDefinition.GetAvailableOptions, in its order
    static string GetUnavailableReason(ChoiceNodeDefinition node, ChoiceNodeDefinition.ChoiceOption option, CharacterData data)
    {
        if (option.prerequisiteOptionId != null && !data.takenChoiceOptionIds.Contains(option.prerequisiteOptionId))
            return "requires " + GetOptionName(node, option.prerequisiteOptionId);

        if (option.requirement != null && !option.requirement(data))
            return "requirement is not met";

        return "another path is taken";
    }

    static string GetOptionName(ChoiceNodeDefinition node, string optionId)
    {
        if (optionId == null) return null;
        return node.options.Find(o => o.optionId == optionId)?.displayName ?? optionId;
    }

    static int CountEntries(List<string> list, string id)
    {
        int count = 0;
        foreach (var entry in list)
            if (entry == id) count++;
        return count;
    }
}
