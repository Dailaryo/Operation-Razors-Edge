using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Text;

public class UnitLabel : MonoBehaviour
{
    public TMP_Text nameText;
    public TMP_Text hpText;

    [Header("Status effect chips (M33)")]
    public Transform effectChipContainer; //Grid the chips are laid out in
    public GameObject effectChipPrefab;   //Image with a TMP child; a TooltipTrigger is added if it has none
    public Color harmfulChipColor = new Color(0.70f, 0.23f, 0.23f);
    public Color beneficialChipColor = new Color(0.18f, 0.49f, 0.31f);

    private Unit unit;
    private string chipKey; //What the chips last showed; they rebuild only when this changes

    public Color allyColor = Color.green;
    public Color enemyColor = Color.red;

    public void Initialize(Unit u)
    {
        unit = u;

        nameText.text = unit.unitName;
        UpdateHP();
        //World-space canvas: hovering chips needs an event camera
        var canvas = GetComponent<Canvas>();
        if (canvas != null && canvas.worldCamera == null) canvas.worldCamera = Camera.main;

        if (unit.isEnemy)
        {
            nameText.color = enemyColor;

            //M33: hovering an enemy's name opens its description (name, rules, flavor)
            if (!string.IsNullOrEmpty(unit.enemyId))
            {
                nameText.raycastTarget = true;
                TooltipTrigger.Attach(nameText, "def:" + unit.enemyId, unit);
            }
        }
        else
        {
            nameText.color = allyColor;
        }

        unit.OnHealthChanged += HandleHealthChanged;
        unit.OnDeath += HandleDeath;
    }

    void HandleHealthChanged(Unit u)
    {
        UpdateHP();
    }

    void UpdateHP()
    {
        hpText.text = $"HP: {unit.currentHP}";
    }

    void HandleDeath(Unit u)
    {
        Destroy(gameObject);
    }

    void OnDestroy()
    {
        if (unit != null)
        {
            unit.OnHealthChanged -= HandleHealthChanged;
            unit.OnDeath -= HandleDeath;
        }
    }

    //Effects are applied, tick down and expire without an event, so the chips check each frame and rebuild only when
    //what they show changes
    void LateUpdate()
    {
        if (unit == null || effectChipContainer == null || effectChipPrefab == null) return;

        string key = ChipKey();
        if (key == chipKey) return;

        chipKey = key;
        RebuildChips();
    }

    string ChipKey()
    {
        var key = new StringBuilder();
        foreach (var effect in unit.activeEffects)
            if (!effect.isPassive) key.Append(effect.effectName).Append(ChipDuration(effect)).Append('|');
        return key.ToString();
    }

    void RebuildChips()
    {
        //Inactive first so the grid lays out only the new chips this frame (Destroy finishes at the end of it)
        foreach (Transform child in effectChipContainer)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }

        foreach (var effect in unit.activeEffects)
        {
            if (effect.isPassive) continue; //feats and passives aren't conditions

            var chip = Instantiate(effectChipPrefab, effectChipContainer);

            var image = chip.GetComponent<Image>();
            if (image != null) image.color = effect.isHarmful ? harmfulChipColor : beneficialChipColor;

            var tag = chip.GetComponentInChildren<TMP_Text>();
            if (tag != null) tag.text = Abbreviate(effect.DisplayName) + ChipDuration(effect);

            var trigger = chip.GetComponent<TooltipTrigger>();
            if (trigger == null) trigger = chip.AddComponent<TooltipTrigger>();
            trigger.SetRequest("effect:" + effect.effectName, effect);
        }
    }

    //Remaining rounds after the tag ("STU 1"), "C" while held by concentration, nothing for persistent effects
    static string ChipDuration(StatusEffect effect)
    {
        if (effect.maintainerCount > 0) return " C";
        if (effect.isPersistent || effect.lastsUntilHub || effect.duration <= 0) return "";
        return " " + effect.duration;
    }

    //Several words: their initials, up to three ("Full Spectrum" -> FS). One word: its first three letters (STU)
    static string Abbreviate(string name)
    {
        var words = name.Split(new[] { ' ', '-' }, System.StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 0) return "?";
        if (words.Length == 1) return words[0].Substring(0, Mathf.Min(3, words[0].Length)).ToUpperInvariant();

        var initials = new StringBuilder();
        foreach (var word in words)
            if (initials.Length < 3) initials.Append(char.ToUpperInvariant(word[0]));
        return initials.ToString();
    }
}
