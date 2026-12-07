using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

//M30 level-up session: one level at a time, for a character with a banked level (CharacterData.CanLevelUp).
//The player's picks build a LevelUpDraft; nothing is written to the character until Confirm, which applies the
//banked level (ApplyBankedLevel) and then the draft. Back keeps every pick; Cancel discards the draft.
//Screens read Preview: a copy of the character with the level and the current draft applied, rebuilt by
//RefreshPreview whenever the draft changes, so later screens see the result of earlier picks.
//Screen order follows LevelUpDraft's apply order; a screen is skipped when the level brings nothing for it.
//Pregens still on their route start with the level's route picks pre-selected (RouteDraft); confirming different picks
//takes the pregen off its route for good (CharacterData.followsRoute)
//Multi-level sessions (OpenMultiLevel): respec, creation and joining level re-take levels here one session after another,
//with no XP spent and no route; the caller's callbacks run on the last Confirm or on Cancel
public class LevelUpUIController : MonoBehaviour
{
    public static LevelUpUIController Instance;

    //Screen order follows LevelUpDraft's apply order: class features and choices before feats
    //(a path chosen this level adds its class bonus feats). The Summary reviews the level just before Confirm (M31 D11)
    public enum Screen
    {
        Class,
        AbilityIncrease,
        SkillRanks,
        ClassFeatures,
        ClassChoices,
        Feats,
        BonusFeats,
        Powers,
        Summary,
        Confirm
    }

    [Header("Text")]
    [SerializeField] private TMP_Text headerText;
    [SerializeField] private TMP_Text screenTitleText;
    [SerializeField] private TMP_Text screenBodyText;
    [SerializeField] private TMP_Text problemsText;

    [Header("Description Pane")]
    [SerializeField] private TMP_Text descriptionTitleText;
    [SerializeField] private TMP_Text descriptionBodyText;

    [Header("Navigation")]
    [SerializeField] private Button backButton;
    [SerializeField] private Button nextButton;
    [SerializeField] private Button confirmButton;
    [SerializeField] private Button cancelButton;

    public CharacterData Character { get; private set; }
    public LevelUpDraft Draft { get; private set; }
    public CharacterData LeveledBase { get; private set; }  //level applied, no picks: what the level grants
    public CharacterData Preview { get; private set; }      //level and current draft applied
    public LevelUpDraft RouteDraft { get; private set; }    //the pregen route's picks for this level; null when not on a route
    public List<string> PreviewProblems { get; } = new List<string>();
    public Screen CurrentScreen { get; private set; }
    public int NewLevel => Character != null ? Character.level + 1 : 0;
    //M31 multi-level session (respec, creation, joining level): levels up to TargetLevel with no XP spent and no route,
    //one session after another. The owner's callbacks run when the last level is confirmed (onFinished) or on Cancel
    public bool IsMultiLevel { get; private set; }
    public int TargetLevel { get; private set; }
    private string multiLevelTitle; //header label, e.g. "Respec"
    private string cancelNote;      //what Cancel does, shown in the header
    private System.Action onFinished;
    private System.Action onCancelled;
    private System.Action onBack;   //creation: Back from the first screen of the first level returns to the owner's screens
    private int firstLevel;         //the first level this multi-level session takes
    private bool CanBackOut => onBack != null && NewLevel == firstLevel;

    //M31: the creation draft for a new character or a respec (null for a standard level-up). On the first level, the Class
    //screen sets its class and the Attributes screen its base scores; each change rebuilds the character
    //(RebuildFromCreation). DEFERRED (M32 Multiclassing): standard level-ups make every class selectable too, defaulting
    //to the character's highest-level class
    public CharacterCreationDraft CreationDraft { get; private set; }
    public bool CanChangeClass => CreationDraft != null && NewLevel == firstLevel;

    //M31: the Ability Increase screen runs the point buy (first level of a new character; the creation draft's pointBuy)
    public bool IsPointBuy => CanChangeClass && CreationDraft.pointBuy;

    private readonly Dictionary<Screen, LevelUpScreen> screenPanels = new Dictionary<Screen, LevelUpScreen>();
    private string blockedReason; //why the current screen's panel is holding the player (CanContinue)
    private PregenLevelPlan routeStep; //this level's route entry; null when not following a route

    void Awake()
    {
        Instance = this;

        //Screen panels are found under this panel; a screen without one shows placeholder text
        foreach (var panel in GetComponentsInChildren<LevelUpScreen>(true))
        {
            if (screenPanels.ContainsKey(panel.ScreenId))
                Debug.LogWarning($"[LevelUp] Second panel for screen {panel.ScreenId} ignored: {panel.name}");
            else
                screenPanels[panel.ScreenId] = panel;
        }
    }

