using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

//M30 level-up Powers screen (psionic classes): the class power list grouped by power level, only levels with slots.
//Each level is a header row (open slots, slots lost) followed by its powers; a power row has one button: Learn / Remove.
//Known powers (or ones granted by a known higher tier) and powers with no open slot are greyed out. A higher tier of a
//known power replaces it and frees its slot (PowerProgression.TryLearn). An open slot with nothing left to learn at its
//level is lost (LevelUpDraft.ForfeitUnlearnablePowerSlots), and the screen says so instead of blocking.
//Rows reuse FeatRow (name button, pick button).
//The description pane shows the power's authored description (or "Description pending") followed by its stats
//A power level filter row (All, 0-9) narrows the list; levels with nothing to pick this level are greyed out
public class PowersScreen : LevelUpScreen
{
    [SerializeField] private TMP_Text countersText;
    [SerializeField] private Transform rowContainer; //the scroll view's container
    [SerializeField] private FeatRow rowTemplate;    //inactive template row

    [Header("Power Level Filter")]
    [SerializeField] private Transform levelFilterRow;          //row between the counter and the list
    [SerializeField] private Button levelFilterButtonTemplate;  //inactive template button (label set to All / 0-9)
    [SerializeField] private Color selectedFilterColor = new Color(0.35f, 0.55f, 0.85f, 1f);   //same as the combat tabs
    [SerializeField] private Color unselectedFilterColor = new Color(0.2f, 0.2f, 0.2f, 1f);

    private readonly List<FeatRow> spawnedRows = new List<FeatRow>();
    private readonly List<Button> spawnedFilterButtons = new List<Button>();
    private int levelFilter = -1;           //power level shown; -1 = All
    private CharacterData filterCharacter;  //the session the filter belongs to (reset to All for a new one)
    private int filterNewLevel;

    public override LevelUpUIController.Screen ScreenId => LevelUpUIController.Screen.Powers;

    public override void Show(LevelUpUIController session)
    {
        foreach (var row in spawnedRows)
            Destroy(row.gameObject);
        spawnedRows.Clear();

        var preview = session.Preview;
        var psionicClasses = preview.GetPsionicClasses(); //M32: powers from every psionic class the character has
        if (psionicClasses.Count == 0) return;

        var allowance = PowerProgression.GetAllowance(preview);
        var known = PowerProgression.GetKnownCounts(preview);
        var lost = CountNewForfeits(session.LeveledBase, preview);

        int openTotal = 0;
        for (int i = 0; i < PowerProgression.PowerLevelCount; i++)
            openTotal += Mathf.Max(0, allowance[i] - known[i]);

        if (countersText != null)
        {
            int lostTotal = session.Draft.ForfeitedPowerSlots;
            countersText.text = $"Open power slots: {openTotal}   (Manifester level {preview.manifesterLevel})" +
                                (lostTotal > 0 ? $"   {lostTotal} slot(s) will be lost: no power left to learn" : "");
        }

        BuildLevelFilters(session, allowance, known, lost);

        //Class list powers by level, then name
        var byLevel = new List<PsionicPowerDefinition>[PowerProgression.PowerLevelCount];
        for (int i = 0; i < byLevel.Length; i++)
            byLevel[i] = new List<PsionicPowerDefinition>();

        //M32: every psionic class's list; a power on two lists is listed once
        var listed = new HashSet<string>();
        foreach (var classDef in psionicClasses)
        {
            foreach (var powerId in classDef.powerListIds)
            {
                if (!listed.Add(powerId)) continue;

                var power = PowerDatabase.Get(powerId);
                if (power != null && power.powerLevel >= 0 && power.powerLevel < PowerProgression.PowerLevelCount)
                    byLevel[power.powerLevel].Add(power);
            }
        }

        for (int level = 0; level < PowerProgression.PowerLevelCount; level++)
        {
            if (allowance[level] == 0 && lost[level] == 0) continue; //no slots at this level yet
            if (levelFilter >= 0 && level != levelFilter) continue; //power level filter

            byLevel[level].Sort((a, b) => string.Compare(a.DisplayName, b.DisplayName, System.StringComparison.Ordinal));

            int open = Mathf.Max(0, allowance[level] - known[level]);
            AddHeaderRow(session, level, allowance[level], open, lost[level]);

            foreach (var power in byLevel[level])
                AddPowerRow(session, power);
        }
    }

