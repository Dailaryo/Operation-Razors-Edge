using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

//M30: shared by the two level-up feat screens. General feats lists every feat and spends general (character-level)
//picks; granted feats (background, species) are taken automatically and shown locked. Class bonus feats lists only the
//class bonus list for the character's path and spends class bonus picks. Each row has one button: Take / Remove. Ineligible
//feats are greyed out with the reason from CanTake (already taken, or the missing prerequisites). A feat picked on
//the other screen is shown as such and can't be picked again. Eligibility reads the preview, so a pick on either
//screen unlocks the feats that require it. A class bonus pick with no eligible feat is lost (LevelUpDraft), and
//the Class bonus feats screen says so instead of blocking.
//DEFERRED: a feat with maxTakes above 1 can be picked once per level here
public abstract class FeatListScreen : LevelUpScreen
{
    [SerializeField] private TMP_Text countersText;
    [SerializeField] private Button filterButton;    //cycles the filter
    [SerializeField] private TMP_Text filterLabel;
    [SerializeField] private Transform rowContainer; //the scroll view's content
    [SerializeField] private FeatRow rowTemplate;    //inactive template row

    private enum Filter { All, Available, Combat, Tactical, Passive, Utility, Psionic }

    private Filter filter = Filter.All;
    private readonly List<FeatRow> spawnedRows = new List<FeatRow>();

    //True: class bonus picks, class bonus list only. False: general picks, every feat, granted feats free
    protected abstract bool UsesBonusPicks { get; }

    List<string> GetPicks(LevelUpDraft draft) => UsesBonusPicks ? draft.bonusFeatIds : draft.generalFeatIds;
    List<string> GetOtherPicks(LevelUpDraft draft) => UsesBonusPicks ? draft.generalFeatIds : draft.bonusFeatIds;
    int GetPicksLeft(CharacterData preview) => UsesBonusPicks ? preview.bonusFeatPointsAvailable : preview.featPointsAvailable;

