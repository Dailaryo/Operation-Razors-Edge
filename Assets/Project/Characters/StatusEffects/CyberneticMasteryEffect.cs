using UnityEngine;
using System.Collections.Generic;

public class CyberneticMasteryEffect : StatusEffect, IResourceMaxBonus
{
    private const int MaxBonus = 2;

    //M33 breakdowns: the +2 this adds to the Cybernetic Power maximum
    public string ResourceMaxBonusId => ResourceIds.CyberneticPower;
    public int ResourceMaxBonus => MaxBonus;
    public string ResourceMaxBonusSource => FeatIds.CyberneticMastery;

    public CyberneticMasteryEffect() : base("CyberneticMastery", -1)
    {
        isPersistent = true;
    }

    public override void OnApply(Unit unit)
    {
        base.OnApply(unit);
        var pool = unit.GetResource(ResourceIds.CyberneticPower);
        if (pool != null)
            pool.max += MaxBonus;
    }

    public override void OnExpire(Unit unit)
    {
        var pool = unit.GetResource(ResourceIds.CyberneticPower);
        if (pool != null)
            pool.max = System.Math.Max(0, pool.max - MaxBonus);
    }

    public override List<StatModifier> GetStatModifiers(Unit unit)
        => new List<StatModifier>();

    public override void OnTurnEnd(Unit unit) { }
}