    public override bool CanContinue(LevelUpUIController session, out string reason)
    {
        //Slots with nothing left to learn are already lost, so every open slot here can be filled
        if (PowerProgression.HasPendingPicks(session.Preview))
        {
            reason = "Learn powers for your open slots first";
            return false;
        }

        reason = null;
        return true;
    }

    //Power level filter (like the combat Powers tab): All, then one button per power level with slots. A level that
    //gives nothing to pick this level is greyed out: no slot opened, no slot freed by a tier upgrade, no pick made and
    //no slot lost there. A new session starts on All, and a filter on a level that greys out drops back to All
    void BuildLevelFilters(LevelUpUIController session, int[] allowance, int[] known, int[] lost)
    {
        if (session.Character != filterCharacter || session.NewLevel != filterNewLevel)
        {
            levelFilter = -1;
            filterCharacter = session.Character;
            filterNewLevel = session.NewLevel;
        }

        foreach (var button in spawnedFilterButtons)
            Destroy(button.gameObject);
        spawnedFilterButtons.Clear();

        if (levelFilterRow == null || levelFilterButtonTemplate == null) return;

        //Slots this level opened (before any pick), and the levels with a pick in the draft
        var leveledAllowance = PowerProgression.GetAllowance(session.LeveledBase);
        var leveledKnown = PowerProgression.GetKnownCounts(session.LeveledBase);

        var pickedLevels = new HashSet<int>();
        foreach (var powerId in session.Draft.powerIds)
        {
            var power = PowerDatabase.Get(powerId);
            if (power != null) pickedLevels.Add(power.powerLevel);
        }

        var levels = new List<(int level, bool available)>();
        for (int level = 0; level < PowerProgression.PowerLevelCount; level++)
        {
            if (allowance[level] == 0 && lost[level] == 0) continue; //no slots at this level yet

            bool available = leveledAllowance[level] > leveledKnown[level] || allowance[level] > known[level] ||
                             pickedLevels.Contains(level) || lost[level] > 0;

            if (!available && levelFilter == level) levelFilter = -1;
            levels.Add((level, available));
        }

        AddFilterButton(session, "All", -1, true);
        foreach (var (level, available) in levels)
            AddFilterButton(session, level.ToString(), level, available);
    }

