using System.Collections.Generic;
using UnityEngine;

public class SlowedEffect : StatusEffect
{
    public override bool HalvesSpeed => true;

    public SlowedEffect() : base("Slowed", 2) { }

    public override List<StatModifier> GetStatModifiers(Unit unit)
    {
        return new List<StatModifier>
        {
            new StatModifier(StatType.Defense, -2, 1f,
                StatusEffectIds.Slowed, StatModifier.BonusType.Morale)
        };
    }
}
