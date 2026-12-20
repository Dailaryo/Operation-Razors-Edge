using System.Collections.Generic;
using UnityEngine;

public class HardenedChassisEffect : StatusEffect
{
    private int resolveBonus;
    private int hpBonus;

    //sourceId: the passive granting this tier (PassiveIds.HardenedChassis1/2), named in breakdown tooltips
    public HardenedChassisEffect(string sourceId, int resolveBonus, int hpBonus)
        : base("HardenedChassis", -1)
    {
        this.sourceId = sourceId;
        this.resolveBonus = resolveBonus;
        this.hpBonus = hpBonus;
        isPersistent = true;
    }

    public override List<StatModifier> GetStatModifiers(Unit unit)
    {
        var mods = new List<StatModifier>
      {
          new StatModifier(StatType.Resolve, resolveBonus, 1f, sourceId,
              StatModifier.BonusType.Equipment)
      };

        if (hpBonus > 0)
            mods.Add(new StatModifier(StatType.MaxHP, hpBonus, 1f, sourceId,
                StatModifier.BonusType.Equipment));

        return mods;
    }

    public override void OnTurnEnd(Unit unit) { }
}