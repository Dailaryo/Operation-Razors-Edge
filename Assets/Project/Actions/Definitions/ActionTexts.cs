using System.Collections.Generic;
using UnityEngine;

//M33 placeholder rules text for actions (step 19b, D5): one line each until the sourcebook passes replace them.
//ActionDatabase copies these onto its definitions once. Tokens ({dc}, {uses}, {bonusdamage}) are filled live by
//RulesText. "(Not implemented yet.)" marks actions whose effect is still a stub
public static class ActionTexts
{
    public static readonly Dictionary<string, string> Rules = new Dictionary<string, string>
    {
        //Basic actions
        { ActionIds.MeleeAttack, "Attack an adjacent enemy with your melee attack bonus. On a hit, deal weapon damage plus your melee damage bonus." },
        { ActionIds.RangedAttack, $"Attack an enemy at range with your ranged attack bonus. Adjacent enemies get [[{KeywordIds.AttackOfOpportunity}|attacks of opportunity]]." },
        { ActionIds.Move, $"Move up to your speed. Leaving a tile an enemy threatens provokes an [[{KeywordIds.AttackOfOpportunity}|attack of opportunity]]." },
        { ActionIds.FightingDefensively, $"Until the end of the round, gain a +2 dodge bonus to [[{KeywordIds.Defense}]] and take −4 on attack rolls." },
        { ActionIds.PowerAttack, "Until the end of the round, take a penalty on melee attack rolls and deal twice that much extra melee damage. The penalty is 1, plus 1 for every 4 points of base attack bonus." },
        { ActionIds.DeadlyAim, "Until the end of the round, take a penalty on ranged attack rolls and deal twice that much extra ranged damage. The penalty is 1, plus 1 for every 4 points of base attack bonus." },
        { ActionIds.MaximizePower, $"For +6 [[{KeywordIds.PowerPoints}|power points]], the next power you plan rolls the maximum on every damage or healing die." },
        { ActionIds.ManifestDefensively, $"This round, manifesting a power while threatened calls for a [[{KeywordIds.Concentration}|concentration]] check (DC 15 + 2 × power level) instead of provoking." },
        { ActionIds.TotalDefense, $"Gain a +4 dodge bonus to [[{KeywordIds.Defense}]] until the end of the round. Takes your whole round: no attacks and no movement." },
        { ActionIds.DefendFallback, $"Gain a +2 dodge bonus to [[{KeywordIds.Defense}]] until the end of the round." },
        { ActionIds.Feint, $"[[skill:Bluff]] against the target's [[skill:SenseMotive]]. On a success, the target loses its AGI bonus to [[{KeywordIds.Defense}]] for 1 round." },
        { ActionIds.AcrobaticMovement, $"[[skill:Acrobatics]] check (DC {{dc}}). On a success, your movement this round doesn't provoke [[{KeywordIds.AttackOfOpportunity}|attacks of opportunity]]." },
        { ActionIds.Demoralize, $"[[skill:Intimidate]] against the target's [[{KeywordIds.Focus}]] save. On a success, the target is [[{StatusEffectIds.Shaken}]]." },
        { ActionIds.UseConsumable, "Use an item from one of your consumable slots. The item is used up." },
        { ActionIds.BreakWindow, "Smash an adjacent window." },
        { ActionIds.TreatInjury, $"[[skill:TreatInjury]] check (DC 15) on an adjacent [[{KeywordIds.Dying}|dying]] ally. On a success, the ally [[{KeywordIds.Stable}|stabilizes]]." },
        { ActionIds.Hide, $"[[skill:Stealth]] check against the enemies around you to slip back out of sight." },

        //Technosavant
        { ActionIds.PowerSurge, "Restore 2 Cybernetic Power." },
        { ActionIds.Overcharge, "Add your COG modifier to attack rolls until the end of the round." },
        { ActionIds.DiagnoseWeakness, $"The target is [[{StatusEffectIds.Diagnosed}]]: −1 [[{KeywordIds.Defense}]] for 2 rounds. [[{StatusEffectIds.SignalScramble}]] adds an attack penalty; Relay Network also diagnoses enemies within 3 tiles of the target." },
        { ActionIds.DeployField, $"Place a field 2 tiles in radius for 2 rounds. Units inside get [[{StatusEffectIds.StunPulse}]] (−1 on attack rolls) and [[{StatusEffectIds.SensorNet}]] (+1 [[skill:Perception]])." },
        { ActionIds.SystemOverride, $"[[skill:ComputerUse]] against the target's [[{KeywordIds.Focus}]] save. On a success, the target loses its next action." },
        { ActionIds.EmergencyPatch, "Heal yourself or an ally for 1d6 + your COG modifier." },
        { ActionIds.FullSpectrumInterface, "You and allies within 6 tiles gain a +1 morale bonus on attack rolls and all saves for 1 round." },
        { ActionIds.CommandOverrideAction, $"Once per combat, an ally gains a bonus [[{KeywordIds.StandardAction}|standard action]] next round." },
        { ActionIds.WeaponMount, "Gain a +1 equipment bonus on attack rolls for 3 rounds." },
        { ActionIds.OverdriveProtocol, "Once per combat, make a second ranged attack this round." },
        { ActionIds.ArmamentBurst, "Every enemy within 3 tiles takes 1d8 − 2 damage (minimum 1). No attack roll." },
        { ActionIds.TerminalForce, "Make up to three ranged attacks against one target, each dealing 1d8. Each hit adds 1d6 to the hits after it. Can't be used again for 3 rounds." },
        { ActionIds.RemoteInterface, "Use a device from a distance. (Not implemented yet.)" },
        { ActionIds.NeuralIntrusion, $"[[skill:ComputerUse]] against the target's [[{KeywordIds.Focus}]] save. On a success, the target loses its next action." },
        { ActionIds.CascadeBurst, $"Enemies within 4 tiles make a [[{KeywordIds.Focus}]] save (DC {{dc}}) or take −1 on attack rolls and all saves for 1 round." },
        { ActionIds.GridCollapse, $"The 3 nearest enemies within 8 tiles make a [[{KeywordIds.Focus}]] save (DC {{dc}}) or lose their next action and become [[{StatusEffectIds.Diagnosed}]]." },
        { ActionIds.NeuralSync, "You and allies within 6 tiles gain a +1 morale bonus on attack rolls and all saves for 1 round." },
        { ActionIds.CoordinatedFire, $"Mark a [[{StatusEffectIds.Diagnosed}]] enemy. The next attack against it by one of your allies gets +2 to hit and, on a hit, +1d6 damage." },
        { ActionIds.ShieldProtocol, "You or an ally gains a +2 equipment bonus on all saves for 1 round." },
        { ActionIds.HighCommand, $"Once per combat, trigger [[{ActionIds.NeuralSync}|Neural Sync]] for free and double its bonuses this round." },
        { ActionIds.ActivateElectronicShroud, "Once per combat, become untargetable by ranged attacks for 1 round." },
        { ActionIds.SensorLinkShare, $"Adjacent allies use your [[skill:Perception]] result." },

        //Helix Warrior
        { ActionIds.HelixAdrenalineSurge, "Once per combat, gain +4 Power for 3 rounds (4 rounds with the enhanced mutation)." },
        { ActionIds.HelixAdrenalFrenzy, "Once per combat, gain +6 Power and +1 on attack rolls for 4 rounds (+8, +2 and 5 rounds with the greater mutation)." },
        { ActionIds.BrutalStrike, "A melee attack with +{bonusdamage} damage. Only after moving at least 2 tiles this round." },
        { ActionIds.Cleave, $"A melee attack. On a hit, make one extra attack against another enemy next to the first target. You take −2 [[{KeywordIds.Defense}]] until the end of your next round." },
        { ActionIds.KnockoutPunch, $"An unarmed attack declared before the roll. On a hit, the target makes a [[{KeywordIds.Resolve}]] save (DC 10 + ½ character level + INS modifier) or is [[{StatusEffectIds.Stunned}]] for 1 round. {{uses}} per combat; a miss uses it up." },
        { ActionIds.HelixFrenziedStrike, $"Make one melee attack against every adjacent enemy. You take −2 [[{KeywordIds.Defense}]] until the end of your next round." },
        { ActionIds.HelixBerserkApotheosis, "Once per combat, gain +4 melee damage and +2 on attack rolls for the rest of the combat." },
        { ActionIds.HelixApexMutationBerserker, "Once per combat, gain +6 melee damage and +3 on attack rolls for the rest of the combat." },
        { ActionIds.HelixPredatoryLeap, "Leap at an enemy 2 to 6 tiles away and make a melee attack." },
        { ActionIds.HelixMarkPrey, $"Mark an enemy within 8 tiles as your prey. It's [[{StatusEffectIds.Diagnosed}]] (−1 [[{KeywordIds.Defense}]]) for 2 rounds." },
        { ActionIds.HelixShadowstep, "Move up to 4 tiles. Can't be used again for 2 rounds." },
        { ActionIds.HelixPredatorApotheosis, "Once per combat, gain +4 on attack rolls and +4 melee damage for the rest of the combat." },
        { ActionIds.HelixApexMutationApex, "Once per combat, gain +5 on attack rolls and +2 speed for the rest of the combat." },
        { ActionIds.HelixIronApotheosis, "Once per combat, gain DR 6/— and +3 natural armor for the rest of the combat." },
        { ActionIds.HelixApexMutationIron, "Once per combat, gain DR 8/— and +4 natural armor for the rest of the combat." },

        //Infiltrator
        { ActionIds.InfiltratorVanish, "Slip back into stealth in the middle of combat. (Not implemented yet.)" },
        { ActionIds.InfiltratorSpectralForm, "Once per combat, become untargetable for 1 round. (Not implemented yet.)" },
        { ActionIds.InfiltratorDeathFromShadows, "A ranged attack against an enemy 2 or more tiles away. {uses} per combat; a miss uses it up. (The guaranteed critical hit from stealth isn't implemented yet.)" },
        { ActionIds.InfiltratorExposeWeakness, $"The target takes −2 [[{KeywordIds.Defense}]] until the end of the round. (Not implemented yet.)" },
        { ActionIds.InfiltratorDisablingStrike, "A melee attack. On a hit, the target loses an action next round. (The lost action isn't implemented yet.)" },
        { ActionIds.InfiltratorChokePoint, "Choose a tile; enemies entering it spend an extra action. (Not implemented yet.)" },
        { ActionIds.InfiltratorCalculatedTakedown, "A melee attack that stuns a target already under a harmful effect. (The stun isn't implemented yet.)" },
        { ActionIds.InfiltratorPsionicFeint, "A COG-based attack. On a hit, the target is Confused for 1 round. (Not implemented yet.)" },
        { ActionIds.InfiltratorMentalCloak, "Become immune to Sweep and Detect for 3 rounds. (Not implemented yet.)" },
        { ActionIds.InfiltratorPsychicDisplacement, $"Teleport up to 4 tiles as a [[{KeywordIds.MoveAction}|move action]], 3 times per combat. (Not implemented yet.)" },
        { ActionIds.InfiltratorPhaseOut, "Once per combat, become incorporeal for 2 rounds. (Not implemented yet.)" },

        //Dreadnought
        { ActionIds.AbilitySurge, $"Gain +8 Power (+10 with the Juggernaut upgrade) and −2 [[{KeywordIds.Defense}]] for 1 round per Dreadnought level, then be [[{StatusEffectIds.Fatigued}|fatigued]] for as long." },
        { ActionIds.BastionBulwark, "Mark an adjacent ally as protected for 1 round. (The protection isn't implemented yet.)" },
        { ActionIds.JuggernautUnstoppableCharge, "Charge an enemy 2 or more tiles away, shoving aside anyone in your path, and make a melee attack." },
        { ActionIds.JuggernautGroundbreaker, $"Once per combat, adjacent enemies make a [[{KeywordIds.Resolve}]] save (DC {{dc}}) or are knocked down ([[{StatusEffectIds.Slowed}]] until prone exists)." },
        { ActionIds.ArtilleristSuppressionFire, $"A ranged attack. On a hit, the target is [[{StatusEffectIds.Slowed}]]; other enemies on the line of fire make a [[{KeywordIds.Resolve}]] save (DC {{dc}}) or are Slowed too." },
        { ActionIds.ArtilleristIndirectFire, $"A ranged attack against an enemy 2 or more tiles away that ignores [[{KeywordIds.LineOfSight}|line of sight]] and cover." },
        { ActionIds.ArtilleristVolleyFire, "Attack every enemy within 3 tiles in a cone toward the target. Each hit deals 1d8." },
        { ActionIds.ArtilleristDevastation, $"Once per combat, enemies within 5 tiles of the target make a [[{KeywordIds.Resolve}]] save (DC {{dc}}) or are [[{StatusEffectIds.Slowed}]] for 3 rounds and [[{StatusEffectIds.Shaken}]]." },

        //Field Medic
        { ActionIds.HealAlly, $"[[skill:TreatInjury]] check (DC 15) with your medkit on an adjacent wounded ally to heal the medkit's dice. A failed check doesn't use up the medkit." },
        { ActionIds.MinorMedicalMiracle, $"[[skill:TreatInjury]] check (DC 30) on an adjacent ally who died in the last 3 rounds. On a success, the ally makes a DC 15 [[{KeywordIds.Resolve}]] save; if it succeeds, they're [[{KeywordIds.Stable}|stabilized]] at 0 HP." },
        { ActionIds.MedicalMiracle, $"[[skill:TreatInjury]] check (DC 40) on an adjacent ally who died in the last 18 rounds. On a success, the ally makes a DC 20 [[{KeywordIds.Resolve}]] save; if it succeeds, they return with 1d6 HP." },
        { ActionIds.TSStabilize, $"[[skill:TreatInjury]] check (DC 10) as a [[{KeywordIds.MoveAction}|move action]] to [[{KeywordIds.Stable}|stabilize]] an adjacent [[{KeywordIds.Dying}|dying]] ally." },
        { ActionIds.TSMassTriage, $"One [[skill:TreatInjury]] check (DC 15) heals every adjacent wounded ally by a single medkit roll. Always uses up the medkit." },
        { ActionIds.CMBattlefieldPatch, $"Heal an adjacent ally for 1d4 + your INS modifier as a [[{KeywordIds.FreeAction}|free action]], once per round. No medkit needed." },
        { ActionIds.CMRevive, $"Once per combat, bring an adjacent [[{KeywordIds.Dying}|dying]], [[{KeywordIds.Disabled}|disabled]] or [[{KeywordIds.Stable}|stable]] ally back to 1 HP." },
        { ActionIds.CMPriorityPatient, "Once per combat, name an ally as your Priority Patient. Your Expert Healer bonus is doubled when you heal them, for the rest of the combat." },
        { ActionIds.CMMedicApotheosis, $"[[{ActionIds.CMBattlefieldPatch}|Battlefield Patch]] has no per-round limit, and once per round you can treat any ally in [[{KeywordIds.LineOfSight}|line of sight]] as a [[{KeywordIds.FreeAction}|free action]]. (Not implemented yet.)" },
        { ActionIds.FPStimInjection, "Give an adjacent ally +2 Power for 3 rounds. (Choosing the attribute isn't implemented yet.)" },
        { ActionIds.FPFieldSynthesis, "Once per combat, make a single-use compound from what's at hand. (Not implemented yet.)" },
        { ActionIds.FPPharmacistApotheosis, $"[[{ActionIds.FPStimInjection}|Stim Injection]] becomes a [[{KeywordIds.FreeAction}|free action]], and its effects last the whole combat. (Not implemented yet.)" },

        //Telepath paths
        { ActionIds.EmpathGroupSuggestion, $"[[{PowerIds.Suggestion}|Suggestion]] against the target and every enemy within 4 tiles of it; each makes a [[{KeywordIds.Focus}]] save. {{uses}} per combat. (Suggestion's effect isn't implemented yet.)" },
        { ActionIds.EmpathSympatheticLink, $"Move one harmful condition from an ally within 12 tiles onto the target enemy, unless it succeeds on a [[{KeywordIds.Focus}]] save (DC {{dc}}). {{uses}} per combat." },
        { ActionIds.InquisitorTraceMemory, $"Touch an enemy to read a memory you choose; a [[{KeywordIds.Focus}]] save negates. (Not implemented yet.)" },
        { ActionIds.InquisitorPsionicIntercept, $"Read any active communication within 20 tiles as a [[{KeywordIds.FreeAction}|free action]]. (Not implemented yet.)" },
        { ActionIds.InquisitorCompleteProbe, $"[[{PowerIds.Mindprobe}|Mindprobe]] for no [[{KeywordIds.PowerPoints}|power points]]; the target can't use [[{KeywordIds.PowerResistance}|power resistance]]. {{uses}} per combat. (Not implemented yet.)" },
        { ActionIds.DominatorDirectedStrike, "Force a dominated enemy to make one melee attack against a target you choose. (Not implemented yet.)" },
        { ActionIds.DominatorMassBrainLock, $"[[{PowerIds.BrainLock}|Brain Lock]] every enemy within 3 tiles, at double the [[{KeywordIds.PowerPoints}|power point]] cost. {{uses}} per combat. (Not implemented yet.)" },
        { ActionIds.DominatorChainDomination, $"After a successful [[{PowerIds.Domination}|Domination]], try a second Domination on an adjacent enemy as a [[{KeywordIds.FreeAction}|free action]]. {{uses}} per combat. (Not implemented yet.)" },
    };

    //Copies each entry onto its action (text already set on a definition wins). Warns about table entries with no
    //action and about actions left with no text, so a new action can't ship without a tooltip
    public static void Apply(Dictionary<string, ActionDefinition> actions)
    {
        foreach (var entry in Rules)
        {
            if (!actions.TryGetValue(entry.Key, out var action))
                Debug.LogWarning($"[ActionTexts] '{entry.Key}' is not an action");
            else if (string.IsNullOrEmpty(action.rulesText))
                action.rulesText = entry.Value;
        }

        foreach (var action in actions.Values)
            if (string.IsNullOrEmpty(action.rulesText))
                Debug.LogWarning($"[ActionTexts] {action.actionID} has no rules text");
    }
}