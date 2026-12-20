using UnityEngine;
using System.Collections.Generic;

public class ItemDefinition
{
    public enum ArmorWeightClass
    {
        None,
        Light,
        Medium,
        Heavy,
        Powered
    }

    //Identity
    public string itemId;
    public string displayName;
    public string rulesText;
    public string flavorText; //M33: optional flavor, shown under the rules text in a different style

    //Classification
    public ItemType itemType;
    public EquipmentSlot slot;
    public int techTier;
    public TechCategory techCategory;
    public ArmorWeightClass armorWeightClass;

    //Metadata
    public float weight;
    public int baseValue;
    public int modSlotCount;

    //Stat contributions
    public List<StatModifier> statModifiers;

    //Behavior
    public IActionSource actionSource;
    public IEffectSource effectSource;

    //Weapon data: only meaningful when itemType == ItemType.Weapon
    public WeaponTag weaponTag;
    public int damageDiceCount; //number of dice (2)d6
    public int damageDiceSides; //sides per die 2d(6)
    public int damageBonus;  //flat bonus added after rolling

    //Power points this item stores (Power Crystal). The current charge lives on ItemInstance.charges
    public int storedPowerPoints;

    public string TierLabel => TechTierProfile.GetDiegeticLabel(techCategory, techTier);

    //Constructor
    public ItemDefinition(
        string itemId,
        string displayName,
        string rulesText,
        ItemType itemType,
        EquipmentSlot slot,
        int techTier = 6,
        TechCategory techCategory = TechCategory.Weapons,
        float weight = 0f,
        int baseValue = 0,
        int modSlotCount = 0,
        List<StatModifier> statModifiers = null,
        IActionSource actionSource = null,
        IEffectSource effectSource = null,
        WeaponTag weaponTag = WeaponTag.Unarmed,
        int damageDiceCount = 1,
        int damageDiceSides = 4,
        int damageBonus =0,
        ArmorWeightClass armorWeightClass = ArmorWeightClass.None
    )
    {
        this.itemId = itemId;
        this.displayName = displayName;
        this.rulesText = rulesText;
        this.itemType = itemType;
        this.slot = slot;
        this.techTier = techTier;
        this.techCategory = techCategory;
        this.weight = weight;
        this.baseValue = baseValue;
        this.modSlotCount = modSlotCount;
        this.statModifiers = statModifiers ?? new List<StatModifier>();
        this.actionSource = actionSource;
        this.effectSource = effectSource;
        this.weaponTag = weaponTag;
        this.damageDiceCount = damageDiceCount;
        this.damageDiceSides = damageDiceSides;
        this.damageBonus = damageBonus;
        this.armorWeightClass = armorWeightClass;
    }
}