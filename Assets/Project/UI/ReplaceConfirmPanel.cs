using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

//M31 Replace member (Hub overlay, sidebar Replace button; layout copied from Panel_Respec). Pick the member, read the
//warning, Confirm: the creation flow makes the replacement (CharacterCreationManager.BeginReplacement). The old member is
//deleted only when the new character's last level is confirmed; cancelling anywhere keeps them. Afterwards the Hub
//refreshes and selects whoever now holds that squad slot
public class ReplaceConfirmPanel : MonoBehaviour
{
    [SerializeField] private TMP_Text characterInfoText;
    [SerializeField] private TMP_Text joiningLevelText;
    [SerializeField] private TMP_Text warningText;
    [SerializeField] private Button confirmButton;
    [SerializeField] private Button cancelButton;

    [Header("Character Selection")]
    [SerializeField] private Transform characterButtonRow;   //row of squad buttons at the top of the panel
    [SerializeField] private Button characterButtonTemplate; //inactive template button (label: name and level)
    [SerializeField] private Color selectedButtonColor = new Color(0.35f, 0.55f, 0.85f, 1f);
    [SerializeField] private Color unselectedButtonColor = new Color(0.36f, 0.4f, 0.47f, 1f);

    private CharacterData targetCharacter;
    private readonly List<Button> spawnedButtons = new List<Button>();

    void OnEnable()
    {
        //Start on the character last selected at the Hub, otherwise the first squad member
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
            cancelButton.onClick.AddListener(() => UIManager.Instance.PopOverlay());
        }
    }

    void Populate()
    {
        bool inRespec = RespecManager.Instance != null && RespecManager.Instance.IsInRespec;

        if (targetCharacter == null)
        {
            if (characterInfoText != null) characterInfoText.text = "Select a squad member to replace";
            if (joiningLevelText != null) joiningLevelText.text = "";
            if (warningText != null) warningText.text = "";
            if (confirmButton != null) confirmButton.interactable = false;
            return;
        }

        string name = targetCharacter.name;
        int joiningLevel = SquadManager.Instance.GetJoiningLevel(targetCharacter.characterId);

        if (characterInfoText != null)
            characterInfoText.text = $"{name}: Level {targetCharacter.level}";

        if (joiningLevelText != null)
            joiningLevelText.text = $"The replacement joins at level {joiningLevel} (the median level of the other five).";

        if (warningText != null)
            warningText.text = inRespec
                ? "Finish or cancel the respec in progress first."
                : $"{name} will be removed from the game permanently. Class-granted items are deleted with them; the rest " +
                  $"of their gear goes to the ship storage.\nNothing changes until the new character is confirmed: " +
                  $"cancelling at any point keeps {name}.";

        if (confirmButton != null)
            confirmButton.interactable = !inRespec;
    }

    //One button per squad member; the selected one is highlighted.  Clicking switches the target (and the Hub selection)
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
                    HubUIController.Instance.OnCharacterSelected(captured);
                BuildCharacterButtons();
                Populate();
            });
        }
    }

    void OnConfirmPressed()
    {
        if (targetCharacter == null || CharacterCreationManager.Instance == null) return;

        var member = targetCharacter;
        int slot = SquadManager.Instance.GetSquad().IndexOf(member);

        //This panel closes first, so the creation overlay opens on top of the Hub
        UIManager.Instance.PopOverlay();

        CharacterCreationManager.Instance.BeginReplacement(member, replaced =>
        {
            if (HubUIController.Instance == null) return;

            var squad = SquadManager.Instance.GetSquad();
            var selected = replaced && slot >= 0 && slot < squad.Count ? squad[slot] : member;
            HubUIController.Instance.OnCharacterSelected(selected);
            HubUIController.Instance.Refresh();
        });
    }
}
