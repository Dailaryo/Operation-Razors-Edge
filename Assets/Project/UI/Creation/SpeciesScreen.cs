using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static LevelUpStats;

//M31 creation Species screen: every species available for creation (SpeciesDefinition.IsAvailableForCreation), one button
//each (the level-up Class screen's template pattern). Selecting one sets Draft.speciesId and describes it: description,
//attribute and other modifiers, speed, traits (passives) and bonus feats. Size waits for the sourcebook passes (D15)
public class SpeciesScreen : CreationScreen
{
    [SerializeField] private Transform speciesListContainer;
    [SerializeField] private Button speciesButtonTemplate; //inactive template, cloned once per species

    private readonly List<Button> spawnedButtons = new List<Button>();
    private CharacterCreationUIController session;

    public override CharacterCreationUIController.Screen ScreenId => CharacterCreationUIController.Screen.Species;

    public override void Show(CharacterCreationUIController session)
    {
        this.session = session;
        BuildList();
        Describe(SpeciesDatabase.Get(session.Draft.speciesId));
    }

    void BuildList()
    {
        foreach (var button in spawnedButtons)
            Destroy(button.gameObject);
        spawnedButtons.Clear();

        foreach (var species in SpeciesDatabase.Definitions.Values)
        {
            bool selected = species.speciesId == session.Draft.speciesId;

            //Locked species (narrative unlock) aren't offered; the current selection always stays listed
            if (!species.IsAvailableForCreation && !selected) continue;
            var button = Instantiate(speciesButtonTemplate, speciesListContainer);
            button.gameObject.SetActive(true);
            spawnedButtons.Add(button);

            var label = button.GetComponentInChildren<TMP_Text>();
            if (label != null)
                label.text = selected ? $"<b>{species.displayName}</b>    (selected)" : species.displayName;

            var captured = species;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => Select(captured));
            TooltipTrigger.Attach(button, "def:" + captured.speciesId); //M33
        }
    }

    void Select(SpeciesDefinition species)
    {
        if (species.speciesId != session.Draft.speciesId)
            session.Draft.speciesBonusAttribute = null; //a new species places its own bonus
        session.Draft.speciesId = species.speciesId;
        BuildList();
        Describe(species);
        session.Refresh();
    }

    void Describe(SpeciesDefinition species)
    {
        if (species != null)
            session.ShowDescription(species.displayName, BuildDescription(species), species.speciesId); //M33: ID so the pane shows its flavor
    }

    //Also used by the creation Summary (Step 10)
    public static string BuildDescription(SpeciesDefinition species)
    {
        var sb = new StringBuilder();
        //M33: the species rules text is a short summary for tooltips; this pane builds the full mechanics below (step 19)

        var attributes = new List<string>();
        var other = new List<string>();
        foreach (var mod in species.statBonuses)
        {
            string text = $"{StatName(mod.stat)} {Signed(mod.flatBonus)}";
            if (mod.stat <= StatType.Presence) attributes.Add(text); //the six core attributes come first in StatType
            else other.Add(text);
        }

        int flexible = species.flexibleAttributeBonus;
        if (flexible > 0)
            attributes.Add($"{Signed(flexible)} to one attribute of your choice (placed on the Attributes screen)");
        sb.AppendLine("Attribute modifiers: " + (attributes.Count > 0 ? string.Join(", ", attributes) : "none"));
        if (other.Count > 0)
            sb.AppendLine("Other modifiers: " + string.Join(", ", other));

        //Speed can come from the species's build hook (Radix), so read it from a throwaway character
        var probe = new CharacterData("species_probe", "", 0) { speciesId = species.speciesId };
        species.Apply(probe);
        sb.AppendLine($"Speed: {probe.moveSpeed}");

        if (species.passiveIds.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine("Traits:");
            foreach (var id in species.passiveIds)
            {
                var passive = PassiveDatabase.Get(id);
                string desc = string.IsNullOrWhiteSpace(passive?.rulesText) ? "Description pending" : passive.rulesText;
                sb.AppendLine($"    {passive?.displayName ?? id}: {desc}");
            }
        }

        var feats = new List<string>();
        foreach (var id in species.bonusFeatIds)
            feats.Add(FeatDatabase.Get(id)?.displayName ?? id);

        sb.AppendLine();
        sb.AppendLine("Bonus feats: " + (feats.Count > 0 ? string.Join(", ", feats) : "none"));

        return sb.ToString();
    }

    //"NaturalArmor" -> "Natural Armor"
    static string StatName(StatType stat)
    {
        return Regex.Replace(stat.ToString(), "(?<!^)([A-Z])", " $1");
    }
}
