using System.Collections.Generic;
using UnityEngine;

//M33 placeholder rules text for psionic powers (step 19c, D5): one line each until the sourcebook passes replace them.
//PowerDatabase copies these onto its definitions once. Tokens ({dc}, {damage}) are filled live by RulesText; cost and
//range show on the tag line. "(Not implemented yet.)" marks powers whose effect is still a stub
public static class PowerTexts
{
    public static readonly Dictionary<string, string> Rules = new Dictionary<string, string>
    {
        //0-level
        { PowerIds.Daze, $"A Medium or smaller creature of level 4 or lower loses its next action. [[{KeywordIds.Focus}]] save (DC {{dc}}) negates." },
        { PowerIds.Distract, $"While you [[{KeywordIds.Concentration}|concentrate]], the target takes −1 on [[skill:Perception]], [[skill:Investigate]] and [[skill:SenseMotive]] checks. [[{KeywordIds.Focus}]] save (DC {{dc}}) negates." },
        { PowerIds.Verve, "Gain 1 temporary hit point for 1 minute (10 rounds)." },
        { PowerIds.Burst, $"As a [[{KeywordIds.FreeAction}|free action]], gain +2 tiles (10 ft.) of speed this round." },
        { PowerIds.BurstOther, "An ally gains +2 tiles (10 ft.) of speed through its next turn." },
        { PowerIds.TelempathicProjection, $"Shift a creature's attitude one step, with ±1 on [[skill:Bluff]], [[skill:Diplomacy]] and [[skill:Intimidate]] toward it. (Not implemented yet.)" },
        { PowerIds.Missive, "Send a one-way telepathic message of up to ten words. (Not implemented yet.)" },
        { PowerIds.DetectPsionics, "Sense psionic auras in a 60-ft. quarter-circle: presence, then number and strength, then location. (Not implemented yet.)" },
        { PowerIds.FarHand, "Move an unattended object of up to 5 lb. up to 15 ft. (Not implemented yet.)" },
        { PowerIds.FingerOfFire, "A ranged touch attack that deals 1d3 fire damage. (Not implemented yet.)" },

        //1st level
        { PowerIds.LesserMindlink, "Form a telepathic bond with one willing ally for 10 minutes per level. (Not implemented yet.)" },
        { PowerIds.ConcealThoughts, $"+20 on [[skill:Bluff]] checks to hide your intentions and +4 on saves against mind-reading powers. (Not implemented yet.)" },
        { PowerIds.ObjectReading, "Learn about an object's previous owners, round by round. (Not implemented yet.)" },
        { PowerIds.Attraction, $"Implant an attraction to a person, object, action or event; +4 PRE when dealing with the subject. [[{KeywordIds.Focus}]] save negates. (Not implemented yet.)" },
        { PowerIds.WhiteNoise, "Jam wireless transmissions within 5 ft. per level for 1 minute per level. (Not implemented yet.)" },
        { PowerIds.CharmPerson, $"The target regards you as a trusted ally, with +5 on its save if threatened. [[{KeywordIds.Focus}]] save negates. (Not implemented yet.)" },
        { PowerIds.ControlObject, $"While you [[{KeywordIds.Concentration}|concentrate]], animate an object of up to 100 lb. that slams enemies for 1d4. (Not implemented yet.)" },
        { PowerIds.LesserBodyAdjustment, $"Heal 1d8 HP, gain +1 on your next [[{KeywordIds.Resolve}]] save against poison or disease, or heal 1 point of ability damage. (Not implemented yet.)" },

        //2nd level
        { PowerIds.BrainLock, $"The target is mentally paralyzed for 1 round per [[{KeywordIds.ManifesterLevel}|manifester level]]: no actions or movement, though it still defends normally. [[{KeywordIds.Focus}]] save (DC {{dc}}) negates." },
        { PowerIds.InflictPain, $"The target takes {{damage}}; [[{KeywordIds.Focus}]] save (DC {{dc}}) negates. While you [[{KeywordIds.Concentration}|concentrate]], it saves again each round or takes {{damage}} more, up to 5 rounds in all." },
        { PowerIds.DetectThoughts, $"Read thoughts in a 60-ft. quarter-circle: presence, then number and strength, then surface thoughts. [[{KeywordIds.Focus}]] save negates. (Not implemented yet.)" },
        { PowerIds.ClairaudienceClairvoyance, "Hear or see at a chosen location for 1 minute per level. (Not implemented yet.)" },
        { PowerIds.SensitivityToPsychicImpressions, "See visions of strongly emotional events that happened in the area. (Not implemented yet.)" },
        { PowerIds.Suggestion, $"The target follows a reasonable course of action you suggest. [[{KeywordIds.Focus}]] save negates. (Not implemented yet.)" },
        { PowerIds.ElectronicFog, "Scramble electronic signals in an area. (Not implemented yet.)" },
        { PowerIds.Levitate, "Move yourself, a willing creature or an object up or down. (Not implemented yet.)" },

        //3rd level
        { PowerIds.MentalBlast, $"The target is [[{StatusEffectIds.Stunned}]] for 3d4 rounds. [[{KeywordIds.Focus}]] save (DC {{dc}}) negates." },
        { PowerIds.FalseSensoryInput, $"Falsify one of the target's senses; can force an enemy manifester into a [[{KeywordIds.Concentration}|concentration]] check. (Not implemented yet.)" },
        { PowerIds.Mindlink, "Form a telepathic bond with one willing creature per level for 10 minutes per level. (Not implemented yet.)" },
        { PowerIds.CharmCreature, $"As [[{PowerIds.CharmPerson}|Charm Person]], on any creature, with no shared language needed. (Not implemented yet.)" },
        { PowerIds.LesserDomination, $"As [[{PowerIds.Domination}|Domination]], but you must share a language with the target. (Not implemented yet.)" },
        { PowerIds.NegatePsionics, "End ongoing powers on a target or within a 30-ft. area. (Not implemented yet.)" },

        //4th level
        { PowerIds.InertialBarrier, $"Gain DR 10/— until it has prevented 10 × [[{KeywordIds.ManifesterLevel}|manifester level]] damage (maximum 150). Lasts until you return to the Hub." },
        { PowerIds.Mindwipe, $"The target gains one [[{StatusEffectIds.NegativeLevels}|negative level]] per two [[{KeywordIds.ManifesterLevel}|manifester levels]] (maximum 5). [[{KeywordIds.Resolve}]] save (DC {{dc}}) negates." },
        { PowerIds.ForcedMindlink, $"As [[{PowerIds.LesserMindlink}|Lesser Mindlink]], against an unwilling target. (Not implemented yet.)" },
        { PowerIds.TailorMemory, "Insert a false memory into a Medium or smaller creature's mind. (Not implemented yet.)" },
        { PowerIds.Domination, "Control a Medium or smaller creature; it saves again against orders that go against its nature. (Not implemented yet.)" },
        { PowerIds.Telekinesis, $"Move things with sustained force while you [[{KeywordIds.Concentration}|concentrate]], or hurl them in one violent thrust. (Not implemented yet.)" },

        //5th level
        { PowerIds.Catapsi, $"A field 20 tiles (100 ft.) around you for 1 minute per level. Enemy manifesters inside pay double [[{KeywordIds.PowerPoints}|power points]] unless they beat its [[{KeywordIds.PowerResistance}|power resistance]] or save on Focus (DC {{dc}}); their free 0-level powers take a full round." },
        { PowerIds.PowerResistance, $"You or an ally you touch gains [[{KeywordIds.PowerResistance}|power resistance]] 12 + [[{KeywordIds.ManifesterLevel}|manifester level]] for 1 minute per level." },
        { PowerIds.Mindprobe, "Each round, the target answers one question from its memories. (Not implemented yet.)" },
        { PowerIds.SignalFeed, "Feed false images and sounds through one communication device for 1 round per level. (Not implemented yet.)" },
        { PowerIds.Sending, "Send a 25-word message to someone you know, anywhere. (Not implemented yet.)" },

        //6th level
        { PowerIds.MassInflictPain, $"As [[{PowerIds.InflictPain}|Inflict Pain]] on one creature per [[{KeywordIds.ManifesterLevel}|manifester level]], no two more than 6 tiles (30 ft.) apart: {{damage}}, [[{KeywordIds.Focus}]] save (DC {{dc}}) negates, repeating while you [[{KeywordIds.Concentration}|concentrate]]." },
        { PowerIds.PrimalRegression, $"One creature per two [[{KeywordIds.ManifesterLevel}|manifester levels]], no two more than 6 tiles apart, regresses for 1 minute per level: COG and PRE drop to 3, it can't manifest, takes −4 on [[{KeywordIds.Focus}]] saves, and gains +6 POW, +2 natural armor and 2d8 temporary HP. Focus save (DC {{dc}}) negates." },
        { PowerIds.WithdrawAffliction, "Cure one affliction on a creature you touch and hold it to pass on with a touch attack. (Not implemented yet.)" },
        { PowerIds.MassCloudMind, $"One creature per [[{KeywordIds.ManifesterLevel}|manifester level]] can't perceive you for 1 minute per level. [[{KeywordIds.Focus}]] save (DC {{dc}}) negates. (Targets and saves work; the effect isn't implemented yet.)" },
        { PowerIds.CoOptConcentration, $"Take over a [[{KeywordIds.Concentration}|concentration]] power the target is keeping up: let it run, control it, turn it on yourself or end it. [[{KeywordIds.Focus}]] save negates. (Not implemented yet.)" },

        //7th level
        { PowerIds.MindBlank, $"You or an ally gains +8 on all saves against [[{KeywordIds.MindAffecting}|mind-affecting]] effects until you return to the Hub." },
        { PowerIds.MassSynesthesia, $"Creatures no more than 6 tiles apart are disoriented for 1 round per level: half speed, 20% miss chance on their attacks, −4 [[{KeywordIds.Defense}]] and [[{KeywordIds.Response}]] saves, and a [[{KeywordIds.Concentration}|concentration]] check to manifest. [[{KeywordIds.Focus}]] save (DC {{dc}}) negates." },
        { PowerIds.UnshakableZeal, "You or an ally you touch shrugs off the next fear or emotion effect, which ends this power. Lasts until you return to the Hub." },
        { PowerIds.Insanity, $"The target is permanently confused. [[{KeywordIds.Focus}]] save negates. (Not implemented yet.)" },
        { PowerIds.CrisisOfLife, $"A creature of 11 HD or fewer dies on a failed [[{KeywordIds.Resolve}]] save; otherwise it takes 7d6 damage. (Not implemented yet.)" },

        //8th level
        { PowerIds.RecallDeath, $"The target dies on a failed [[{KeywordIds.Focus}]] save (DC {{dc}}); on a success it takes {{damage}}." },
        { PowerIds.IrresistibleDance, $"The target dances for 1d4+1 rounds (1 on a save): no other actions, −4 [[{KeywordIds.Defense}]], −10 [[{KeywordIds.Response}]] saves, and it provokes [[{KeywordIds.AttackOfOpportunity}|attacks of opportunity]]. (Not implemented yet.)" },

        //9th level
        { PowerIds.Microcosm, $"Creatures with a combined 30 HD or fewer: enemies of 10 HD or fewer, or that fail a [[{KeywordIds.Focus}]] save (DC {{dc}}), are defeated; those of 11–15 HD that save leave the encounter." },
        { PowerIds.DivideMind, $"For 1 minute, roll twice and take the better result on [[{KeywordIds.Focus}]] saves and COG checks, and take an extra mental action each round. (Not implemented yet.)" },
        { PowerIds.DominateMonster, $"As [[{PowerIds.Domination}|Domination]], on any creature. (Not implemented yet.)" },
        { PowerIds.AffinityField, $"Creatures within 4 tiles (20 ft.) share the damage and healing you take. [[{KeywordIds.Resolve}]] save negates. (Not implemented yet.)" },
        { PowerIds.Apopsi, $"Permanently delete 1d4 powers from a psionic creature. [[{KeywordIds.Resolve}]] save negates. (Not implemented yet.)" },
        { PowerIds.Metafaculty, "Learn about a creature you've met: name, species, class, location and recent activity. (Not implemented yet.)" },

        //Psychic Crush I–V: Focus save, then Resolve save at the same DC
        { PowerIds.PsychicCrushI, $"[[{KeywordIds.Focus}]] save (DC {{dc}}), then a [[{KeywordIds.Resolve}]] save at the same DC. Failing both drops the target to −1 HP and [[{KeywordIds.Dying}|dying]]; saving on Resolve deals 3d6 + [[{KeywordIds.ManifesterLevel}|manifester level]] and Sickens it for 1 round." },
        { PowerIds.PsychicCrushII, $"[[{KeywordIds.Focus}]] save (DC {{dc}}), then a [[{KeywordIds.Resolve}]] save at the same DC. Failing both drops the target to −1 HP and [[{KeywordIds.Dying}|dying]]; saving on Resolve deals 5d6 + [[{KeywordIds.ManifesterLevel}|manifester level]] and Sickens it for 1 round." },
        { PowerIds.PsychicCrushIII, $"[[{KeywordIds.Focus}]] save (DC {{dc}}), then a [[{KeywordIds.Resolve}]] save at the same DC. Failing both drops the target to −1 HP and [[{KeywordIds.Dying}|dying]]; saving on Resolve deals 7d6 + [[{KeywordIds.ManifesterLevel}|manifester level]], saving on Focus deals manifester level; either Sickens it for 1 round." },
        { PowerIds.PsychicCrushIV, $"[[{KeywordIds.Focus}]] save (DC {{dc}}), then a [[{KeywordIds.Resolve}]] save at the same DC. Failing both drops the target to −1 HP and [[{KeywordIds.Dying}|dying]]; any save deals 9d6 + [[{KeywordIds.ManifesterLevel}|manifester level]] and Sickens it for 1 round." },
        { PowerIds.PsychicCrushV, $"[[{KeywordIds.Focus}]] save (DC {{dc}}), then a [[{KeywordIds.Resolve}]] save at the same DC. Failing both drops the target to −1 HP and [[{KeywordIds.Dying}|dying]]; any save deals 11d6 + [[{KeywordIds.ManifesterLevel}|manifester level]] and Sickens it for 1 round." },

        //Tower of Iron Will I–V: power resistance 10 + 2 × power level against mind-affecting powers
        { PowerIds.TowerOfIronWillI, $"You and allies within 2 tiles (10 ft.) gain [[{KeywordIds.PowerResistance}|power resistance]] 20 against [[{KeywordIds.MindAffecting}|mind-affecting]] powers for 1 round." },
        { PowerIds.TowerOfIronWillII, $"You and allies within 2 tiles (10 ft.) gain [[{KeywordIds.PowerResistance}|power resistance]] 22 against [[{KeywordIds.MindAffecting}|mind-affecting]] powers for 2 rounds." },
        { PowerIds.TowerOfIronWillIII, $"You and allies within 2 tiles (10 ft.) gain [[{KeywordIds.PowerResistance}|power resistance]] 24 against [[{KeywordIds.MindAffecting}|mind-affecting]] powers for 3 rounds." },
        { PowerIds.TowerOfIronWillIV, $"You and allies within 2 tiles (10 ft.) gain [[{KeywordIds.PowerResistance}|power resistance]] 26 against [[{KeywordIds.MindAffecting}|mind-affecting]] powers for 4 rounds." },
        { PowerIds.TowerOfIronWillV, $"You and allies within 2 tiles (10 ft.) gain [[{KeywordIds.PowerResistance}|power resistance]] 28 against [[{KeywordIds.MindAffecting}|mind-affecting]] powers for 5 rounds." },

        //Intellect Fortress I–III: you and allies within 4 tiles, 1 round
        { PowerIds.IntellectFortressI, "For 1 round, fear and emotion effects on you and allies within 4 tiles (20 ft.) are suppressed." },
        { PowerIds.IntellectFortressII, $"For 1 round, fear and emotion effects on you and allies within 4 tiles (20 ft.) are suppressed, and damage from [[{KeywordIds.MindAffecting}|mind-affecting]] sources is halved." },
        { PowerIds.IntellectFortressIII, $"For 1 round, fear and emotion effects on you and allies within 4 tiles (20 ft.) are suppressed, damage from [[{KeywordIds.MindAffecting}|mind-affecting]] sources is halved, and a successful save against a fear or emotion effect negates it." },

        //Thought Shield I–V: bonus on Focus saves against mind-affecting effects
        { PowerIds.ThoughtShieldI, $"For 1 round, gain +4 on [[{KeywordIds.Focus}]] saves against [[{KeywordIds.MindAffecting}|mind-affecting]] effects." },
        { PowerIds.ThoughtShieldII, $"For 1 round, gain +6 on [[{KeywordIds.Focus}]] saves against [[{KeywordIds.MindAffecting}|mind-affecting]] effects." },
        { PowerIds.ThoughtShieldIII, $"For 1 round, gain +8 on [[{KeywordIds.Focus}]] saves against [[{KeywordIds.MindAffecting}|mind-affecting]] effects." },
        { PowerIds.ThoughtShieldIV, $"For 1 round, gain +8 on [[{KeywordIds.Focus}]] saves against [[{KeywordIds.MindAffecting}|mind-affecting]] effects; a successful save against Psychic Crush deals no damage." },
        { PowerIds.ThoughtShieldV, $"For 1 round per level, gain +8 on [[{KeywordIds.Focus}]] saves against [[{KeywordIds.MindAffecting}|mind-affecting]] effects; a successful save against Psychic Crush deals no damage. Ends when you fail a Focus save against a mind-affecting effect." },

        //Ego Whip I–V (stub)
        { PowerIds.EgoWhipI, $"On a failed [[{KeywordIds.Focus}]] save, the target takes −2 to COG, INS or PRE for 1 round per level and is staggered for 1 round; on a success, the penalty lasts 1 round. (Not implemented yet.)" },
        { PowerIds.EgoWhipII, $"On a failed [[{KeywordIds.Focus}]] save, the target takes −4 to COG, INS or PRE for 1 round per level and is staggered for 1d4 rounds; on a success, the penalty lasts 1 round. (Not implemented yet.)" },
        { PowerIds.EgoWhipIII, $"On a failed [[{KeywordIds.Focus}]] save, the target takes −6 to COG, INS or PRE for 1 round per level and is staggered for 1d6 rounds; on a success, the penalty lasts 1 round. (Not implemented yet.)" },
        { PowerIds.EgoWhipIV, $"On a failed [[{KeywordIds.Focus}]] save, the target takes −8 to COG, INS or PRE for 1 round per level and is staggered for 1d8 rounds; on a success, the penalty lasts 1 round. (Not implemented yet.)" },
        { PowerIds.EgoWhipV, $"On a failed [[{KeywordIds.Focus}]] save, the target takes −10 to COG, INS or PRE for 1 round per level and is staggered for 1d10 rounds; on a success, the penalty lasts 1 round. (Not implemented yet.)" },

        //Mind Thrust I–VI (stub): Focus save for half
        { PowerIds.MindThrustI, $"1d6 damage per [[{KeywordIds.ManifesterLevel}|manifester level]] (maximum 5d6); [[{KeywordIds.Focus}]] save for half. (Not implemented yet.)" },
        { PowerIds.MindThrustII, $"1d8 damage per [[{KeywordIds.ManifesterLevel}|manifester level]] (maximum 5d8); [[{KeywordIds.Focus}]] save for half. (Not implemented yet.)" },
        { PowerIds.MindThrustIII, $"1d8 damage per [[{KeywordIds.ManifesterLevel}|manifester level]] (maximum 10d8); [[{KeywordIds.Focus}]] save for half. (Not implemented yet.)" },
        { PowerIds.MindThrustIV, $"1d8 damage per [[{KeywordIds.ManifesterLevel}|manifester level]] (maximum 15d8); [[{KeywordIds.Focus}]] save for half, and [[{StatusEffectIds.Fatigued}|fatigued]] for 1 round on a failure. (Not implemented yet.)" },
        { PowerIds.MindThrustV, $"1d8 damage per [[{KeywordIds.ManifesterLevel}|manifester level]] (maximum 15d8); [[{KeywordIds.Focus}]] save for half. Exhausted for 1 round on a failure, [[{StatusEffectIds.Fatigued}|fatigued]] on a success. (Not implemented yet.)" },
        { PowerIds.MindThrustVI, $"1d8 damage per [[{KeywordIds.ManifesterLevel}|manifester level]] (maximum 20d8); [[{KeywordIds.Focus}]] save for half, and exhausted and [[{StatusEffectIds.Stunned}|stunned]] for 1 round on a failure. (Not implemented yet.)" },

        //Mental Barrier I–V (stub): immediate, 1 round
        { PowerIds.MentalBarrierI, $"As an immediate action, gain a +4 shield bonus to [[{KeywordIds.Defense}]] for 1 round. (Not implemented yet.)" },
        { PowerIds.MentalBarrierII, $"As an immediate action, gain a +6 shield bonus to [[{KeywordIds.Defense}]] for 1 round. (Not implemented yet.)" },
        { PowerIds.MentalBarrierIII, $"As an immediate action, gain a +8 shield bonus to [[{KeywordIds.Defense}]] for 1 round. (Not implemented yet.)" },
        { PowerIds.MentalBarrierIV, $"As an immediate action, gain a +8 shield bonus to [[{KeywordIds.Defense}]] for 1 round, with a 25% chance to negate critical hits and sneak attacks. (Not implemented yet.)" },
        { PowerIds.MentalBarrierV, $"As an immediate action, gain a +8 shield bonus to [[{KeywordIds.Defense}]] for 1 round, with a 50% chance to negate critical hits and sneak attacks. (Not implemented yet.)" },
    };

    //Copies each entry onto its power (text already set on a definition wins). Warns about table entries with no power
    //and about powers left with no text
    public static void Apply(Dictionary<string, PsionicPowerDefinition> powers)
    {
        foreach (var entry in Rules)
        {
            if (!powers.TryGetValue(entry.Key, out var power))
                Debug.LogWarning($"[PowerTexts] '{entry.Key}' is not a power");
            else if (string.IsNullOrEmpty(power.rulesText))
                power.rulesText = entry.Value;
        }

        foreach (var power in powers.Values)
            if (string.IsNullOrEmpty(power.rulesText))
                Debug.LogWarning($"[PowerTexts] {power.actionID} has no rules text");
    }
}