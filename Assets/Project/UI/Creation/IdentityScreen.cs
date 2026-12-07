using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

//M31 creation Identity screen: the character's name (required, unique in the squad; CharacterCreationDraft.IsNameValid)
//and portrait (one of PortraitMapping.customPortraits; defaults to the first)
public class IdentityScreen : CreationScreen
{
    [SerializeField] private TMP_InputField nameInput;

    [Header("Portrait")]
    [SerializeField] private PortraitMapping portraitMapping;
    [SerializeField] private Transform portraitGrid;   //Grid Layout Group parent
    [SerializeField] private Button portraitTemplate;  //Inactive child of portraitGrid: root Image is the selection frame,
                                                       //child "Picture" Image shows the portrait (the Button's target graphic)

    private static readonly Color SelectedFrame = new Color(1f, 0.8f, 0.2f, 1f);
    private static readonly Color UnselectedFrame = new Color(1f, 1f, 1f, 0f);

    private readonly Dictionary<string, Button> portraitButtons = new Dictionary<string, Button>();
    private CharacterCreationUIController session;

    public override CharacterCreationUIController.Screen ScreenId => CharacterCreationUIController.Screen.Identity;

    public override void Show(CharacterCreationUIController session)
    {
        this.session = session;

        if (nameInput != null)
        {
            nameInput.onValueChanged.RemoveAllListeners();
            nameInput.SetTextWithoutNotify(session.Draft.name);
            nameInput.onValueChanged.AddListener(OnNameChanged);
        }

        //A new draft has no portrait yet: take the first custom one
        if (string.IsNullOrEmpty(session.Draft.portraitId) && portraitMapping != null)
            session.Draft.portraitId = portraitMapping.FirstCustomPortraitId;

        BuildPortraits();

        session.ShowDescription("Identity", "Name: required, and unique in the squad.\nPortrait: click one to choose it.");
    }

    void OnNameChanged(string text)
    {
        session.Draft.name = text.Trim();
        session.Refresh(); //the header shows the name
    }

    //One button per custom portrait, rebuilt each time the screen is shown
    void BuildPortraits()
    {
        foreach (var button in portraitButtons.Values)
            if (button != null) Destroy(button.gameObject);
        portraitButtons.Clear();

        if (portraitMapping == null || portraitGrid == null || portraitTemplate == null)
        {
            Debug.LogWarning("[IdentityScreen] Portrait picker is missing its mapping, grid or template.");
            return;
        }

        portraitTemplate.gameObject.SetActive(false);

        foreach (var entry in portraitMapping.customPortraits)
        {
            if (entry == null || entry.sprite == null || string.IsNullOrEmpty(entry.id)) continue;
            if (portraitButtons.ContainsKey(entry.id))
            {
                Debug.LogWarning($"[IdentityScreen] Duplicate custom portrait id '{entry.id}' skipped.");
                continue;
            }

            Button button = Instantiate(portraitTemplate, portraitGrid);
            button.gameObject.name = "Portrait_" + entry.id;
            button.gameObject.SetActive(true);

            Transform picture = button.transform.Find("Picture");
            Image pictureImage = picture != null ? picture.GetComponent<Image>() : null;
            if (pictureImage != null)
                pictureImage.sprite = entry.sprite;

            string id = entry.id;
            button.onClick.AddListener(() => OnPortraitChosen(id));
            portraitButtons.Add(id, button);
        }

        if (portraitButtons.Count == 0)
            Debug.LogWarning("[IdentityScreen] No custom portraits in the mapping; the character will show the fallback.");

        RefreshPortraitSelection();
    }

    void OnPortraitChosen(string id)
    {
        session.Draft.portraitId = id;
        Debug.Log($"[IdentityScreen] Portrait chosen: {id}");
        RefreshPortraitSelection();
    }

    //The chosen portrait's frame is lit; the rest are clear
    void RefreshPortraitSelection()
    {
        foreach (var pair in portraitButtons)
        {
            Image frame = pair.Value.GetComponent<Image>();
            if (frame != null)
                frame.color = pair.Key == session.Draft.portraitId ? SelectedFrame : UnselectedFrame;
        }
    }

    public override bool CanContinue(CharacterCreationUIController session, out string reason)
    {
        return session.Draft.IsNameValid(out reason);
    }
}