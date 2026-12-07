using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

//M30 New Game flow (Main Menu): overwrite check (when a save exists), difficulty, squad, then
//GameFlowManager.NewGame. One page shows at a time. Back on Squad returns to Difficulty;
//Back on Difficulty or Cancel on the overwrite check closes the flow.
//M31: the squad page is squad building: six slots starting as the pregens, each with a Replace button
public class NewGamePanelController : MonoBehaviour
{
    [Header("Pages")]
    [SerializeField] private GameObject overwritePage;
    [SerializeField] private GameObject difficultyPage;
    [SerializeField] private GameObject squadPage;

    [Header("Overwrite Check")]
    [SerializeField] private TMP_Text overwriteText;
    [SerializeField] private Button overwriteContinueButton;
    [SerializeField] private Button overwriteCancelButton;

    [Header("Difficulty")]
    [SerializeField] private Button spaceCadetButton;
    [SerializeField] private Button easyButton;
    [SerializeField] private Button normalButton;
    [SerializeField] private Button hardButton;
    [SerializeField] private Button brutalButton;
    [SerializeField] private TMP_Text selectedDifficultyText;
    [SerializeField] private Button difficultyNextButton;
    [SerializeField] private Button difficultyBackButton;

    [Header("Squad")]
    [SerializeField] private Transform slotContainer;        //M31: one row per squad slot
    [SerializeField] private SquadSlotRow slotRowTemplate;   //M31: inactive row: name label and Replace button
    [SerializeField] private Button startButton;
    [SerializeField] private Button squadBackButton;

    //M31 squad building: the six slots in squad order
    private List<CharacterData> startingSquad = new List<CharacterData>();
    private readonly List<SquadSlotRow> spawnedRows = new List<SquadSlotRow>();

    private DifficultySettings.DifficultyLevel selectedDifficulty;

    //Called by MainMenuController's New Game button
    public void Open()
    {
        gameObject.SetActive(true);
        WireButtons();

        selectedDifficulty = DifficultySettings.DifficultyLevel.Normal;

        //M31: the squad page starts as six freshly built pregens each time the New Game flow opens
        startingSquad = CharacterCreationManager.Instance.BuildPregenSquad();

        if (SaveManager.SaveExists())
        {
            if (overwriteText != null)
                overwriteText.text = "A save already exists. Starting a new game won't delete it, " +
                                     "but your next save will overwrite it.";
            ShowPage(overwritePage);
        }
        else
        {
            ShowDifficultyPage();
        }
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }

    void WireButtons()
    {
        Wire(overwriteContinueButton, ShowDifficultyPage);
        Wire(overwriteCancelButton, Close);

        Wire(spaceCadetButton, () => SelectDifficulty(DifficultySettings.DifficultyLevel.SpaceCadet));
        Wire(easyButton, () => SelectDifficulty(DifficultySettings.DifficultyLevel.Easy));
        Wire(normalButton, () => SelectDifficulty(DifficultySettings.DifficultyLevel.Normal));
        Wire(hardButton, () => SelectDifficulty(DifficultySettings.DifficultyLevel.Hard));
        Wire(brutalButton, () => SelectDifficulty(DifficultySettings.DifficultyLevel.Brutal));
        Wire(difficultyNextButton, ShowSquadPage);
        Wire(difficultyBackButton, Close);

        Wire(startButton, OnStartPressed);
        Wire(squadBackButton, ShowDifficultyPage);
    }

    void Wire(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button == null) return;
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(action);
    }

    void ShowPage(GameObject page)
    {
        if (overwritePage != null) overwritePage.SetActive(page == overwritePage);
        if (difficultyPage != null) difficultyPage.SetActive(page == difficultyPage);
        if (squadPage != null) squadPage.SetActive(page == squadPage);
    }

    void ShowDifficultyPage()
    {
        ShowPage(difficultyPage);
        RefreshSelectedDifficulty();
    }

    void SelectDifficulty(DifficultySettings.DifficultyLevel level)
    {
        selectedDifficulty = level;
        RefreshSelectedDifficulty();
    }

    void RefreshSelectedDifficulty()
    {
        if (selectedDifficultyText != null)
            selectedDifficultyText.text = $"Difficulty: {selectedDifficulty}";
    }

    //M31 squad building: one row per slot, starting as the pregens, each with Replace (creation at level 1). A slot can
    //be replaced again; Start finalizes whatever six characters are in the slots. A replaced pregen never reaches the
    //game (D3). Entering the page clears the previous session, so its narrative flags can't unlock creation options
    void ShowSquadPage()
    {
        GameFlowManager.Instance.ResetSession();
        ShowPage(squadPage);
        RebuildSlots();
    }

    void RebuildSlots()
    {
        foreach (var row in spawnedRows)
            Destroy(row.gameObject);
        spawnedRows.Clear();

        if (slotContainer == null || slotRowTemplate == null) return;

        for (int i = 0; i < startingSquad.Count; i++)
        {
            var character = startingSquad[i];
            string species = SpeciesDatabase.Get(character.speciesId)?.displayName ?? character.speciesId;
            string className = ClassDatabase.Get(character.classId)?.displayName ?? character.classId;

            var row = Instantiate(slotRowTemplate, slotContainer);
            row.gameObject.SetActive(true);
            spawnedRows.Add(row);

            if (row.nameLabel != null)
                row.nameLabel.text = $"{character.name}: {species} {className}, level {character.level}";

            int slot = i;
            row.replaceButton.onClick.RemoveAllListeners();
            row.replaceButton.onClick.AddListener(() => ReplaceSlot(slot));
        }
    }

    //A fresh custom character for this slot, created at level 1; names must differ from the other five slots.
    //Cancelling leaves the slot as it was
    void ReplaceSlot(int slot)
    {
        var draft = new CharacterCreationDraft();
        for (int i = 0; i < startingSquad.Count; i++)
            if (i != slot) draft.takenNames.Add(startingSquad[i].name);

        CharacterCreationUIController.Open(draft, 1, "New squad member",
            onCreated: created =>
            {
                startingSquad[slot] = created;
                RebuildSlots();
            },
            onCancelled: RebuildSlots);
    }

    void OnStartPressed()
    {
        Close();
        GameFlowManager.Instance.NewGame(selectedDifficulty, new List<CharacterData>(startingSquad));
    }
}
