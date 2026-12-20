using System.Collections.Generic;
using UnityEngine;

public class AbilitySurgeFatigueEffect : StatusEffect
{
    public AbilitySurgeFatigueEffect(int duration) : base("AbilitySurgeFatigue", duration) { }

    public override List<StatModifier> GetStatModifiers(Unit unit)
    {
        return new List<StatModifier>
        {
            new StatModifier(StatType.BaseAttackBonus, -2, 1f, StatusEffectIds.Fatigued, StatModifier.BonusType.Untyped),
            new StatModifier(StatType.Resolve,       -2, 1f, StatusEffectIds.Fatigued, StatModifier.BonusType.Untyped),
            new StatModifier(StatType.Response,         -2, 1f, StatusEffectIds.Fatigued, StatModifier.BonusType.Untyped),
            new StatModifier(StatType.Focus,       -2, 1f, StatusEffectIds.Fatigued, StatModifier.BonusType.Untyped),
        };
    }
}