    //Entry point (portrait Level Up button). Opens the overlay first so the panel's Awake has set Instance
    public static void Open(CharacterData character)
    {
        if (character == null || !character.CanLevelUp) return;

        if (GameFlowManager.Instance != null &&
            GameFlowManager.Instance.currentState == GameFlowManager.GameState.Combat) return;

        UIManager.Instance.PushOverlay(ScreenId.LevelUp);

        if (Instance == null)
        {
            Debug.LogError("[LevelUp] LevelUpUIController not found on the LevelUp overlay");
            UIManager.Instance.PopOverlay();
            return;
        }

        Instance.IsMultiLevel = false;
        Instance.Begin(character);
    }

    //M30 respec entry (3.6). RespecManager.TryBeginRespec has rebuilt the character to level 0 from its respec draft; the
    //player re-takes every level through the screens in a multi-level session. M31 (D8): the draft makes every class
    //selectable on the first level (no point buy: base scores are kept)
    public static void OpenRespec(CharacterData character)
    {
        if (character == null || RespecManager.Instance == null || !RespecManager.Instance.IsInRespec) return;

        OpenMultiLevel(character, RespecManager.Instance.TargetLevel, "Respec",
            "Cancel ends the whole respec and refunds it",
            onFinished: RespecManager.Instance.FinalizeRespec,
            onCancelled: RespecManager.Instance.CancelRespec,
            creationDraft: RespecManager.Instance.RespecDraft);
    }

    //M31 multi-level session: re-takes levels (character.level + 1) to targetLevel through the screens, one session
    //after another, with no XP spent and nothing pre-selected. Used by respec, creation (level 1) and joining level.
    //onFinished runs after the last level is confirmed; onCancelled runs on Cancel at any level, or if the session
    //can't open. onBack (optional, creation) runs on Back from the first screen of the first level. creationDraft
    //(optional, new character and respec) makes the class and base scores choosable on the first level (CanChangeClass)
    public static void OpenMultiLevel(CharacterData character, int targetLevel, string title, string cancelNote,
        System.Action onFinished, System.Action onCancelled, System.Action onBack = null,
        CharacterCreationDraft creationDraft = null)
    {
        if (character == null || character.level >= targetLevel)
        {
            Debug.LogWarning($"[LevelUp] Multi-level session not opened: {character?.name ?? "no character"} " +
                             $"is already at or above level {targetLevel}");
            onCancelled?.Invoke();
            return;
        }

        UIManager.Instance.PushOverlay(ScreenId.LevelUp);

        if (Instance == null)
        {
            Debug.LogError("[LevelUp] LevelUpUIController not found on the LevelUp overlay");
            UIManager.Instance.PopOverlay();
            onCancelled?.Invoke();
            return;
        }

        Instance.IsMultiLevel = true;
        Instance.TargetLevel = targetLevel;
        Instance.multiLevelTitle = title;
        Instance.cancelNote = cancelNote;
        Instance.onFinished = onFinished;
        Instance.onCancelled = onCancelled;
        Instance.onBack = onBack;
        Instance.firstLevel = character.level + 1;
        Instance.CreationDraft = creationDraft;
        Instance.Begin(character);
    }

    //M31 new character and respec: a class (or, Step 9, base score) change rebuilds the level-0 character from the
    //creation draft in place and restarts this level's picks on the current screen. First level only
    public void RebuildFromCreation()
    {
        if (CreationDraft == null || Character == null) return;

        var screen = CurrentScreen;
        CreationDraft.Apply(Character); //BuildToLevel(0): class skills, background overlap, pending hit die all reset
        Begin(Character, screen);
    }

