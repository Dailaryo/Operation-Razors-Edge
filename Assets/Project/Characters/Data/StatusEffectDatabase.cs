using System.Collections.Generic;
using UnityEngine;

public static class StatusEffectDatabase
{
    public static Dictionary<string, StatusEffectDefinition> Definitions =
        new Dictionary<string, StatusEffectDefinition>()
        {
            { StatusEffectIds.Stunned, new StatusEffectDefinition(StatusEffectIds.Stunned, "Stunned",
                "Can't act, loses its AGI bonus to Defense and takes −2 Defense.") },
            { StatusEffectIds.Shaken, new StatusEffectDefinition(StatusEffectIds.Shaken, "Shaken",
                "−2 on attack rolls and Response saves.") },
            { StatusEffectIds.Sickened, new StatusEffectDefinition(StatusEffectIds.Sickened, "Sickened",
                "−2 on attack rolls and all saves.") },
            { StatusEffectIds.Slowed, new StatusEffectDefinition(StatusEffectIds.Slowed, "Slowed",
                "Half speed and −2 Defense.") },
            { StatusEffectIds.Fatigued, new StatusEffectDefinition(StatusEffectIds.Fatigued, "Fatigued",
                "−2 base attack bonus and −2 on all saves. Follows Ability Surge for as long as the surge lasted.") },
            { StatusEffectIds.NegativeLevels, new StatusEffectDefinition(StatusEffectIds.NegativeLevels, "Negative levels",
                "Each level: −1 on attacks, saves and skills, −1 manifester level, −5 max HP and the loss of one highest-level power. Death if they reach your level. Lasts until you return to the Hub.") },
            { StatusEffectIds.AbilityDrain, new StatusEffectDefinition(StatusEffectIds.AbilityDrain, "Ability drain",
                "A penalty to one attribute until you return to the Hub. Drains on the same attribute stack.") },
            { StatusEffectIds.Diagnosed, new StatusEffectDefinition(StatusEffectIds.Diagnosed, "Diagnosed",
                "−1 Defense. Some abilities, such as Coordinated Fire, need a Diagnosed target.") },
            { StatusEffectIds.CyberneticOverload, new StatusEffectDefinition(StatusEffectIds.CyberneticOverload, "Cybernetic overload",
                "−2 on Resolve and Response saves for each implant over your cybernetic capacity.") },
            { StatusEffectIds.SignalScramble, new StatusEffectDefinition(StatusEffectIds.SignalScramble, "Signal Scramble",
                "−1 on attack rolls (−2 from the upgraded passive).") },
            { StatusEffectIds.TacticalUplink, new StatusEffectDefinition(StatusEffectIds.TacticalUplink, "Tactical Uplink",
                "+1 equipment bonus on attack rolls near a Technosavant's uplink (+2 from the upgraded passive).") },
            { StatusEffectIds.StunPulse, new StatusEffectDefinition(StatusEffectIds.StunPulse, "Stun Pulse",
                "−1 on attack rolls.") },
            { StatusEffectIds.SensorNet, new StatusEffectDefinition(StatusEffectIds.SensorNet, "Sensor Net",
                "+1 on Perception checks.") },

            //M33: shared conditions (step 19d)
            { StatusEffectIds.Dazed, new StatusEffectDefinition(StatusEffectIds.Dazed, "Dazed",
                "Loses its next action.") },
            { StatusEffectIds.Feinted, new StatusEffectDefinition(StatusEffectIds.Feinted, "Feinted",
                "Loses its AGI bonus to Defense.") },
            { StatusEffectIds.FullSpectrum, new StatusEffectDefinition(StatusEffectIds.FullSpectrum, "Full Spectrum",
                "+1 morale bonus on attack rolls and all saves (doubled under High Command).") },
            { StatusEffectIds.FastHealingSuppressed, new StatusEffectDefinition(StatusEffectIds.FastHealingSuppressed, "Fast healing suppressed",
                "Fast healing doesn't work.") },
        };

    public static StatusEffectDefinition Get(string id)
    {
        if (Definitions.TryGetValue(id, out StatusEffectDefinition effect)) return effect;

        Debug.LogWarning($"[StatusEffectDatabase] Status effect not found: {id}");
        return null;
    }
}