using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

//M31 creation session: Identity, Species and Background on this overlay, then the level-up screens from Class onward in
//a multi-level session (levels 1 to the target level, no XP, nothing pre-selected). Nothing joins the squad until the
//last level is confirmed: onCreated receives the finished character. Back keeps every choice, including Back from the
//level-up session's first screen, which returns here; Cancel anywhere discards the whole creation (onCancelled)
public class CharacterCreationUIController : MonoBehaviour
{
    public static CharacterCreationUIController Instance;

    public enum Screen
    {
        Identity,
        Species,
        Background
    }

    [Header("Text")]
    [SerializeField] private TMP_Text headerText;
    [SerializeField] private TMP_Text screenTitleText;
    [SerializeField] private TMP_Text screenBodyText;
    [SerializeField] private TMP_Text problemsText;

    [Header("Description Pane")]
    [SerializeField] private TMP_Text descriptionTitleText;
    [SerializeField] private TMP_Text descriptionBodyText;
    [SerializeField] private ScrollRect descriptionScroll; //scrolls the body text; reset to the top on each description

    [Header("Layout")]
    [SerializeField] private LayoutElement screenAreaLayout; //ScreenArea's LayoutElement; width set per screen

    [Header("Navigation")]
    [SerializeField] private Button backButton;
    [SerializeField] private Button nextButton;
    [SerializeField] private Button cancelButton;

    public CharacterCreationDraft Draft { get; private set; }
    public Screen CurrentScreen { get; private set; }

    private int targetLevel;
    private string title;
    private System.Action<CharacterData> onCreated;
    private System.Action onCancelled;
    private CharacterData built; //the level-0 character handed to the level-up session; rebuilt in place on return

    private readonly Dictionary<Screen, CreationScreen> screenPanels = new Dictionary<Screen, CreationScreen>();
    private string blockedReason;

    private void Awake()
    {
        Instance = this;

        foreach (var panel in GetComponentsInChildren<CreationScreen>(true))
        {
            if (screenPanels.ContainsKey(panel.ScreenId))
                Debug.LogWarning($"[Creation] Second panel for screen {panel.ScreenId} ignored: {panel.name}");
            else
                screenPanels[panel.ScreenId] = panel;
        }
    }

    //Entry point (New Game squad building, Replace member). title is the header label; targetLevel is 1, or the joining
    //level for a replacement. onCreated runs with the finished character; onCancelled on Cancel or if the overlay is missing
    public static void Open(CharacterCreationDraft draft, int targetLevel, string title,
        System.Action<CharacterData> onCreated, System.Action onCancelled)
    {
        if (draft == null) return;

        if (!PushOverlay())
        {
            onCancelled?.Invoke();
            return;
        }

        Instance.Draft = draft;
        Instance.targetLevel = Mathf.Max(1, targetLevel);
        Instance.title = title;
        Instance.onCreated = onCreated;
        Instance.onCancelled = onCancelled;
        Instance.built = null;

        Instance.WireButtons();
        CombatLog.Add($"=== CHARACTER CREATION ({title}) ===");
        Instance.ShowScreen(Screen.Identity);
    }

    //Opens the overlay first so the Panel's Awake has a set Instance
    static bool PushOverlay()
    {
        UIManager.Instance.PushOverlay(ScreenId.CharacterCreation);
        if (Instance != null) return true;

        Debug.LogError("[Creation] CharacterCreationUIController not found on the CharacterCreation overlay");
        UIManager.Instance.PopOverlay();
        return false;
    }

    void WireButtons()
    {
        Wire(backButton, OnBackPressed);
        Wire(nextButton, OnNextPressed);
        Wire(cancelButton, OnCancelPressed);
    }