    void Begin(CharacterData character, Screen startScreen = Screen.Class)
    {
        Character = character;

        //This level's HP roll: made once, when the session first opens, and kept on the character until the level
        //applies, so cancelling and reopening can't re-roll it (level 1 is always the maximum). A natural 1 may
        //be rerolled from the Summary screen (RerollHitDie)
        if (character.pendingHitDieRoll == 0)
        {
            var classDef = ClassDatabase.Get(character.classId);
            if (classDef != null)
            {
                character.pendingHitDieRoll = classDef.RollHitDie(NewLevel);
                CombatLog.Add($"{character.name} rolls d{classDef.hitDie} for level {NewLevel} HP: {character.pendingHitDieRoll}");
            }
        }

        LeveledBase = BuildPreview(null, null);

        //Pregen route (3.5): a pregen still on its route starts with the level's route picks pre-selected.
        //RouteDraft is kept apart for the deviation check at Confirm
        //Multi-level sessions (respec, creation, joining level) never use a route: nothing is pre-selected
        routeStep = IsMultiLevel ? null : GetRouteStep(character, NewLevel);
        RouteDraft = routeStep != null ? LevelUpDraft.FromPlan(routeStep, LeveledBase) : null;
        Draft = routeStep != null ? LevelUpDraft.FromPlan(routeStep, LeveledBase) : new LevelUpDraft();
        RefreshPreview();

        WireButtons();

        Debug.Log($"=== LEVEL UP: {character.name} (Level {NewLevel}) ===");
        ShowScreen(startScreen);
    }

    void WireButtons()
    {
        Wire(backButton, OnBackPressed);
        Wire(nextButton, OnNextPressed);
        Wire(confirmButton, OnConfirmPressed);
        Wire(cancelButton, OnCancelPressed);
    }