    public override void Show(LevelUpUIController session)
    {
        foreach (var row in spawnedRows)
            Destroy(row.gameObject);
        spawnedRows.Clear();

        var preview = session.Preview;
        var classDef = LevelUpDraft.GetLevelClass(preview); //M32: class bonus picks use the bonus list of the class taken this level
        int picksLeft = GetPicksLeft(preview);

        if (countersText != null)
        {
            if (UsesBonusPicks && session.Draft.ForfeitedBonusPicks > 0)
                countersText.text = $"No class bonus feat can be taken: {session.Draft.ForfeitedBonusPicks} " +
                                    "class bonus pick(s) will be lost.";
            else
                countersText.text = UsesBonusPicks
                    ? $"Class bonus feat picks left: {picksLeft}   (class bonus list only)"
                    : $"General feat picks left: {picksLeft}";
        }

        if (filterLabel != null)
            filterLabel.text = $"Filter: {filter}";

        if (filterButton != null)
        {
            filterButton.onClick.RemoveAllListeners();
            filterButton.onClick.AddListener(() => CycleFilter(session));
        }

        var feats = new List<FeatDefinition>(FeatDatabase.Definitions.Values);
        feats.Sort((a, b) => string.Compare(a.displayName, b.displayName, System.StringComparison.Ordinal));

        foreach (var feat in feats)
        {
            bool onBonusList = classDef != null && classDef.IsBonusFeatAllowed(preview, feat.featId);
            if (UsesBonusPicks && !onBonusList) continue;

            bool pickedHere = GetPicks(session.Draft).Contains(feat.featId);
            bool pickedOther = GetOtherPicks(session.Draft).Contains(feat.featId);

            //Granted feats (background, species) are taken automatically and locked: no button. Status from before
            //any pick, since taking a granted feat removes it from unlockedFeatIds
            bool granted = !UsesBonusPicks && session.LeveledBase.unlockedFeatIds.Contains(feat.featId);
            bool autoTaken = granted && preview.equippedFeatIds.Contains(feat.featId) &&
                             !session.LeveledBase.equippedFeatIds.Contains(feat.featId);

            bool canTake = feat.CanTake(preview, out string reason);
            bool canPick = !granted && !pickedHere && !pickedOther && canTake && picksLeft > 0;

            if (!PassesFilter(feat, pickedHere || canPick || autoTaken)) continue;

            var row = Instantiate(rowTemplate, rowContainer);
            row.gameObject.SetActive(true);
            spawnedRows.Add(row);

            string status;
            if (granted) status = autoTaken ? "granted, taken automatically" : (reason ?? "granted");
            else if (pickedHere) status = "picked";
            else if (pickedOther) status = UsesBonusPicks ? "picked as a general feat" : "picked as a class bonus feat";
            else if (!canTake) status = reason;
            else if (picksLeft == 0) status = "no picks left";
            else status = "";

            string marker = !UsesBonusPicks && onBonusList ? " [bonus list]" : "";
            string text = $"{feat.displayName} [{feat.category}]{marker}" + (status.Length > 0 ? $"   ({status})" : "");

            if (row.nameLabel != null)
                row.nameLabel.text = pickedHere || canPick || autoTaken ? text : $"<color=#808080>{text}</color>";

            var captured = feat;

            row.pickButton.gameObject.SetActive(!pickedOther && !granted);
            row.pickButton.interactable = pickedHere || canPick;
            if (row.pickLabel != null)
                row.pickLabel.text = pickedHere ? "Remove" : "Take";

            row.pickButton.onClick.RemoveAllListeners();
            if (pickedHere)
                row.pickButton.onClick.AddListener(() => RemovePick(session, captured.featId));
            else
                row.pickButton.onClick.AddListener(() => AddPick(session, captured.featId));

            row.nameButton.onClick.RemoveAllListeners();
            row.nameButton.onClick.AddListener(() => ShowFeatDescription(session, captured, onBonusList));
            TooltipTrigger.Attach(row.nameButton, "def:" + captured.featId, session.PreviewUnit); //M33
        }
    }

    public override bool CanContinue(LevelUpUIController session, out string reason)
    {
        int picksLeft = GetPicksLeft(session.Preview);

        if (picksLeft > 0)
        {
            reason = $"Choose your {(UsesBonusPicks ? "class bonus" : "general")} feat(s) first ({picksLeft} left).";
            return false;
        }

        reason = null;
        return true;
    }

    void AddPick(LevelUpUIController session, string featId)
    {
        GetPicks(session.Draft).Add(featId);
        session.RefreshPreview();
        Show(session);
    }

    void RemovePick(LevelUpUIController session, string featId)
    {
        GetPicks(session.Draft).Remove(featId);
        session.RefreshPreview();
        Show(session);
    }

    void CycleFilter(LevelUpUIController session)
    {
        int count = System.Enum.GetValues(typeof(Filter)).Length;
        filter = (Filter)(((int)filter + 1) % count);
        Show(session);
    }

    bool PassesFilter(FeatDefinition feat, bool pickedOrAvailable)
    {
        switch (filter)
        {
            case Filter.All: return true;
            case Filter.Available: return pickedOrAvailable;
            default: return feat.category.ToString() == filter.ToString(); //category filters share FeatCategory names
        }
    }

    void ShowFeatDescription(LevelUpUIController session, FeatDefinition feat, bool onBonusList)
    {
        var prereqs = feat.GetPrerequisites(session.Preview, missingOnly: false);
        string text = feat.rulesText +
                      $"\n\nPrerequisites: {(prereqs.Count > 0 ? string.Join(", ", prereqs) : "none")}" +
                      (onBonusList ? "\nOn your class bonus feat list." : "") +
                      (feat.maxTakes > 1 ? $"\nCan be taken {feat.maxTakes} times." : "");

        session.ShowDescription(feat.displayName, text, feat.featId);
    }
}