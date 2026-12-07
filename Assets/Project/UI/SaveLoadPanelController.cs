using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class SaveLoadPanelController : MonoBehaviour
{
    [Header("Slot Buttons")]
    [SerializeField] private Button[] slotButtons; // 5 slots
    [SerializeField] private TMP_Text[] slotLabels;

    [Header("Action Buttons")]
    [SerializeField] private Button saveButton;
    [SerializeField] private Button loadButton;
    [SerializeField] private Button deleteButton;
    [SerializeField] private Button closeButton;

    [Header("Confirmation")]
    [SerializeField] private GameObject confirmPanel;
    [SerializeField] private TMP_Text confirmText;
    [SerializeField] private Button confirmYesButton;
    [SerializeField] private Button confirmNoButton;

    private int selectedSlot = -1;
    private System.Action pendingConfirmAction;

    //Raised when the panel closes, so the Main Menu can refresh Continue after a delete
    public static event System.Action OnClosed;

    void OnEnable()
    {
        RefreshSlots();

        for (int i = 0; i < slotButtons.Length; i++)
        {
            int capturedIndex = i;
            if (slotButtons[i] != null)
            {
                slotButtons[i].onClick.RemoveAllListeners();
                slotButtons[i].onClick.AddListener(() => OnSlotSelected(capturedIndex));
            }
        }

        if (saveButton != null)
        {
            saveButton.onClick.RemoveAllListeners();
            saveButton.onClick.AddListener(OnSavePressed);
        }

        if (loadButton != null)
        {
            loadButton.onClick.RemoveAllListeners();
            loadButton.onClick.AddListener(OnLoadPressed);
        }

        if (deleteButton != null)
        {
            deleteButton.onClick.RemoveAllListeners();
            deleteButton.onClick.AddListener(OnDeletePressed);
        }

        if (closeButton != null)
        {
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(() => UIManager.Instance.PopOverlay());
        }

        if (confirmYesButton != null)
        {
            confirmYesButton.onClick.RemoveAllListeners();
            confirmYesButton.onClick.AddListener(OnConfirmYes);
        }

        if (confirmNoButton != null)
        {
            confirmNoButton.onClick.RemoveAllListeners();
            confirmNoButton.onClick.AddListener(OnConfirmNo);
        }

        if (confirmPanel != null)
            confirmPanel.SetActive(false);

        selectedSlot = -1;
        RefreshActionButtons();
    }

    void OnDisable()
    {
        OnClosed?.Invoke();
    }

    //One save file for now (SaveManager.SavePath): slot 1 is that file and the other slots are disabled.
    //DEFERRED (polish pass): multi-slot saves with metadata (timestamps, squad summary)
    void RefreshSlots()
    {
        for (int i = 0; i < slotLabels.Length; i++)
        {
            if (slotLabels[i] == null) continue;

            slotLabels[i].text = i == 0
                ? (SaveManager.SaveExists() ? "Slot 1: Saved game" : "Slot 1: Empty")
                : $"Slot {i + 1}: Not available yet";
        }

        for (int i = 0; i < slotButtons.Length; i++)
        {
            if (slotButtons[i] != null)
                slotButtons[i].interactable = i == 0;
        }
    }

    void OnSlotSelected(int index)
    {
        selectedSlot = index;
        RefreshActionButtons();
    }

    void RefreshActionButtons()
    {
        bool slotSelected = selectedSlot >= 0;

        bool inCombat = GameFlowManager.Instance != null &&
                GameFlowManager.Instance.currentState == GameFlowManager.GameState.Combat;

        //Nothing to save from the Main Menu: the roster isn't built until New Game, Continue or Load
        bool onMainMenu = GameFlowManager.Instance != null &&
                GameFlowManager.Instance.currentState == GameFlowManager.GameState.MainMenu;

        //A respec rebuilds the character level by level; saving halfway would keep a partly rebuilt character
        bool inRespec = RespecManager.Instance != null && RespecManager.Instance.IsInRespec;

        if (saveButton != null) saveButton.interactable = slotSelected && !inCombat && !onMainMenu && !inRespec;
        if (loadButton != null) loadButton.interactable = slotSelected && !inCombat;
        if (deleteButton != null) deleteButton.interactable = slotSelected;
    }

    void OnSavePressed()
    {
        ShowConfirm($"Save to Slot {selectedSlot + 1}?", () =>
        {
            if (CampaignManager.Instance != null)
                SaveManager.Save(
                    CampaignManager.Instance.GetCampaignData(),
                    SquadManager.Instance.GetSquad());

            RefreshSlots();
        });
    }

    void OnLoadPressed()
    {
        ShowConfirm($"Load Slot {selectedSlot + 1}? Unsaved progress will be lost.", () =>
        {
            //M30: same path as Continue: fresh roster, load onto it, then the Hub (which closes this overlay)
            GameFlowManager.Instance.LoadGame();
        });
    }

    void OnDeletePressed()
    {
        ShowConfirm($"Delete Slot {selectedSlot + 1}?", () =>
        {
            SaveManager.DeleteSave();
            RefreshSlots();
        });
    }

    void ShowConfirm(string message, System.Action onConfirm)
    {
        if (confirmPanel == null) return;

        pendingConfirmAction = onConfirm;

        if (confirmText != null)
            confirmText.text = message;

        confirmPanel.SetActive(true);
    }

    void OnConfirmYes()
    {
        if (confirmPanel != null)
            confirmPanel.SetActive(false);

        pendingConfirmAction?.Invoke();
        pendingConfirmAction = null;
    }

    void OnConfirmNo()
    {
        if (confirmPanel != null)
            confirmPanel.SetActive(false);

        pendingConfirmAction = null;
    }
}