    void Wire(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button == null) return;
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(action);
    }

    //Preview

    //A copy of the character with the banked level applied, then the draft (if any). Logging is muted:
    //previews are rebuilt on every pick and must not repeat the level-up in the combat log
    CharacterData BuildPreview(LevelUpDraft draft, List<string> problems)
    {
        var copy = Character.CloneForPreview();

        bool wasMuted = CombatLog.Muted;
        CombatLog.Muted = true;
        try
        {
            if (IsMultiLevel)
                copy.ApplyRespecLevel();
            else
                copy.ApplyBankedLevel(autoApplyRoute: false);
            if (draft != null)
                draft.ApplyTo(copy, problems ?? new List<string>());
        }
        finally
        {
            CombatLog.Muted = wasMuted;
        }

        return copy;
    }

    //Screens call this after every change to the draft. Picks an earlier change made inapplicable are dropped here, on
    //every screen, so they never linger as problems: a mutation upgrade whose mutation was removed, a power whose slot
    //came from a removed path (or a tier replaced by a higher pick), a feat whose prerequisite was removed
    public void RefreshPreview()
    {
        PreviewProblems.Clear();
        Preview = BuildPreview(Draft, PreviewProblems);

        int dropped = Draft.choiceOptionIds.RemoveAll(id => !Preview.takenChoiceOptionIds.Contains(id))
                    + Draft.powerIds.RemoveAll(id => !Preview.knownPowerIds.Contains(id))
                    + Draft.generalFeatIds.RemoveAll(id => !Preview.equippedFeatIds.Contains(id))
                    + Draft.bonusFeatIds.RemoveAll(id => !Preview.equippedFeatIds.Contains(id));

        if (dropped > 0)
        {
            PreviewProblems.Clear();
            Preview = BuildPreview(Draft, PreviewProblems);
        }

        RefreshNavigation();
    }

    //The leveled character with any draft applied, without touching the session's draft or preview. Screens use it
    //to measure one pick on its own (for example an ability increase's knock-on changes)
    public CharacterData PreviewWith(LevelUpDraft draft)
    {
        return BuildPreview(draft, new List<string>());
    }

    //Screens and navigation
    bool IsScreenVisible(Screen screen)
    {
        switch (screen)
        {
            case Screen.AbilityIncrease:
                //New character, first level: the point buy. Otherwise ability increase levels only (+1 to one attribute)
                return IsPointBuy || CharacterProgression.IsASILevel(NewLevel);
            case Screen.Feats:
                //General picks only: granted feats are taken automatically, so they're not a choice
                return LeveledBase.featPointsAvailable > 0;
            case Screen.BonusFeats:
                //Shown even when the pick will be lost, so the player sees why
                return LeveledBase.bonusFeatPointsAvailable > 0;
            case Screen.ClassFeatures:
                return HasClassFeaturePurchases();
            case Screen.ClassChoices:
                //Only when a choice can be made now; the rest carry to a later level. Reads the preview: a class
                //feature bought this level can make a mutation upgrade selectable
                return LevelUpDraft.CountResolvableChoices(Preview) > 0 || Draft.choiceOptionIds.Count > 0;
            case Screen.Powers:
                //Path choices can add power slots, so this reads the preview with the draft applied. Also shown when
                //slots will be lost, so the player sees why
                return PowerProgression.HasPendingPicks(Preview) || Draft.powerIds.Count > 0 || Draft.ForfeitedPowerSlots > 0;
            default:
                return true; //Class, Summary, Skill ranks (every level grants at least one), Confirm
        }
    }

    //TEMP (sourcebook class passes): purchase schemes are Helix Warrior mutations only. Shown while a purchase is
    //affordable; unspent points carry to later levels, so the screen never holds the player
    bool HasClassFeaturePurchases()
    {
        return Draft.classFeatureIds.Count > 0 || LevelUpDraft.HasAffordableClassFeature(LeveledBase);
    }

    Screen? FindVisible(Screen from, int direction)
    {
        int i = (int)from + direction;
        int count = System.Enum.GetValues(typeof(Screen)).Length;

        while (i >= 0 && i < count)
        {
            if (IsScreenVisible((Screen)i)) return (Screen)i;
            i += direction;
        }

        return null;
    }

    void ShowScreen(Screen screen)
    {
        CurrentScreen = screen;
        blockedReason = null;
        ShowDescription(null, null);

        if (headerText != null)
            headerText.text = IsMultiLevel
                ? $"{Character.name}: {multiLevelTitle}, level {NewLevel} of {TargetLevel}\n({cancelNote})"
                : $"{Character.name}: Level {Character.level} -> {NewLevel}";

        if (screenTitleText != null)
            screenTitleText.text = screen == Screen.AbilityIncrease && IsPointBuy ? "Attributes" : GetScreenTitle(screen);

        //The screen's own panel; the body text only shows if a panel is missing from the scene
        foreach (var kvp in screenPanels)
            kvp.Value.gameObject.SetActive(kvp.Key == screen);

        bool hasPanel = screenPanels.TryGetValue(screen, out var panel);

        if (screenBodyText != null)
        {
            screenBodyText.gameObject.SetActive(!hasPanel);
            screenBodyText.text = hasPanel ? "" : $"(No panel for the {GetScreenTitle(screen)} screen under Panel_LevelUp)";
        }

        if (hasPanel)
            panel.Show(this);

        RefreshNavigation();
    }

    //Shared description pane: the selected item's name and description (null title clears it). Missing text shows
    //"Description pending", so absent entries are easy to spot in testing (D5). Tooltips are the M33 milestone
    public void ShowDescription(string title, string description)
    {
        if (descriptionTitleText != null)
            descriptionTitleText.text = title ?? "";

        if (descriptionBodyText != null)
            descriptionBodyText.text = title == null
                ? ""
                : (string.IsNullOrWhiteSpace(description) ? "Description pending" : description);
    }

    void RefreshNavigation()
    {
        if (Character == null) return;

        bool onConfirm = CurrentScreen == Screen.Confirm;
        var unresolved = Draft.GetUnresolved(Preview);
        bool canConfirm = PreviewProblems.Count == 0 && unresolved.Count == 0;

        if (backButton != null) backButton.interactable = FindVisible(CurrentScreen, -1).HasValue || CanBackOut;
        if (nextButton != null) nextButton.gameObject.SetActive(!onConfirm);
        if (confirmButton != null)
        {
            confirmButton.gameObject.SetActive(onConfirm);
            confirmButton.interactable = canConfirm;
        }

        if (problemsText != null)
        {
            var lines = new List<string>();
            if (!string.IsNullOrEmpty(blockedReason)) lines.Add(blockedReason);
            foreach (var problem in PreviewProblems) lines.Add($"Problem: {problem}");
            if (onConfirm && unresolved.Count > 0) lines.Add("Still to choose: " + string.Join(", ", unresolved));
            problemsText.text = string.Join("\n", lines);
        }
    }

    void OnNextPressed()
    {
        //A screen panel can hold the player here (for example, skill ranks left unspent)
        if (screenPanels.TryGetValue(CurrentScreen, out var panel) &&
            !panel.CanContinue(this, out string reason))
        {
            blockedReason = reason;
            RefreshNavigation();
            return;
        }

        var next = FindVisible(CurrentScreen, 1);
        if (next.HasValue) ShowScreen(next.Value);
    }

    void OnBackPressed()
    {
        var previous = FindVisible(CurrentScreen, -1);
        if (previous.HasValue)
        {
            ShowScreen(previous.Value);
            return;
        }

        //First screen of a multi-level session's first level: hand back to the owner (creation: back to Background)
        if (CanBackOut)
        {
            var back = onBack;
            Close();
            back();
        }
    }

    //A natural 1 on this level's hit die may be rerolled, by choice (purists keep it). Any other result is final.
    //Every natural 1 qualifies, so a reroll that comes up 1 again can be rerolled again. Used by SummaryScreen.
    //DEFERRED: candidate for a customizable difficulty setting
    public bool CanRerollHitDie()
    {
        return Character != null && NewLevel > 1 && Character.pendingHitDieRoll == 1;
    }

    public void RerollHitDie()
    {
        if (!CanRerollHitDie()) return;

        var classDef = ClassDatabase.Get(Character.classId);
        if (classDef == null) return;

        Character.pendingHitDieRoll = classDef.RollHitDie(NewLevel);
        CombatLog.Add($"{Character.name} rerolls a natural 1 on d{classDef.hitDie} for level {NewLevel} HP: {Character.pendingHitDieRoll}");

        LeveledBase = BuildPreview(null, null);
        RefreshPreview();
        ShowScreen(CurrentScreen);
    }

    //The route entry for this level, for a pregen still on its route (null otherwise: custom characters,
    //pregens that left their route, or a route without this level)
    static PregenLevelPlan GetRouteStep(CharacterData character, int level)
    {
        if (!character.followsRoute) return null;

        var plan = PregenDatabase.GetPlan(character.characterId);
        return plan != null && plan.TryGetValue(level, out var step) ? step : null;
    }


    void OnConfirmPressed()
    {
        if (Character == null) return;

        RefreshPreview();
        if (PreviewProblems.Count > 0 || Draft.GetUnresolved(Preview).Count > 0) return;

        var character = Character;
        var problems = new List<string>();

        //Pregen route (3.5): any pick that differs from the route takes the pregen off it for good
        if (RouteDraft != null && !Draft.Matches(RouteDraft))
        {
            character.followsRoute = false;
            CombatLog.Add($"[LevelUp] {character.name} leaves the pregen route: later levels have no pre-selected picks.");
        }

        if (IsMultiLevel)
            character.ApplyRespecLevel(); //no XP spent: re-takes a level (respec, creation, joining level)
        else
            character.ApplyBankedLevel(autoApplyRoute: false);
        Draft.ApplyTo(character, problems);

        //The preview applied cleanly, so this should never log
        foreach (var problem in problems)
            Debug.LogWarning($"[LevelUp] {character.name} level {character.level}: {problem}");

        CombatLog.Add($"[LevelUp] {character.name} reached level {character.level}.");

        //Multi-level: straight on to the next level until the target is reached, then the owner's onFinished
        if (IsMultiLevel && character.level < TargetLevel)
        {
            Begin(character);
            return;
        }

        var finished = IsMultiLevel ? onFinished : null;
        Close();

        finished?.Invoke();

        character.NotifyChanged(); //card shows the new level; the button stays lit if another level is banked
        if (GameFlowManager.Instance != null)
            GameFlowManager.Instance.CheckLevelUpPending();
    }

    void OnCancelPressed()
    {
        //Multi-level: cancelling any level hands back to the session's owner (respec: character restored, cost refunded)
        if (IsMultiLevel)
        {
            var cancelled = onCancelled;
            var character = Character;
            Close();
            cancelled?.Invoke();
            character?.NotifyChanged();
            return;
        }

        if (Character != null)
            CombatLog.Add($"[LevelUp] {Character.name}: level-up cancelled, nothing changed.");

        Close();
    }

    void Close()
    {
        Character = null;
        Draft = null;
        LeveledBase = null;
        Preview = null;
        RouteDraft = null;
        routeStep = null;
        IsMultiLevel = false;
        TargetLevel = 0;
        multiLevelTitle = null;
        cancelNote = null;
        onFinished = null;
        onCancelled = null;
        onBack = null;
        firstLevel = 0;
        CreationDraft = null;
        PreviewProblems.Clear();

        UIManager.Instance.PopOverlay();
    }

    //Screen titles
    static string GetScreenTitle(Screen screen)
    {
        switch (screen)
        {
            case Screen.Class: return "Class";
            case Screen.Summary: return "Summary";
            case Screen.AbilityIncrease: return "Ability Increase";
            case Screen.SkillRanks: return "Skill Ranks";
            case Screen.Feats: return "Feats";
            case Screen.BonusFeats: return "Class Bonus Feats";
            case Screen.ClassFeatures: return "Class Features";
            case Screen.ClassChoices: return "Class Choices";
            case Screen.Powers: return "Powers";
            case Screen.Confirm: return "Confirm";
            default: return screen.ToString();
        }
    }
}