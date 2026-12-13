using UnityEngine;
using System.Collections.Generic;

public class ApotheosisEffect : StatusEffect
{
    private string sourceName;
    private string resourceId; //M32: the class pool the +2 maximum goes to (null = none)

    public ApotheosisEffect(string sourceName, string resourceId) : base("Apotheosis", -1)
    {
        this.sourceName = sourceName;
        this.resourceId = resourceId;
        isPersistent = true;
        instancedPassive = true;
    }

    public override void OnApply(Unit unit)
    {
        base.OnApply(unit);
        var pool = unit.GetResource(resourceId);
        if (pool != null)
            pool.max += 2;
    }

    public override void OnExpire(Unit unit)
    {
        var pool = unit.GetResource(resourceId);
        if (pool != null)
            pool.max = Mathf.Max(0, pool.max - 2);
    }

    public override List<StatModifier> GetStatModifiers(Unit unit)
        => new List<StatModifier>();

    public override void OnTurnEnd(Unit unit) { }
}