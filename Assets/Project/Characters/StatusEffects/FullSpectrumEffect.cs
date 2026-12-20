using System.Collections.Generic;

public class FullSpectrumEffect : StatusEffect
{
    private int saveBonus;

    public FullSpectrumEffect(int saveBonus = 0) : base("FullSpectrum", 1)
    {
        this.saveBonus = saveBonus;
    }

    public override List<StatModifier> GetStatModifiers(Unit unit)
    {
        int multiplier = unit.activeEffects.Exists(e => e is HighCommandActiveEffect) ? 2 : 1;
        int baseSaveBonus = saveBonus * multiplier;

        var mods = new List<StatModifier>
        {
            new StatModifier(StatType.Accuracy,  multiplier, 1f, ActionIds.FullSpectrumInterface, StatModifier.BonusType.Morale),
            new StatModifier(StatType.Response,   multiplier, 1f, ActionIds.FullSpectrumInterface, StatModifier.BonusType.Morale),
            new StatModifier(StatType.Resolve, multiplier, 1f, ActionIds.FullSpectrumInterface, StatModifier.BonusType.Morale),
            new StatModifier(StatType.Focus, multiplier, 1f, ActionIds.FullSpectrumInterface, StatModifier.BonusType.Morale),
        };

        if (saveBonus > 0)
        {
            mods.Add(new StatModifier(StatType.Response, baseSaveBonus, 1f, PassiveIds.DistributedProcessing, StatModifier.BonusType.Morale));
            mods.Add(new StatModifier(StatType.Resolve, baseSaveBonus, 1f, PassiveIds.DistributedProcessing, StatModifier.BonusType.Morale));
            mods.Add(new StatModifier(StatType.Focus, baseSaveBonus, 1f, PassiveIds.DistributedProcessing, StatModifier.BonusType.Morale));
        }

        return mods;
    }

    public override void OnTurnEnd(Unit unit)
    {
        base.OnTurnEnd(unit);
    }
}