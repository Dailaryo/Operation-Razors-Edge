using System.Collections.Generic;
using TMPro;
using UnityEngine;

//M30 level-up Class features screen: class features bought with a class resource. TEMP (sourcebook class passes):
//Helix Warrior mutations only, bought with Mutation Points (pool = class resource maximum at this level). Each row
//has one button: Buy / Remove. Owned mutations (including ones replaced by an upgrade tier) and unaffordable ones
//are greyed out. Unspent points carry to later levels, so the screen never holds the player.
//Removing a purchase drops any class choice that needed it (ClassChoicesScreen prunes unapplied picks)
public class ClassFeaturesScreen : LevelUpScreen
{
    [SerializeField] private TMP_Text countersText;
    [SerializeField] private Transform rowContainer; //the scroll view's content
    [SerializeField] private FeatRow rowTemplate;    //inactive template row

    private readonly List<FeatRow> spawnedRows = new List<FeatRow>();

    public override LevelUpUIController.Screen ScreenId => LevelUpUIController.Screen.ClassFeatures;

    public override void Show(LevelUpUIController session)
    {
        foreach (var row in spawnedRows)
            Destroy(row.gameObject);
        spawnedRows.Clear();

        var preview = session.Preview;
        //TEMP (sourcebook class passes): the purchase pool's name, from the class with a Permanent resource (Helix)
        ClassDefinition.ResourceDefinition resource = null;
        foreach (var classId in preview.GetClassesInOrder())
        {
            var candidate = ClassDatabase.Get(classId)?.resource;
            if (candidate != null && candidate.regenMode == ClassDefinition.ResourceDefinition.RegenMode.Permanent)
            {
                resource = candidate;
                break;
            }
        }
        string pointsName = resource != null ? resource.displayName : "Points";

        int pool = LevelUpDraft.GetClassFeaturePool(preview);
        int left = pool - preview.mutationPointsSpent; //TEMP: Needs generalization during sourcebook class passes

        if (countersText != null)
            countersText.text = $"{pointsName}: {left} of {pool} left    (unspent points carry to later levels)";

        var features = new List<PassiveDefinition>();
        foreach (var passive in PassiveDatabase.Definitions.Values)
            if (passive.mutationCost > 0) features.Add(passive); //TEMP: Needs generalization during sourcebook class passes

        //TEMP: Needs generalization during sourcebook class passes
        features.Sort((a, b) => a.mutationCost != b.mutationCost
            ? a.mutationCost.CompareTo(b.mutationCost)
            : string.Compare(a.displayName, b.displayName, System.StringComparison.Ordinal));

        foreach (var feature in features)
        {
            bool picked = session.Draft.classFeatureIds.Contains(feature.passiveId);
            bool owned = LevelUpDraft.IsClassFeatureOwned(session.LeveledBase, feature.passiveId);
            bool canPick = !picked && !owned && feature.mutationCost <= left; //TEMP: Needs generalization during sourcebook class passes

            string status;
            if (picked) status = "bought";
            else if (owned) status = session.LeveledBase.unlockedPassiveIds.Contains(feature.passiveId) ? "owned" : "owned, upgraded";
            else if (feature.mutationCost > left) status = $"needs {feature.mutationCost}, {left} left"; //TEMP: Needs generalization during sourcebook class passes
            else status = "";

            var row = Instantiate(rowTemplate, rowContainer);
            row.gameObject.SetActive(true);
            spawnedRows.Add(row);

            string text = $"{feature.displayName} ({feature.mutationCost} MP)" + (status.Length > 0 ? $"   ({status})" : "");
            if (row.nameLabel != null)
                row.nameLabel.text = picked || canPick ? text : $"<color=#808080>{text}</color>";

            string passiveId = feature.passiveId;

            row.pickButton.gameObject.SetActive(!owned);
            row.pickButton.interactable = picked || canPick;
            if (row.pickLabel != null)
                row.pickLabel.text = picked ? "Remove" : "Buy";

            row.pickButton.onClick.RemoveAllListeners();
            if (picked)
                row.pickButton.onClick.AddListener(() => RemovePick(session, passiveId));
            else
                row.pickButton.onClick.AddListener(() => AddPick(session, passiveId));

            string description = feature.rulesText + $"\n\nCost: {feature.mutationCost} {pointsName}"; //TEMP: Needs generalization during sourcebook class passes
            row.nameButton.onClick.RemoveAllListeners();
            row.nameButton.onClick.AddListener(() => session.ShowDescription(feature.displayName, description, passiveId));
            TooltipTrigger.Attach(row.nameButton, "def:" + passiveId, session.PreviewUnit); //M33
        }
    }

    void AddPick(LevelUpUIController session, string passiveId)
    {
        session.Draft.classFeatureIds.Add(passiveId);
        session.RefreshPreview();
        Show(session);
    }

    void RemovePick(LevelUpUIController session, string passiveId)
    {
        session.Draft.classFeatureIds.Remove(passiveId);
        session.RefreshPreview();
        Show(session);
    }
}
