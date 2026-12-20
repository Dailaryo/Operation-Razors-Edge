using UnityEngine;
using System.Collections.Generic;

public class ShieldProtocolEffect : StatusEffect
{
    public ShieldProtocolEffect() : base("ShieldProtocol", 1) { }

    public override List<StatModifier> GetStatModifiers(Unit unit)
    {
        return new List<StatModifier>
        {
            new StatModifier(StatType.Response,   2, 1f, ActionIds.ShieldProtocol, StatModifier.BonusType.Equipment),
            new StatModifier(StatType.Resolve, 2, 1f, ActionIds.ShieldProtocol, StatModifier.BonusType.Equipment),
            new StatModifier(StatType.Focus, 2, 1f, ActionIds.ShieldProtocol, StatModifier.BonusType.Equipment),
        };
    }

    public override void OnTurnEnd(Unit unit)
    {
        base.OnTurnEnd(unit);
    }
}