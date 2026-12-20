using UnityEngine;

//Status effects that no feat, passive, power or action owns: conditions and shared effects. Modifier sources use these
//IDs so breakdown tooltips can name them (StatusEffectDatabase)
public static class StatusEffectIds
{
    //Conditions
    public const string Stunned = "effect_stunned";
    public const string Shaken = "effect_shaken";
    public const string Sickened = "effect_sickened";
    public const string Slowed = "effect_slowed";
    public const string Fatigued = "effect_fatigued";
    public const string NegativeLevels = "effect_negative_levels";
    public const string AbilityDrain = "effect_ability_drain";
    public const string Diagnosed = "effect_diagnosed";
    public const string CyberneticOverload = "effect_cybernetic_overload";

    //Shared effects that don't know which tier granted them where they're applied
    public const string SignalScramble = "effect_signal_scramble";
    public const string TacticalUplink = "effect_tactical_uplink";

    //Deploy Field effects
    public const string StunPulse = "effect_stun_pulse";
    public const string SensorNet = "effect_sensor_net";

    //M33: conditions shared by several actions and powers (step 19d)
    public const string Dazed = "effect_dazed";                                     //LoseNextActionEffect
    public const string Feinted = "effect_feinted";                                 //FeignedEffect
    public const string FullSpectrum = "effect_full_spectrum";                      //Neural Sync and Full Spectrum Interface
    public const string FastHealingSuppressed = "effect_fast_healing_suppressed";
}