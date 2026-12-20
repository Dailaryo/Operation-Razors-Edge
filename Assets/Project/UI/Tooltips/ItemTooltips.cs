using UnityEngine;
using System.Collections.Generic;
using System.Text;

//Item tooltips (M33 3.5, D10): "item:<definitionId>". Context (optional): the instance (charges, mods, owner) and the
//character it would be equipped on, so the tooltip compares it with what that character has in the slot
//(ItemComparisonUtility). With no context, the definition alone shows (a merchant list). Only the Power Crystal
//exists until Milestone 34 adds debug weapons and armor
public static class ItemTooltips
{
    public class Context
    {
        public ItemInstance instance;
        public CharacterData compareWith; //null = no comparison (loot, storage)

        public Context(ItemInstance instance, CharacterData compareWith = null)
        {
            this.instance = instance;
            this.compareWith = compareWith;
        }
    }

    public static TooltipContent Provide(TooltipRequest request)
    {
        var context = request.context as Context;
        var instance = context?.instance;
        string id = instance != null ? instance.definitionId : request.Argument;
        if (!ItemDatabase.Definitions.TryGetValue(id, out var item)) return null;

        string title = !string.IsNullOrEmpty(instance?.customDisplayName) ? instance.customDisplayName : item.displayName;
        return TooltipLayouts.Description(title, Tags(item), Body(item, instance, context?.compareWith), item.flavorText);
    }

    //"Weapon · MainHand · <tier> · 1d4 Unarmed · Weight 2 · 150 credits"
    static string Tags(ItemDefinition item)
    {
        var parts = new List<string> { item.itemType.ToString(), item.slot.ToString(), item.TierLabel };

        if (item.itemType == ItemType.Weapon)
            parts.Add($"{DamageText(item)} {item.weaponTag}");
        if (item.armorWeightClass != ItemDefinition.ArmorWeightClass.None)
            parts.Add($"{item.armorWeightClass} armor");

        parts.Add($"Weight {item.weight:0.#}");
        parts.Add($"{item.baseValue} credits");
        return string.Join(" · ", parts);
    }

    static string Body(ItemDefinition item, ItemInstance instance, CharacterData compareWith)
    {
        var body = new StringBuilder();
        body.Append(string.IsNullOrEmpty(item.rulesText)
            ? $"<color={TooltipLayouts.MutedColor}>Description pending</color>"
            : item.rulesText);

        foreach (var mod in item.statModifiers)
            body.Append($"\n{Signed(mod.flatBonus)} {mod.stat} ({mod.bonusType})");

        if (item.storedPowerPoints > 0 && instance != null)
            body.Append($"\nStored power points: {instance.charges}/{item.storedPowerPoints}");

        if (instance?.installedModIds != null)
            foreach (var modId in instance.installedModIds)
                body.Append($"\nMod: [[{modId}]]");

        if (!string.IsNullOrEmpty(instance?.ownerCharacterId))
            body.Append("\nBound: only its owner can equip it");

        string comparison = Comparison(item, instance, compareWith);
        if (comparison != null) body.Append("\n\n" + comparison);

        return DefinitionLinks.Apply(body.ToString());
    }

    //Against what the character has in the item's slot; nothing when it's this item. Weapons also compare average
    //damage (unarmed 1d4 when the slot is empty)
    static string Comparison(ItemDefinition item, ItemInstance instance, CharacterData character)
    {
        if (character == null) return null;

        var equippedInstance = character.HasItemEquipped(item.slot) ? character.GetEquippedItem(item.slot) : null;
        if (equippedInstance != null && equippedInstance == instance) return null;

        var equipped = equippedInstance != null ? ItemDatabase.Get(equippedInstance.definitionId) : null;
        var lines = new List<string>();

        foreach (var kvp in ItemComparisonUtility.Compare(equipped, item).statDeltas)
            if (kvp.Value != 0) lines.Add($"{Signed(kvp.Value)} {kvp.Key}");

        if (item.itemType == ItemType.Weapon)
        {
            float current = equipped != null && equipped.itemType == ItemType.Weapon ? AverageDamage(equipped) : 2.5f;
            float delta = AverageDamage(item) - current;
            if (delta != 0f) lines.Add($"{(delta > 0 ? "+" : "")}{delta:0.#} average damage");
        }

        string header = equipped != null
            ? $"Compared with {equipped.displayName} for {character.name}:"
            : $"{character.name}'s {item.slot} slot is empty:";
        return lines.Count > 0 ? header + "\n" + string.Join("\n", lines) : header + " no changes";
    }

    static string DamageText(ItemDefinition item) =>
        $"{item.damageDiceCount}d{item.damageDiceSides}" + (item.damageBonus != 0 ? Signed(item.damageBonus) : "");

    static float AverageDamage(ItemDefinition weapon) =>
        weapon.damageDiceCount * (weapon.damageDiceSides + 1) / 2f + weapon.damageBonus;

    static string Signed(int value) => value >= 0 ? $"+{value}" : value.ToString();
}