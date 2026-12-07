using UnityEngine;
using TMPro;
using UnityEngine.UI;

//M30 Main Menu: the game's front door, shown at launch instead of the Hub.
//Buttons are wired in code in OnEnable (Settings panel pattern), so they need no Inspector onClick entries
public class MainMenuController : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button loadButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;

    [Header("Build Label")]
    [SerializeField] private TMP_Text buildLabel;

    [Header("Load Message")]
    [SerializeField] private TMP_Text messageLabel; //M31 (D7): hidden when there's nothing to report

    [Header("New Game Flow")]
    [SerializeField] private NewGamePanelController newGamePanel;

    void OnEnable()
    {
        Wire(newGameButton, OnNewGamePressed);
        Wire(continueButton, OnContinuePressed);
        Wire(loadButton, OnLoadPressed);
        Wire(settingsButton, OnSettingsPressed);
        Wire(quitButton, OnQuitPressed);
        SaveLoadPanelController.OnClosed += Refresh;
        if (newGamePanel != null)
            newGamePanel.Close();
        Refresh();
    }
    void OnDisable()
    {
        SaveLoadPanelController.OnClosed -= Refresh;
    }

    //Continue is disabled when there is no save to load
    public void Refresh()
    {
        if (continueButton != null)
            continueButton.interactable = SaveManager.SaveExists();

        if (buildLabel != null)
            buildLabel.text = Debug.isDebugBuild
                ? $"v{Application.version} Development Build"
                : $"v{Application.version}";

        //M31 (D7): why the last load failed (an older save that was discarded, an unreadable file)
        if (messageLabel != null)
        {
            string message = SaveManager.LastLoadMessage;
            messageLabel.text = message ?? "";
            messageLabel.gameObject.SetActive(!string.IsNullOrEmpty(message));
        }
    }

    void Wire(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button == null) return;
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(action);
    }

    void OnNewGamePressed()
    {
        if (newGamePanel != null)
            newGamePanel.Open();
    }

    void OnContinuePressed()
    {
        //A failed load stays on the Main Menu: refresh so Continue and the message reflect it
        if (!GameFlowManager.Instance.LoadGame())
            Refresh();
    }

    void OnLoadPressed()
    {
        //The panel's Load runs GameFlowManager.LoadGame, the same path as Continue
        UIManager.Instance.PushOverlay(ScreenId.SaveLoad);
    }

    void OnSettingsPressed()
    {
        UIManager.Instance.PushOverlay(ScreenId.Settings);
    }

    void OnQuitPressed()
    {
        if (PersistentChromeController.Instance != null)
            PersistentChromeController.Instance.OnExitGamePressed();
    }
}
