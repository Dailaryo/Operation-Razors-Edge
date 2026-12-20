using System.Collections.Generic;

//M33 (step 19d): who owns each player-visible status effect, by its internal effectName, and which are harmful. The
//StatusEffect constructor reads this, so every chip and tooltip finds its name and rules through sourceId. Subclasses
//that know better (StatBonusEffect, Thought Shield, Intellect Fortress) set sourceId themselves afterwards.
//ID constants only: effects are built while the databases initialize, so nothing here may look a database up
public static class StatusEffectSources
{
    static readonly Dictionary<string, string> Sources = new Dictionary<string, string>
    {
        //Conditions
        { "Stunned", StatusEffectIds.Stunned },
        { "Shaken", StatusEffectIds.Shaken },
        { "Sickened", StatusEffectIds.Sickened },
        { "Slowed", StatusEffectIds.Slowed },
        { "AbilitySurgeFatigue", StatusEffectIds.Fatigued },
        { "NegativeLevels", StatusEffectIds.NegativeLevels },
        { "Diagnosed", StatusEffectIds.Diagnosed },
        { "SignalScramble", StatusEffectIds.SignalScramble },
        { "StunPulse", StatusEffectIds.StunPulse },
        { "SensorNet", StatusEffectIds.SensorNet },
        { "TacticalUplinkBuff", StatusEffectIds.TacticalUplink },
        { "LoseNextAction", StatusEffectIds.Dazed },
        { "Feigned", StatusEffectIds.Feinted },
        { "FullSpectrum", StatusEffectIds.FullSpectrum },
        { "Fast Healing Suppressed", StatusEffectIds.FastHealingSuppressed },

        //Keyword entries
        { "Disabled", KeywordIds.Disabled },
        { "Dying", KeywordIds.Dying },
        { "Stabilized", KeywordIds.Stable },
        { "DamageReduction", KeywordIds.DamageReduction },
        { "PowerResistance", KeywordIds.PowerResistance },
        { "TowerOfIronWill", KeywordIds.PowerResistance },
        { "Concentration", KeywordIds.Concentration },

        //Actions
        { "AbilitySurge", ActionIds.AbilitySurge },
        { "AcrobaticMovement", ActionIds.AcrobaticMovement },
        { "BulwarkMarker", ActionIds.BastionBulwark },
        { "CMPriorityPatient", ActionIds.CMPriorityPatient },
        { "CascadeBurstDebuff", ActionIds.CascadeBurst },
        { "Command Override", ActionIds.CommandOverrideAction },
        { "Coordinated Fire", ActionIds.CoordinatedFire },
        { "ElectronicShroud", ActionIds.ActivateElectronicShroud },
        { "HighCommandActive", ActionIds.HighCommand },
        { "Overcharge", ActionIds.Overcharge },
        { "Overdrive", ActionIds.OverdriveProtocol },
        { "Power Attack", ActionIds.PowerAttack },
        { "Deadly Aim", ActionIds.DeadlyAim },
        { "SensorLinkBuff", ActionIds.SensorLinkShare },
        { "ShieldProtocol", ActionIds.ShieldProtocol },
        { "WeaponMount", ActionIds.WeaponMount },
        { "Fighting Defensively", ActionIds.FightingDefensively },
        { "Total Defense", ActionIds.TotalDefense },
        { "Defend", ActionIds.DefendFallback },
        { ConcentrationManager.DefensiveManifestingEffectName, ActionIds.ManifestDefensively },

        //Feats and passives (buffs they place on allies)
        { "TacticalRelayBuff", FeatIds.TacticalRelay },
        { "BastionProtectiveAuraBuff", PassiveIds.BastionProtectiveAura },
        { "Suppressive Care", PassiveIds.CMSuppressiveCare },

        //Powers
        { "BrainLocked", PowerIds.BrainLock },
        { "Catapsi", PowerIds.Catapsi },
        { "InflictPain", PowerIds.InflictPain },
        { "IntellectFortress", PowerIds.IntellectFortressI }, //IntellectFortressEffect picks its own tier
        { "MindBlank", PowerIds.MindBlank },
        { "PrimalRegression", PowerIds.PrimalRegression },
        { "Synesthesia", PowerIds.MassSynesthesia },
        { "UnshakableZeal", PowerIds.UnshakableZeal },
        { PowerIds.Burst, PowerIds.Burst },
        { PowerIds.Distract, PowerIds.Distract },
    };

    static readonly HashSet<string> Harmful = new HashSet<string>
    {
        "Stunned", "Shaken", "Sickened", "Slowed", "AbilitySurgeFatigue", "NegativeLevels", "Diagnosed",
        "SignalScramble", "StunPulse", "LoseNextAction", "Feigned", "Fast Healing Suppressed", "Disabled", "Dying",
        "CascadeBurstDebuff", "Coordinated Fire", "BrainLocked", "InflictPain", "PrimalRegression", "Synesthesia",
    };

    //Owner ID for an effect name; null when none is known (passive-only effects, StatBonusEffect sets its own)
    public static string SourceFor(string effectName)
    {
        if (string.IsNullOrEmpty(effectName)) return null;
        if (Sources.TryGetValue(effectName, out var id)) return id;

        if (effectName.EndsWith("_tempHP")) return effectName.Substring(0, effectName.Length - "_tempHP".Length); //TemporaryHitPointsEffect: "<source>_tempHP"
        if (effectName.StartsWith("AbilityDrain_")) return StatusEffectIds.AbilityDrain; //AbilityDrainEffect: "AbilityDrain_<attribute>"
        return null;
    }

    public static bool IsHarmful(string effectName) =>
        !string.IsNullOrEmpty(effectName) && (Harmful.Contains(effectName) || effectName.StartsWith("AbilityDrain_"));
}