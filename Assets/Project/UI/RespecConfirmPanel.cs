using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class RespecConfirmPanel : MonoBehaviour
{
    [SerializeField] private TMP_Text characterInfoText;
    [SerializeField] private TMP_Text respecCostText;
    [SerializeField] private TMP_Text creditBalanceText;
    [SerializeField] private TMP_Text warningText;
    [SerializeField] private Button confirmButton;
    [SerializeField] private Button cancelButton;

    [Header("Character Selection")]
    [SerializeField] private Transform characterButtonRow;      //row of squad buttons at the top of the panel
    [SerializeField] private Button characterButtonTemplate;    //inactive template button (label: name and level)
    [SerializeField] private Color selectedButtonColor = new Color(0.35f, 0.55f, 0.85f, 1f);
    [SerializeField] private Color unselectedButtonColor = new Color(0.36f, 0.4f, 0.47f, 1f);

    private CharacterData targetCharacter;
    private readonly System.Collections.Generic.List<Button> spawnedButtons = new System.Collections.Generic.List<Button>();

    void OnEnable()
    {
        //Start on the character last selected at the Hub (portrait click), otherwise the first squad member
        targetCharacter = HubUIController.Instance != null ? HubUIController.Instance.GetSelectedCharacter() : null;

        var squad = SquadManager.Instance.GetSquad();
        if (targetCharacter == null || !squad.Contains(targetCharacter))
            targetCharacter = squad.Count > 0 ? squad[0] : null;

        BuildCharacterButtons();
        Populate();

        if (confirmButton != null)
        {
            confirmButton.onClick.RemoveAllListeners();
            confirmButton.onClick.AddListener(OnConfirmPressed);
        }

        if (cancelButton != null)
        {
            cancelButton.onClick.RemoveAllListeners();
            cancelButton.onClick.AddListener(OnCancelPressed);
        }
    }

    void Populate()
    {
        if (targetCharacter == null)
        {
            if (characterInfoText != null) characterInfoText.text = "Select a character to respec.";
            if (respecCostText != null) respecCostText.text = "";
            if (creditBalanceText != null) creditBalanceText.text = "";
            if (warningText != null) warningText.text = "";
            if (confirmButton != null) confirmButton.interactable = false;
            return;
        }

        if (characterInfoText != null)
            characterInfoText.text = $"{targetCharacter.name} — Level {targetCharacter.level}";

        int cost = RespecCostCalculator.Calculate(targetCharacter);
        int balance = SquadManager.Instance.creditBalance.credits;

        if (respecCostText != null)
            respecCostText.text = cost == 0
                ? "Cost: 0 credits (first respec)"
                : $"Cost: {cost} credits";

        if (creditBalanceText != null)
            creditBalanceText.text = $"Balance: {balance} credits";

        if (warningText != null)
            warningText.text = "This resets the class and every level's choices: pick any class, then re-choose each level " +
                               "from level 1 through the level-up screens.\n" +
                               "Name, portrait, species, background and base attributes are kept. Pregens leave their route for good.";

        if (confirmButton != null)
            confirmButton.interactable = balance >= cost;
    }

    //One button per squad member; the selected one is highlighted. Clicking switches the respec target
    void BuildCharacterButtons()
    {
        foreach (var button in spawnedButtons)
            Destroy(button.gameObject);
        spawnedButtons.Clear();

        if (characterButtonRow == null || characterButtonTemplate == null) return;

        foreach (var character in SquadManager.Instance.GetSquad())
        {
            var button = Instantiate(characterButtonTemplate, characterButtonRow);
            button.gameObject.SetActive(true);
            spawnedButtons.Add(button);

            var label = button.GetComponentInChildren<TMP_Text>();
            if (label != null) label.text = $"{character.name}\nLevel {character.level}";

            if (button.targetGraphic != null)
                button.targetGraphic.color = character == targetCharacter ? selectedButtonColor : unselectedButtonColor;

            var captured = character;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() =>
            {
                targetCharacter = captured;
                if (HubUIController.Instance != null)
                    HubUIController.Instance.OnCharacterSelected(captured); //keep the Hub selection in sync
                BuildCharacterButtons();
                Populate();
            });
        }
    }

    void OnConfirmPressed()
    {
        if (targetCharacter == null) return;

        if (RespecManager.Instance == null)
        {
            Debug.LogError("[Respec] No RespecManager in the scene: add the RespecManager component (e.g. on the SquadManager object).");
            return;
        }

        if (!RespecManager.Instance.TryBeginRespec(targetCharacter, out string failReason))
        {
            CombatLog.Add($"[Respec] Cannot respec: {failReason}");
            return;
        }

        //Re-take every level through the level-up screens (3.8). This panel closes first, so the level-up overlay
        //opens on top of the Hub
        UIManager.Instance.PopOverlay();
        LevelUpUIController.OpenRespec(targetCharacter);
    }

    void OnCancelPressed()
    {
        UIManager.Instance.PopOverlay();
    }
}