    void Wire(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button == null) return;
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(action);
    }

    //Screens
    void ShowScreen(Screen screen)
    {
        CurrentScreen = screen;
        blockedReason = null;
        ShowDescription(null, null);

        if (headerText != null)
            headerText.text = $"{title}: {(string.IsNullOrWhiteSpace(Draft.name) ? "(unnamed)" : Draft.name)}";

        if (screenTitleText != null)
            screenTitleText.text = screen.ToString();

        foreach (var kvp in screenPanels)
            kvp.Value.gameObject.SetActive(kvp.Key == screen);

        bool hasPanel = screenPanels.TryGetValue(screen, out var panel);

        if (screenBodyText != null)
        {
            screenBodyText.gameObject.SetActive(!hasPanel);
            screenBodyText.text = hasPanel ? "" : $"(No panel for the {screen} screen under Panel_CharacterCreation)";
        }

        //Each screen sets the screen area's width; the description pane (flexible width) takes the rest
        if (screenAreaLayout != null)
        {
            float width = hasPanel ? panel.ScreenAreaWidth : 560f;
            screenAreaLayout.minWidth = width;
            screenAreaLayout.preferredWidth = width;
        }

        if (hasPanel)
            panel.Show(this);

        RefreshNavigation();
    }

    //Screens call this after every change to the draft (the header shows the name)
    public void Refresh()
    {
        if (headerText != null)
            headerText.text = $"{title}: {(string.IsNullOrWhiteSpace(Draft.name) ? "(unnamed)" : Draft.name)}";
        RefreshNavigation();
    }

    //Shared description pane, as in the level-up session (null title clears it). Every new description starts at the top.
    //M33: there's no character yet, so ownerId's rules text tokens show their formulas; [[id]] links open tooltips
    public void ShowDescription(string titleText, string description, string ownerId = null)
    {
        if (descriptionTitleText != null)
            descriptionTitleText.text = titleText ?? "";

        if (descriptionBodyText != null)
        {
            string body = titleText == null ? ""
                : (string.IsNullOrWhiteSpace(description) ? "Description pending" : description);
            if (ownerId != null) body = RulesText.Fill(ownerId, body, null);
            body += TooltipLayouts.FlavorFor(ownerId); //M33: flavor under the rules (step 18)

            descriptionBodyText.text = DefinitionLinks.Apply(body);
            TooltipLinkSource.Enable(descriptionBodyText, null);
        }

        if (descriptionScroll != null)
            descriptionScroll.verticalNormalizedPosition = 1f;
    }

    void RefreshNavigation()
    {
        if (backButton != null) backButton.interactable = CurrentScreen > Screen.Identity;

        if (problemsText != null)
            problemsText.text = blockedReason ?? "";
    }

    //Navigation
    void OnNextPressed()
    {
        if (screenPanels.TryGetValue(CurrentScreen, out var panel) &&
            !panel.CanContinue(this, out string reason))
        {
            blockedReason = reason;
            RefreshNavigation();
            return;
        }

        if (CurrentScreen == Screen.Background)
            BeginLevels();
        else
            ShowScreen(CurrentScreen + 1);
    }

    void OnBackPressed()
    {
        if (CurrentScreen > Screen.Identity)
            ShowScreen(CurrentScreen - 1);
    }

    void OnCancelPressed()
    {
        UIManager.Instance.PopOverlay();
        Cancelled();
    }

    //Hand-off: the draft becomes a level-0 character (rebuilt in place if Back returned here), then the level-up screens
    //take it to the target level. Opening the level-up overlay closes this one (only one overlay is ever open)
    void BeginLevels()
    {
        if (built == null)
            built = Draft.Build();
        else
            Draft.Apply(built);

        LevelUpUIController.OpenMultiLevel(built, targetLevel, title, "Cancel discards the new character",
            onFinished: Finished,
            onCancelled: Cancelled,
            onBack: ReturnFromLevels,
            creationDraft: Draft);
    }

    //Back from the level-up session's first screen: the creation screens again, every choice kept
    void ReturnFromLevels()
    {
        if (!PushOverlay())
        {
            Cancelled();
            return;
        }

        WireButtons();
        ShowScreen(Screen.Background);
    }

    void Finished()
    {
        var character = built;
        var callback = onCreated;
        Clear();

        Debug.Log($"[Creation] {character.name} created at level {character.level}.");
        callback?.Invoke(character);
    }

    void Cancelled()
    {
        var callback = onCancelled;
        Clear();

        Debug.Log("[Creation] Character creation cancelled: nothing created");
        callback?.Invoke();
    }

    void Clear()
    {
        Draft = null;
        built = null;
        title = null;
        targetLevel = 0;
        onCreated = null;
        onCancelled = null;
        blockedReason = null;
    }
}