    void AddFilterButton(LevelUpUIController session, string text, int level, bool available)
    {
        var button = Instantiate(levelFilterButtonTemplate, levelFilterRow);
        button.gameObject.SetActive(true);
        spawnedFilterButtons.Add(button);

        var label = button.GetComponentInChildren<TMP_Text>();
        if (label != null) label.text = text;

        if (button.targetGraphic != null)
            button.targetGraphic.color = levelFilter == level ? selectedFilterColor : unselectedFilterColor;

        button.interactable = available; //greyed by the Button's Disabled Color

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() =>
        {
            levelFilter = level;
            Show(session);
        });
    }

    void AddHeaderRow(LevelUpUIController session, int level, int slots, int open, int lost)
    {
        var row = SpawnRow();

        string levelName = level == 0 ? "0-level" : $"Level {level}";
        if (row.nameLabel != null)
            row.nameLabel.text = $"<b>{levelName} powers</b>: {open} of {slots} slot(s) open" +
                                 (lost > 0 ? $", {lost} lost: no power left to learn" : "");

        row.pickButton.gameObject.SetActive(false);

        string description = $"{slots} {levelName} power(s) known at this level. Learning a higher tier of a known " +
                             "power replaces the lower tier and frees its slot. A slot with no power left to learn " +
                             "at its level is lost.";
        row.nameButton.onClick.RemoveAllListeners();
        row.nameButton.onClick.AddListener(() => session.ShowDescription($"{levelName} powers", description));
    }

    void AddPowerRow(LevelUpUIController session, PsionicPowerDefinition power)
    {
        var preview = session.Preview;
        var leveled = session.LeveledBase;

        bool picked = session.Draft.powerIds.Contains(power.actionID);
        bool knownBefore = leveled.knownPowerIds.Contains(power.actionID);
        var grantedBy = FindKnownHigherTier(leveled, power);
        bool canLearn = PowerProgression.CanLearn(preview, power.actionID, out string reason);
        bool canPick = !picked && canLearn;

        string status;
        if (picked) status = "learned";
        else if (knownBefore) status = "known";
        else if (grantedBy != null) status = $"granted by {grantedBy.DisplayName}";
        else if (!canLearn) status = reason;
        else
        {
            var replaced = FindKnownLowerTier(preview, power);
            status = replaced != null ? $"replaces {replaced.DisplayName}, free a {LevelName(replaced.powerLevel)} slot" : "";
        }

        var row = SpawnRow();

        string text = $"    {power.DisplayName} [{power.discipline}] ({power.basePowerPointCost} PP)" +
                      (status.Length > 0 ? $"   ({status})" : "");
        if (row.nameLabel != null)
            row.nameLabel.text = picked || canPick ? text : $"<color=#808080>{text}</color>";

        string powerId = power.actionID;

        row.pickButton.gameObject.SetActive(!knownBefore && grantedBy == null);
        row.pickButton.interactable = picked || canPick;
        if (row.pickLabel != null)
            row.pickLabel.text = picked ? "Remove" : "Learn";

        row.pickButton.onClick.RemoveAllListeners();
        if (picked)
            row.pickButton.onClick.AddListener(() => RemovePick(session, powerId));
        else
            row.pickButton.onClick.AddListener(() => AddPick(session, powerId));

        string description = Describe(power);
        row.nameButton.onClick.RemoveAllListeners();
        row.nameButton.onClick.AddListener(() => session.ShowDescription(power.DisplayName, description, power.actionID));
        TooltipTrigger.Attach(row.nameButton, "def:" + power.actionID, session.PreviewUnit); //M33
    }

    FeatRow SpawnRow()
    {
        var row = Instantiate(rowTemplate, rowContainer);
        row.gameObject.SetActive(true);
        spawnedRows.Add(row);
        return row;
    }

    void AddPick(LevelUpUIController session, string powerId)
    {
        session.Draft.powerIds.Add(powerId);
        session.RefreshPreview();
        Show(session);
    }

    void RemovePick(LevelUpUIController session, string powerId)
    {
        session.Draft.powerIds.Remove(powerId);
        session.RefreshPreview();
        Show(session);
    }

    //Slots lost by this level-up, per power level: the preview's lost slots less those lost at earlier levels
    static int[] CountNewForfeits(CharacterData before, CharacterData after)
    {
        var counts = new int[PowerProgression.PowerLevelCount];

        foreach (int level in after.forfeitedPowerSlots)
            if (level >= 0 && level < counts.Length) counts[level]++;

        foreach (int level in before.forfeitedPowerSlots)
            if (level >= 0 && level < counts.Length) counts[level]--;

        return counts;
    }

    static PsionicPowerDefinition FindKnownHigherTier(CharacterData data, PsionicPowerDefinition power)
    {
        foreach (var id in data.knownPowerIds)
        {
            var known = PowerDatabase.Get(id);
            if (power.IsLowerTierOf(known)) return known;
        }
        return null;
    }

    static PsionicPowerDefinition FindKnownLowerTier(CharacterData data, PsionicPowerDefinition power)
    {
        foreach (var id in data.knownPowerIds)
        {
            var known = PowerDatabase.Get(id);
            if (known != null && known.IsLowerTierOf(power)) return known;
        }
        return null;
    }

    static string LevelName(int level) => level == 0 ? "0-level" : $"level-{level}";

    //Pane text for a power: its authored description ("Description pending" until the sourcebook psionic powers pass,
    //so missing entries stay easy to spot, D5), then its stats. Shared with the Confirm screen
    public static string Describe(PsionicPowerDefinition power)
    {
        string authored = string.IsNullOrWhiteSpace(power.rulesText) ? "Description pending" : power.rulesText;
        return authored + "\n\n" + BuildStats(power);
    }

    //The power's stats: level, discipline, PP cost, save, power resistance, concentration, augmentations
    static string BuildStats(PsionicPowerDefinition power)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"{(power.powerLevel == 0 ? "0-level" : $"Level {power.powerLevel}")} {power.discipline} power, " +
                      $"{power.basePowerPointCost} PP");

        if (power.saveType.HasValue) sb.AppendLine($"Save: {power.saveType.Value}");
        if (power.allowsPowerResistance) sb.AppendLine("Power resistance applies");
        if (power.concentrationRequired) sb.AppendLine("Concentration");

        foreach (var option in power.augmentationOptions)
            sb.AppendLine($"Augment (+{option.additionalPowerpointCost} PP): {option.effectDescription}");

        return sb.ToString().TrimEnd();
    }
}
