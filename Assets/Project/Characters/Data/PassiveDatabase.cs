using NUnit.Framework.Internal;
using System.Collections.Generic;
using UnityEngine;

public static class PassiveDatabase
{
    public static Dictionary<string, PassiveDefinition> Definitions =
        new Dictionary<string, PassiveDefinition>()
        {
            { PassiveIds.BlindSight, new PassiveDefinition(
                passive:    PassiveIds.BlindSight,
                name:  "Blindsight",
                rules:  "Within 60 feet, this unit requires no line of sight to locate or target creatures and objects. Range is unaffected by concealment or cover.",
                effect: new SimpleEffectSource(new List<StatusEffect>
                {
                    new BlindSightEffect(60)
                })
            )},
            { PassiveIds.NeuralAcuity1, new PassiveDefinition(
                passive: PassiveIds.NeuralAcuity1,
                name: "Neural Acuity 1",
                rules: "Gain +1 competence bonus to Computer Use, Knowledge, Investigate, Xenology, and Disable Device checks.",
                flavor: "Cybernetic neural enhancements sharpen cognitive processing.",
                effect: new SimpleEffectSource(new List<StatusEffect>
                {
                    new StatBonusEffect(StatType.SkillComputerUse, 1, PassiveIds.NeuralAcuity1, StatModifier.BonusType.Competence),
                    new StatBonusEffect(StatType.SkillKnowledge, 1, PassiveIds.NeuralAcuity1, StatModifier.BonusType.Competence),
                    new StatBonusEffect(StatType.SkillInvestigate, 1, PassiveIds.NeuralAcuity1, StatModifier.BonusType.Competence),
                    new StatBonusEffect(StatType.SkillXenology, 1, PassiveIds.NeuralAcuity1, StatModifier.BonusType.Competence),
                    new StatBonusEffect(StatType.SkillDisableDevice, 1, PassiveIds.NeuralAcuity1, StatModifier.BonusType.Competence),
                })
            )},
            { PassiveIds.IntegratedTargeting, new PassiveDefinition(
                passive: PassiveIds.IntegratedTargeting,
                name: "Integrated Targeting",
                rules: "Gain +1 equipment bonus to Accuracy when no enemy is within melee range.",
                flavor: "Cybernetic targeting systems perform optimally at range.",
                effect: new SimpleEffectSource(new List<StatusEffect>
                {
                    new IntegratedTargetingEffect()
                })
            )},
            { PassiveIds.SubdermalWeave1, new PassiveDefinition(
                passive: PassiveIds.SubdermalWeave1,
                name: "Subdermal Weave 1",
                rules: "Gain DR 1/—.",
                flavor: "Light subdermal plating reduces incoming physical damage.",
                effect: new SimpleEffectSource(new List<StatusEffect>
                {
                    new DamageReductionEffect(1)
                })
            )},
            { PassiveIds.AdaptiveInterface, new PassiveDefinition(
                passive: PassiveIds.AdaptiveInterface,
                name: "Adaptive Interface",
                rules: "Gain +1 cybernetic implant capacity.",
                flavor: "The Technosavant's implants adapt more efficiently to her biology over time.",
                effect: new SimpleEffectSource(new List<StatusEffect>
                {
                    new AdaptiveInterfaceEffect()
                })
            )},
            { PassiveIds.ThreatAnalysis, new PassiveDefinition(
                passive: PassiveIds.ThreatAnalysis,
                name: "Threat Analysis",
                rules: "Gain +1 insight bonus to Response saves.",
                flavor: "A passive threat-recognition implant continuously feeds situational data, improving reaction time.",
                effect: new SimpleEffectSource(new List<StatusEffect>
                {
                    new StatBonusEffect(StatType.Response, 1, PassiveIds.ThreatAnalysis, StatModifier.BonusType.Insight)
                })
            )},
            { PassiveIds.NeuralAcuity2, new PassiveDefinition(
                passive: PassiveIds.NeuralAcuity2,
                name: "Neural Acuity 2",
                rules: "Gain +2 competence bonus to Computer Use, Knowledge, Investigate, Xenology, and Disable Device checks.",
                flavor: "Further cybernetic refinement of cognitive processing.",
                effect: new SimpleEffectSource(new List<StatusEffect>
                {
                    new StatBonusEffect(StatType.SkillComputerUse,   2, PassiveIds.NeuralAcuity2, StatModifier.BonusType.Competence),
                    new StatBonusEffect(StatType.SkillKnowledge,     2, PassiveIds.NeuralAcuity2, StatModifier.BonusType.Competence),
                    new StatBonusEffect(StatType.SkillInvestigate,   2, PassiveIds.NeuralAcuity2, StatModifier.BonusType.Competence),
                    new StatBonusEffect(StatType.SkillXenology,      2, PassiveIds.NeuralAcuity2, StatModifier.BonusType.Competence),
                    new StatBonusEffect(StatType.SkillDisableDevice, 2, PassiveIds.NeuralAcuity2, StatModifier.BonusType.Competence),
                })
            )},
            { PassiveIds.SubdermalWeave2, new PassiveDefinition(
                passive: PassiveIds.SubdermalWeave2,
                name: "Subdermal Weave 2",
                rules: "Gain DR 2/—.",
                flavor: "Reinforced subdermal plating provides greater protection against incoming damage.",
                effect: new SimpleEffectSource(new List<StatusEffect>
                {
                    new DamageReductionEffect(2)
                })
            )},
            { PassiveIds.OverclockProtocol, new PassiveDefinition(
                passive: PassiveIds.OverclockProtocol,
                name: "Overclock Protocol",
                rules: "Gain +1 equipment bonus to Initiative.",
                flavor: "Combat systems pre-load targeting solutions before engagement.",
                effect: new SimpleEffectSource(new List<StatusEffect>
                {
                    new StatBonusEffect(StatType.Initiative, 1, PassiveIds.OverclockProtocol, StatModifier.BonusType.Equipment)
                })
            )},
            { PassiveIds.NeuralAcuity3, new PassiveDefinition(
                passive: PassiveIds.NeuralAcuity3,
                name:    "Neural Acuity III",
                rules:    "+3 competence to all Cognition-linked skill checks.",
                flavor:   "Maximum cybernetic cognitive enhancement.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new StatBonusEffect(StatType.SkillComputerUse,   3, PassiveIds.NeuralAcuity3, StatModifier.BonusType.Competence),
                    new StatBonusEffect(StatType.SkillKnowledge,     3, PassiveIds.NeuralAcuity3, StatModifier.BonusType.Competence),
                    new StatBonusEffect(StatType.SkillInvestigate,   3, PassiveIds.NeuralAcuity3, StatModifier.BonusType.Competence),
                    new StatBonusEffect(StatType.SkillXenology,      3, PassiveIds.NeuralAcuity3, StatModifier.BonusType.Competence),
                    new StatBonusEffect(StatType.SkillDisableDevice, 3, PassiveIds.NeuralAcuity3, StatModifier.BonusType.Competence),
                })
            )},
            { PassiveIds.HardenedChassis1, new PassiveDefinition(
                passive: PassiveIds.HardenedChassis1,
                name:    "Hardened Chassis I",
                rules:    "+2 to Focus saves, +5 max HP.",
                flavor:   "Reinforced plating provides greater structural integrity.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new HardenedChassisEffect(PassiveIds.HardenedChassis1, resolveBonus: 2, hpBonus: 5)
                })
            )},
            { PassiveIds.BallisticIntegration, new PassiveDefinition(
                passive: PassiveIds.BallisticIntegration,
                name:    "Ballistic Integration",
                rules:    "Ranged attacks gain bonus damage equal to half COG modifier.",
                flavor:   "Ranged weapon systems integrate directly with targeting implants.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new BallisticIntegrationEffect()
                })
            )},
            { PassiveIds.HardenedChassis2, new PassiveDefinition(
                passive: PassiveIds.HardenedChassis2,
                name:    "Hardened Chassis II",
                rules:    "DR increases to 4/—, stacking with Subdermal Weave for total DR 6/—.",
                flavor:   "Heavy-grade subdermal reinforcement.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new HardenedChassisEffect(PassiveIds.HardenedChassis2, resolveBonus: 2, hpBonus: 0),
                    new DamageReductionEffect(4)
                })
            )},
            { PassiveIds.TargetLock, new PassiveDefinition(
                passive: PassiveIds.TargetLock,
                name:    "Target Lock",
                rules:    "After a successful DiagnoseWeakness, your first attack against that target deals +2d6 damage.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new TargetLockEffect()
                })
            )},
            { PassiveIds.KineticAbsorption, new PassiveDefinition(
                passive: PassiveIds.KineticAbsorption,
                name:    "Kinetic Absorption",
                rules:    "Once per combat, automatically reduce incoming physical damage by COG modifier.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new KineticAbsorptionEffect()
                })
            )},
            { PassiveIds.WeaponsIntegration, new PassiveDefinition(
                passive: PassiveIds.WeaponsIntegration,
                name:    "Weapons Integration",
                rules:    "Add COG modifier to all ranged attack rolls.",
                flavor:   "Full cybernetic weapon integration.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new WeaponsIntegrationEffect()
                })
            )},
            { PassiveIds.IronApotheosis, new PassiveDefinition(
                passive: PassiveIds.IronApotheosis,
                name:    "Iron Apotheosis",
                rules:    "Capstone: all Ironclad passives active at full value simultaneously. Cybernetic Power max +2.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new ApotheosisEffect(PassiveIds.IronApotheosis, ResourceIds.MutationPoints)
                })
            )},
            { PassiveIds.SignalScramble1, new PassiveDefinition(
                passive: PassiveIds.SignalScramble1,
                name:    "Signal Scramble I",
                rules:    "DiagnoseWeakness also reduces the target's Accuracy by 1 for its duration.",
                effect:  null // Applied conditionally via DiagnoseWeakness — see SignalScrambleEffect
            )},
            { PassiveIds.GhostStep, new PassiveDefinition(
                passive: PassiveIds.GhostStep,
                name:    "Ghost Step",
                rules:    "Stealth becomes a class skill. +2 competence bonus to Stealth checks.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new GhostStepEffect()
                })
            )},
            { PassiveIds.SignalScramble2, new PassiveDefinition(
                passive: PassiveIds.SignalScramble2,
                name:    "Signal Scramble II",
                rules:    "SystemOverride range increases by 2 tiles. Signal Scramble Accuracy penalty increases to 2.",
                effect:  null // Applied conditionally — see DiagnoseWeaknessEffect and ActionDatabase
            )},
            { PassiveIds.FeedbackLoop, new PassiveDefinition(
                passive: PassiveIds.FeedbackLoop,
                name:    "Feedback Loop",
                rules:    "When SystemOverride succeeds, the target takes COG modifier damage.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new FeedbackLoopEffect()
                })
            )},
            { PassiveIds.PhantomProtocol, new PassiveDefinition(
                passive: PassiveIds.PhantomProtocol,
                name:    "Phantom Protocol",
                rules:    "Stealth bonus increases to +4. Move at full speed while stealthed.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new PhantomProtocolEffect()
                })
            )},
            { PassiveIds.GhostApotheosis, new PassiveDefinition(
                passive: PassiveIds.GhostApotheosis,
                name:    "Ghost Apotheosis",
                rules:    "Capstone: all Ghost Protocol passives active at full value simultaneously. Cybernetic Power max +2.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new ApotheosisEffect(PassiveIds.GhostApotheosis, null) //Infiltrator has no class resource (no effect, as before)
                })
            )},
            { PassiveIds.TacticalUplink1, new PassiveDefinition(
                passive: PassiveIds.TacticalUplink1,
                name:    "Tactical Uplink I",
                rules:    "Allies within 3 tiles gain +1 equipment bonus to Accuracy.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new TacticalUplinkEffect(1)
                })
            )},
            { PassiveIds.CommandPresence, new PassiveDefinition(
                passive: PassiveIds.CommandPresence,
                name:    "Command Presence",
                rules:    "Your Presence modifier (minimum 0) is added to team initiative rolls.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new CommandPresenceEffect()
                })
            )},
            { PassiveIds.TacticalUplink2, new PassiveDefinition(
                passive: PassiveIds.TacticalUplink2,
                name:    "Tactical Uplink II",
                rules:    "Tactical Uplink bonus increases to +2, range increases to 5 tiles.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new TacticalUplinkEffect(2)
                })
            )},
            { PassiveIds.RelayNetwork, new PassiveDefinition(
                passive: PassiveIds.RelayNetwork,
                name:    "Relay Network",
                rules:    "DiagnoseWeakness now affects all enemies within a 3-tile radius of the primary target.",
                effect:  null // Applied via DiagnoseWeakness — see DiagnoseWeaknessEffect
            )},
            { PassiveIds.DistributedProcessing, new PassiveDefinition(
                passive: PassiveIds.DistributedProcessing,
                name:    "Distributed Processing",
                rules:    "While Neural Sync is active, linked allies gain +1 to all saves.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new DistributedProcessingEffect()
                })
            )},
            { PassiveIds.CommandOverride, new PassiveDefinition(
                passive: PassiveIds.CommandOverride,
                name:    "Command Override",
                rules:    "Once per combat, grant one ally within 6 tiles a free action outside their normal turn.",
                effect:  null // Delivered as an action — see ActionIds.CommandOverrideAction
            )},
            { PassiveIds.VanguardApotheosis, new PassiveDefinition(
                passive: PassiveIds.VanguardApotheosis,
                name:    "Vanguard Apotheosis",
                rules:    "Capstone: all Vanguard passives active at full value simultaneously. Cybernetic Power max +2.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new ApotheosisEffect(PassiveIds.VanguardApotheosis, ResourceIds.CyberneticPower)
                })
            )},
            // --- Helix Warrior Core Mutations ---
            { PassiveIds.HelixAdaptivePhysiology, new PassiveDefinition(
                passive: PassiveIds.HelixAdaptivePhysiology,
                name:    "Adaptive Physiology",
                rules:    "Fast healing 1: regain HP each round, even while dying, and stabilize automatically if dying.",
                flavor:   "The Helix Warrior's altered biology repairs damage continuously.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new StatBonusEffect(StatType.FastHealing, 1, PassiveIds.HelixAdaptivePhysiology, StatModifier.BonusType.Untyped)
                })
            )},
            { PassiveIds.HelixRapidHealing, new PassiveDefinition(
                passive: PassiveIds.HelixRapidHealing,
                name:    "Rapid Healing",
                rules:    "Mutation: Fast healing 1.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new StatBonusEffect(StatType.FastHealing, 1, PassiveIds.HelixRapidHealing, StatModifier.BonusType.Untyped)
                }),
                mutationCost: 2
            )},
            { PassiveIds.HelixRapidHealingEnhanced, new PassiveDefinition(
                passive: PassiveIds.HelixRapidHealingEnhanced,
                name:    "Rapid Healing (Enhanced)",
                rules:    "Mutation upgraded: Fast healing increases to 2.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new StatBonusEffect(StatType.FastHealing, 2, PassiveIds.HelixRapidHealingEnhanced, StatModifier.BonusType.Untyped)
                })
            )},
            { PassiveIds.HelixRapidHealingGreater, new PassiveDefinition(
                passive: PassiveIds.HelixRapidHealingGreater,
                name:    "Rapid Healing (Greater)",
                rules:    "Mutation upgraded: Fast healing increases to 4.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new StatBonusEffect(StatType.FastHealing, 4, PassiveIds.HelixRapidHealingGreater, StatModifier.BonusType.Untyped)
                })
            )},
            { PassiveIds.HelixEnhancedMusculature, new PassiveDefinition(
                passive: PassiveIds.HelixEnhancedMusculature,
                name:    "Enhanced Musculature",
                rules:    "Mutation: +2 species bonus on melee damage rolls and Power checks.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new StatBonusEffect(StatType.MeleePower, 2, PassiveIds.HelixEnhancedMusculature, StatModifier.BonusType.Racial)
                }),
                mutationCost: 2 // Design doc: 3 MP; 2 so the doc's purchase order fits the pool
            )},
            { PassiveIds.HelixEnhancedMusculatureImproved, new PassiveDefinition(
                passive: PassiveIds.HelixEnhancedMusculatureImproved,
                name:    "Enhanced Musculature (Improved)",
                rules:    "Mutation upgraded: +4 bonus on melee damage rolls and Power checks.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new StatBonusEffect(StatType.MeleePower, 4, PassiveIds.HelixEnhancedMusculatureImproved, StatModifier.BonusType.Racial)
                })
            )},
            { PassiveIds.HelixAdrenalineSurge, new PassiveDefinition(
                passive: PassiveIds.HelixAdrenalineSurge,
                name:    "Adrenaline Surge",
                rules:    "Mutation (active): Once per combat, gain +4 Power for 3 rounds as a free action.",
                effect:  null, // Delivered as an action
                mutationCost: 2,
                actions: new List<string> { ActionIds.HelixAdrenalineSurge }
            )},
            { PassiveIds.HelixPredatoryReflexes, new PassiveDefinition(
                passive: PassiveIds.HelixPredatoryReflexes,
                name:    "Predatory Reflexes",
                rules:    "Mutation: +2 species bonus to Initiative.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new StatBonusEffect(StatType.Initiative, 2, PassiveIds.HelixPredatoryReflexes, StatModifier.BonusType.Racial)
                }),
                mutationCost: 3
            )},
            { PassiveIds.HelixBoneDensity, new PassiveDefinition(
                passive: PassiveIds.HelixBoneDensity,
                name:    "Bone Density",
                rules:    "Mutation: +1 natural armor bonus to Defense.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new StatBonusEffect(StatType.NaturalArmor, 1, PassiveIds.HelixBoneDensity, StatModifier.BonusType.Enhancement) //Enhancement: stacks with species natural armor
                }),
                mutationCost: 3
            )},
            { PassiveIds.HelixAdrenalFrenzy, new PassiveDefinition(
                passive: PassiveIds.HelixAdrenalFrenzy,
                name:    "Adrenal Frenzy",
                rules:    "Mutation upgraded (active): +6 Power and +1 attack roll for 4 rounds, 1/combat. Replaces Adrenaline Surge.",
                effect:  null, // Delivered as an action. Reached by upgrade (Improved Mutation), not purchased
                actions: new List<string> { ActionIds.HelixAdrenalFrenzy }
            )},
                        // --- Helix Warrior mutation upgrade tiers (Enhanced / Improved / Greater Mutation choice nodes) ---
            { PassiveIds.HelixRapidHealingImproved, new PassiveDefinition(
                passive: PassiveIds.HelixRapidHealingImproved,
                name:    "Rapid Healing (Improved)",
                rules:    "Mutation upgraded: Fast healing increases to 3.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new StatBonusEffect(StatType.FastHealing, 3, PassiveIds.HelixRapidHealingImproved, StatModifier.BonusType.Untyped)
                })
            )},
            { PassiveIds.HelixEnhancedMusculatureEnhanced, new PassiveDefinition(
                passive: PassiveIds.HelixEnhancedMusculatureEnhanced,
                name:    "Enhanced Musculature (Enhanced)",
                rules:    "Mutation upgraded: +3 bonus on melee damage rolls and Power checks.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new StatBonusEffect(StatType.MeleePower, 3, PassiveIds.HelixEnhancedMusculatureEnhanced, StatModifier.BonusType.Racial)
                })
            )},
            { PassiveIds.HelixEnhancedMusculatureGreater, new PassiveDefinition(
                passive: PassiveIds.HelixEnhancedMusculatureGreater,
                name:    "Enhanced Musculature (Greater)",
                rules:    "Mutation upgraded: +6 bonus on melee damage rolls and Power checks.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new StatBonusEffect(StatType.MeleePower, 6, PassiveIds.HelixEnhancedMusculatureGreater, StatModifier.BonusType.Racial)
                })
            )},
            { PassiveIds.HelixAdrenalineSurgeEnhanced, new PassiveDefinition(
                passive: PassiveIds.HelixAdrenalineSurgeEnhanced,
                name:    "Adrenaline Surge (Enhanced)",
                rules:    "Mutation upgraded (active): Adrenaline Surge lasts 4 rounds.",
                effect:  null, // Delivered as an action; the action reads this tier for its duration
                actions: new List<string> { ActionIds.HelixAdrenalineSurge }
            )},
            { PassiveIds.HelixAdrenalFrenzyGreater, new PassiveDefinition(
                passive: PassiveIds.HelixAdrenalFrenzyGreater,
                name:    "Adrenal Frenzy (Greater)",
                rules:    "Mutation upgraded (active): +8 Power and +2 attack rolls for 5 rounds, 1/combat.",
                effect:  null, // Delivered as an action; the action reads this tier for its bonuses
                actions: new List<string> { ActionIds.HelixAdrenalFrenzy }
            )},
            // --- Helix Warrior Core Class Features ---
            { PassiveIds.HelixPowerfulBuild, new PassiveDefinition(
                passive: PassiveIds.HelixPowerfulBuild,
                name:    "Powerful Build",
                rules:    "Counts as one size category larger for grapple, bull rush, overrun, and weapon sizing. Does not change actual size.",
                effect:  null // Flag checked by grapple and forced movement resolvers — no stat effect
            )},
            { PassiveIds.HelixBrutalStrike, new PassiveDefinition(
                passive: PassiveIds.HelixBrutalStrike,
                name:    "Brutal Strike",
                rules:    "Once per round, one melee attack deals +1d6 bonus damage if you moved at least 10 feet before attacking.",
                effect:  null // Hooks into pre-damage phase — scoped during Berserker path authoring
            )},
            // --- Helix Warrior Berserker Path ---
            { PassiveIds.HelixRampage, new PassiveDefinition(
                passive: PassiveIds.HelixRampage,
                name:    "Rampage",
                rules:    "Once per round, when a melee hit drops a foe, make a free melee attack against another adjacent enemy.",
                effect:  null // Checked by CombatResolver.TryRampage (HasPassive)
            )},
            { PassiveIds.HelixBloodlust, new PassiveDefinition(
                passive: PassiveIds.HelixBloodlust,
                name:    "Bloodlust",
                rules:    "While below 50% HP, melee attacks deal +1 damage per 4 Helix Warrior levels.",
                effect:  null // Checked by CombatResolver.ExecuteAction (HasPassive): own damage-breakdown part
            )},
            { PassiveIds.HelixSavageMomentum, new PassiveDefinition(
                passive: PassiveIds.HelixSavageMomentum,
                name:    "Savage Momentum",
                rules:    "Each melee kill gives +1 attack, stacking up to +3. Lost at the end of a round with no melee kill.",
                effect:  null // Tracked on Unit (GainSavageMomentum / CheckSavageMomentum)
            )},
            { PassiveIds.HelixKillingBlow, new PassiveDefinition(
                passive: PassiveIds.HelixKillingBlow,
                name:    "Killing Blow",
                rules:    "Melee attacks against targets at 25% HP or below deal maximum damage (all damage dice).",
                effect:  null // Checked by CombatResolver.ExecuteAction (HasPassive): sets ctx.isMaximized
            )},
            { PassiveIds.HelixDevastatingCleave, new PassiveDefinition(
                passive: PassiveIds.HelixDevastatingCleave,
                name:    "Devastating Cleave",
                rules:    "Cleave and Rampage follow-up attacks deal one additional damage die.",
                effect:  null // Checked by CleaveEffect.DevastatingDice (HasPassive)
            )},
            // --- Helix Warrior Apex Predator Path ---
            { PassiveIds.HelixHuntingInstinct, new PassiveDefinition(
                passive: PassiveIds.HelixHuntingInstinct,
                name:    "Hunting Instinct",
                rules:    "Bonus melee damage against targets not currently in melee with any ally.",
                effect:  null // Conditional — scoped during Apex Predator action authoring
            )},
            { PassiveIds.HelixLethalTempo, new PassiveDefinition(
                passive: PassiveIds.HelixLethalTempo,
                name:    "Lethal Tempo",
                rules:    "Each consecutive attack against the same target this turn gains +1 to attack and damage, stacking up to 3.",
                effect:  null // State-tracking — scoped during Apex Predator action authoring
            )},
            { PassiveIds.HelixExposedWeakness, new PassiveDefinition(
                passive: PassiveIds.HelixExposedWeakness,
                name:    "Exposed Weakness",
                rules:    "Marked Prey targets take increased damage from all sources.",
                effect:  null // Applied via Mark Prey action — scoped during Apex Predator action authoring
            )},
            { PassiveIds.HelixAmbushStriker, new PassiveDefinition(
                passive: PassiveIds.HelixAmbushStriker,
                name:    "Ambush Striker",
                rules:    "Deal bonus damage on the opening strike of each combat.",
                effect:  null // Conditional on combat-start state — scoped during Apex Predator action authoring
            )},
            { PassiveIds.HelixApexSpeed, new PassiveDefinition(
                passive: PassiveIds.HelixApexSpeed,
                name:    "Apex Speed",
                rules:    "Move speed increases by 10 feet.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new StatBonusEffect(StatType.MoveSpeed, 2, PassiveIds.HelixApexSpeed, StatModifier.BonusType.Racial)
                })
            )},
            // --- Helix Warrior Iron Flesh Path ---
            { PassiveIds.HelixHardenedHide, new PassiveDefinition(
                passive: PassiveIds.HelixHardenedHide,
                name:    "Hardened Hide",
                rules:    "DR 2/—.",
                flavor:   "Your skin hardens into a natural armored surface.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new DamageReductionEffect(2)
                })
            )},
            { PassiveIds.HelixReactivePlating, new PassiveDefinition(
                passive: PassiveIds.HelixReactivePlating,
                name:    "Reactive Plating",
                rules:    "Enemies that hit you with a melee attack take minor damage.",
                effect:  null // Hooks into post-hit resolution — scoped during Iron Flesh action authoring
            )},
            { PassiveIds.HelixWoundSuppression, new PassiveDefinition(
                passive: PassiveIds.HelixWoundSuppression,
                name:    "Wound Suppression",
                rules:    "Ignore the first penalty die from wound effects each round.",
                effect:  null // Hooks into wound/debuff resolution — scoped during Iron Flesh action authoring
            )},
            { PassiveIds.HelixFortressBody, new PassiveDefinition(
                passive: PassiveIds.HelixFortressBody,
                name:    "Fortress Body",
                rules:    "Natural armor increases by 2 and critical threat range against you is reduced by 1.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new StatBonusEffect(StatType.NaturalArmor, 2, PassiveIds.HelixFortressBody, StatModifier.BonusType.Enhancement) //Enhancement: stacks with species natural armor
                })
            )},
            { PassiveIds.HelixUnbreakable, new PassiveDefinition(
                passive: PassiveIds.HelixUnbreakable,
                name:    "Unbreakable",
                rules:    "Once per encounter, cannot be reduced below 1 HP.",
                effect:  null // Same pattern as ResilienceEffect — scoped during Iron Flesh action authoring
            )},
            { PassiveIds.HelixLivingWall, new PassiveDefinition(
                passive: PassiveIds.HelixLivingWall,
                name:    "Living Wall",
                rules:    "Adjacent allies gain DR 1/— and +1 to Resolve saves while you are above 0 HP.",
                effect:  null // Aura — scoped during Iron Flesh action authoring
            )},
            { PassiveIds.JuggernautPassive, new PassiveDefinition(
                passive: PassiveIds.JuggernautPassive,
                name:    "Juggernaut",
                rules:    "Cannot be moved involuntarily by bull rush, knockback, or forced displacement unless the source is Large or larger. Ignores the first 5 feet of any forced movement that does bypass the immunity.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new JuggernautEffect()
                })
            )},
            { PassiveIds.LowLightVision, new PassiveDefinition(
                passive: PassiveIds.LowLightVision,
                name:    "Low-Light Vision",
                rules:    "Sees twice as far as baseline human in dim light. Retains color and detail.",
                effect:  null // Visual/detection flag — no stat effect currently implemented
            )},

            // --- Cryptian Species Traits ---
            { PassiveIds.CryptianEmpathicSense, new PassiveDefinition(
                passive: PassiveIds.CryptianEmpathicSense,
                name:    "Empathic Sense",
                rules:    "+2 species bonus on Perception and Sense Motive checks.",
                flavor:   "Cryptian biological sensitivity to emotional and behavioral cues operates independently of skill rank investment.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new StatBonusEffect(StatType.SkillPerception,   2, PassiveIds.CryptianEmpathicSense, StatModifier.BonusType.Racial),
                    new StatBonusEffect(StatType.SkillSenseMotive,  2, PassiveIds.CryptianEmpathicSense, StatModifier.BonusType.Racial),
                })
            )},

            { PassiveIds.CryptianSleepImmunity, new PassiveDefinition(
                passive: PassiveIds.CryptianSleepImmunity,
                name:    "Sleep Immunity",
                rules:    "Immune to sleep effects and forced unconsciousness powers.",
                effect:  new SimpleEffectSource(new List<StatusEffect> { new CryptianSleepImmunityEffect() })
            )},

            { PassiveIds.CryptianFocusSaveBonus, new PassiveDefinition(
                passive: PassiveIds.CryptianFocusSaveBonus,
                name:    "Cryptian Will",
                rules:    "+1 species bonus on Focus saves against mind-affecting psionic powers.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new ConditionalSaveBonusEffect(StatType.Focus, 1, EffectDescriptor.MindAffecting | EffectDescriptor.Psionic, PassiveIds.CryptianFocusSaveBonus, StatModifier.BonusType.Racial)
                })
            )},

            { PassiveIds.CryptianConcealedDetection, new PassiveDefinition(
                passive: PassiveIds.CryptianConcealedDetection,
                name:    "Concealed Detection",
                rules:    "Automatically makes a free Perception or Investigate check when passing within 5 ft of a " +
                         "concealed door, panel, or hidden passage, as if actively searching.",
                effect:  null // Triggered by movement resolver — no stat effect
            )},

            { PassiveIds.CryptianLightSensitivity, new PassiveDefinition(
                passive: PassiveIds.CryptianLightSensitivity,
                name:    "Light Sensitivity",
                rules:    "-1 penalty to all attack rolls and skill checks in bright light conditions.",
                effect:  null // Applied conditionally by lighting resolver — no persistent stat effect
            )},

            // --- Infiltrator Base Class Features ---
            { PassiveIds.InfiltratorSweep, new PassiveDefinition(
                passive: PassiveIds.InfiltratorSweep,
                name:    "Sweep",
                rules:    "At the start of each encounter, make a free Perception check with +4 bonus covering 30 ft. " +
                         "DC 10 reveals unconcealed threats, exits, and surveillance. Concealed elements are revealed " +
                         "if the check meets their Stealth result.",
                effect: null // Resolved by SweepResolver
            )},

            { PassiveIds.InfiltratorImprovedEvasion, new PassiveDefinition(
                passive: PassiveIds.InfiltratorImprovedEvasion,
                name:    "Improved Evasion",
                rules:    "On a successful Response save against an area effect, take no damage. " +
                         "On a failed save, take half damage. Requires light or no armor.",
                effect:  null // Checked during damage resolution — no persistent stat effect
            )},

            { PassiveIds.InfiltratorSkillMastery, new PassiveDefinition(
                passive: PassiveIds.InfiltratorSkillMastery,
                name:    "Skill Mastery",
                rules:    "Select 3 + COG modifier skills. You may always Take 10 on those skills even under pressure.",
                effect:  null // Tag checked by SkillResolver — selected skills stored via ChoiceNode
            )},

            { PassiveIds.InfiltratorWithoutATrace, new PassiveDefinition(
                passive: PassiveIds.InfiltratorWithoutATrace,
                name:    "Without a Trace",
                rules:   "Attempts to detect or track your use of Stealth, Acrobatics, Disable Device, Athletics, " +
                         "or Escape Artist suffer a −4 penalty.",
                effect:  null // Applies penalty to opposing checks — scoped during stealth/detection authoring
            )},

            { PassiveIds.InfiltratorImprovised, new PassiveDefinition(
                passive: PassiveIds.InfiltratorImprovised,
                name:    "Improvised Implements",
                rules:    "No penalty on improvised weapons, Athletics (Climb), or Disable Device checks without proper tools.",
                effect:  null // Removes penalty flags — checked by SkillResolver and CombatResolver
            )},

            { PassiveIds.InfiltratorImprovisedDmg, new PassiveDefinition(
                passive: PassiveIds.InfiltratorImprovisedDmg,
                name:    "Improvised Weapon Damage",
                rules:    "Improvised weapons deal damage as one size category larger.",
                effect:  null // Hooks into damage calculation — scoped during weapon damage authoring
            )},

            { PassiveIds.InfiltratorImprovedSweep, new PassiveDefinition(
                passive: PassiveIds.InfiltratorImprovedSweep,
                name:    "Improved Sweep",
                rules:    "Sweep now also reveals the relative threat level of each detected enemy — " +
                         "stronger, on par, or weaker by HD comparison.",
                effect: null // Resolved by SweepResolver
            )},

            // --- Infiltrator Ghost Path ---
            { PassiveIds.InfiltratorGhostShadowStep, new PassiveDefinition(
                passive: PassiveIds.InfiltratorGhostShadowStep,
                name:    "Shadow Step",
                rules:    "Moving through dim or no-light tiles does not trigger opportunity attacks.",
                effect:  null // Checked by OA resolution — scoped during M22 opportunity attack authoring
            )},

            { PassiveIds.InfiltratorGhostDeathBlow, new PassiveDefinition(
                passive: PassiveIds.InfiltratorGhostDeathBlow,
                name:    "Death Blow",
                rules:    "+2d6 damage on any attack against a target unaware of your position.",
                effect:  null // Conditional — checked during attack resolution against unaware targets
            )},

            { PassiveIds.InfiltratorGhostShadowStepII, new PassiveDefinition(
                passive: PassiveIds.InfiltratorGhostShadowStepII,
                name:    "Shadow Step II",
                rules:    "Shadow Step benefit extends to movement through partial cover tiles.",
                effect:  null // Extends Shadow Step flag — checked by OA resolution
            )},

            { PassiveIds.InfiltratorGhostPerfectStrike, new PassiveDefinition(
                passive: PassiveIds.InfiltratorGhostPerfectStrike,
                name:    "Perfect Strike",
                rules:    "Attacks made from stealth ignore all Defense bonuses granted by cover.",
                effect:  null // Checked during Defense calculation when attacker is hidden
            )},

            { PassiveIds.InfiltratorGhostAssassination, new PassiveDefinition(
                passive: PassiveIds.InfiltratorGhostAssassination,
                name:    "Assassination",
                rules:    "Kills made from stealth grant an immediate free Hide action.",
                effect:  null // Hooks into post-kill resolution — scoped during stealth authoring (M23)
            )},

            { PassiveIds.InfiltratorGhostShadowWalk, new PassiveDefinition(
                passive: PassiveIds.InfiltratorGhostShadowWalk,
                name:    "Shadow Walk",
                rules:    "Movement while hidden never triggers opportunity attacks.",
                effect:  null // Extends OA immunity to all movement while hidden — scoped during M22/M23
            )},

            { PassiveIds.InfiltratorGhostApotheosis, new PassiveDefinition(
                passive: PassiveIds.InfiltratorGhostApotheosis,
                name:    "Ghost Apotheosis",
                rules:    "Permanently hidden while not attacking or otherwise revealing position.",
                effect:  null // Persistent stealth state — scoped during M23 stealth authoring
            )},

            // --- Infiltrator Operative Path ---
            { PassiveIds.InfiltratorOperativeReadTheRoom, new PassiveDefinition(
                passive: PassiveIds.InfiltratorOperativeReadTheRoom,
                name:    "Read the Room",
                rules:    "Sweep triggers automatically at the start of every round, not just encounter start.",
                effect: null // Resolved by SweepResolver
            )},

            { PassiveIds.InfiltratorOperativeExploitOpening, new PassiveDefinition(
                passive: PassiveIds.InfiltratorOperativeExploitOpening,
                name:    "Exploit Opening",
                rules:    "+1d6 damage against targets that currently have an active debuff.",
                effect:  null // Conditional — checked during damage resolution
            )},

            { PassiveIds.InfiltratorOperativeTacticalBlind, new PassiveDefinition(
                passive: PassiveIds.InfiltratorOperativeTacticalBlind,
                name:    "Tactical Blind",
                rules:    "Sweep reveals the stealth positions of hidden enemies.",
                effect: null // Resolved by SweepResolver
            )},

            { PassiveIds.InfiltratorOperativeSurgicalPrecision, new PassiveDefinition(
                passive: PassiveIds.InfiltratorOperativeSurgicalPrecision,
                name:    "Surgical Precision",
                rules:    "Ignore the first 5 points of damage reduction on all attacks.",
                effect:  null // Checked during DR calculation — scoped during damage authoring
            )},

            { PassiveIds.InfiltratorOperativeControlTempo, new PassiveDefinition(
                passive: PassiveIds.InfiltratorOperativeControlTempo,
                name:    "Control the Tempo",
                rules:    "Applying a debuff to an enemy grants a free 5 ft step.",
                effect:  null // Hooks into debuff application — scoped during status effect authoring
            )},

            { PassiveIds.InfiltratorOperativeApotheosis, new PassiveDefinition(
                passive: PassiveIds.InfiltratorOperativeApotheosis,
                name:    "Operative Apotheosis",
                rules:    "All Operative debuffs may stack once per target.",
                effect:  null // Modifies debuff stacking rules — scoped during status effect authoring
            )},

            // --- Infiltrator Phantom Path ---
            { PassiveIds.InfiltratorPhantomBlurredPresence, new PassiveDefinition(
                passive: PassiveIds.InfiltratorPhantomBlurredPresence,
                name:    "Blurred Presence",
                rules:    "20% miss chance on all attacks against you.",
                effect:  new SimpleEffectSource(new List<StatusEffect> { new BlurredPresenceEffect() })
            )},

            { PassiveIds.InfiltratorPhantomEchoStep, new PassiveDefinition(
                passive: PassiveIds.InfiltratorPhantomEchoStep,
                name:    "Echo Step",
                rules:    "Leave a false position signature after each move action.",
                effect:  null // Detection misdirection — scoped during M23 stealth/detection authoring
            )},

            { PassiveIds.InfiltratorPhantomMindFog, new PassiveDefinition(
                passive: PassiveIds.InfiltratorPhantomMindFog,
                name:    "Mind Fog",
                rules:    "Enemies that fail a Focus save against your Phantom actions are Slowed for 1 round.",
                effect:  null // Applied on failed save — hooks into Phantom action resolution
            )},

            { PassiveIds.InfiltratorPhantomGhostwalk, new PassiveDefinition(
                passive: PassiveIds.InfiltratorPhantomGhostwalk,
                name:    "Ghostwalk",
                rules:    "Move through occupied tiles freely.",
                effect:  null // Overrides movement collision — scoped during MovementResolver authoring
            )},

            { PassiveIds.InfiltratorPhantomStrike, new PassiveDefinition(
                passive: PassiveIds.InfiltratorPhantomStrike,
                name:    "Phantom Strike",
                rules:    "Your attacks are treated as psionic for the purpose of bypassing physical damage reduction.",
                effect:  null // Attack type flag — checked during DR calculation
            )},

            { PassiveIds.InfiltratorPhantomApotheosis, new PassiveDefinition(
                passive: PassiveIds.InfiltratorPhantomApotheosis,
                name:    "Phantom Apotheosis",
                rules:    "Once per round, any one Phantom action may be used as a free action.",
                effect:  null // Action economy modifier — scoped during Phantom action authoring
            )},

            // --- Osteo Species Traits ---
            { PassiveIds.OsteoCombatConditioning, new PassiveDefinition(
                passive: PassiveIds.OsteoCombatConditioning,
                name:    "Combat Conditioning",
                rules:    "+1 species bonus on all attack rolls.",
                flavor:   "Instinctual aggression encoded in Osteo genetics.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new StatBonusEffect(StatType.BaseAttackBonus, 1, PassiveIds.OsteoCombatConditioning, StatModifier.BonusType.Racial)
                })
            )},

            { PassiveIds.OsteoSkeletalHardening, new PassiveDefinition(
                passive: PassiveIds.OsteoSkeletalHardening,
                name:    "Skeletal Hardening",
                rules:    "+1 species bonus on Resolve saves.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new StatBonusEffect(StatType.Resolve, 1, PassiveIds.OsteoSkeletalHardening, StatModifier.BonusType.Racial)
                })
            ) { flavorText = "Enhanced skeletal and metabolic resilience." }}, //M33: flavor split from the rules (step 18)

            { PassiveIds.OsteoAggressionAura, new PassiveDefinition(
                passive: PassiveIds.OsteoAggressionAura,
                name:    "Aggression Aura",
                rules:    "Fear effects with a sourceLevel greater than 0 but lower than this unit's level are blocked entirely.",
                flavor:   "Osteos do not register fear from lesser threats.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new AggressionAuraEffect()
                })
            )},

            // --- Dreadnought Base Class Features ---
            { PassiveIds.DreadnoughtFearless, new PassiveDefinition(
                passive: PassiveIds.DreadnoughtFearless,
                name:    "Fearless",
                rules:    "Immune to all fear effects. Shaken, Frightened, and Panicked cannot be applied by any source.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new DreadnoughtFearlessEffect()
                })
            )},

            { PassiveIds.DreadnoughtStability, new PassiveDefinition(
                passive: PassiveIds.DreadnoughtStability,
                name:    "Stability",
                rules:    "+4 bonus on all checks to resist being tripped, overrun, knocked prone, or pushed back by bull rush. " +
                         "Bastion path level 12 upgrades this to full forced movement immunity.",
                effect:  null // Flag checked by forced movement resolver — no persistent stat effect
            )},

            { PassiveIds.DreadnoughtUnhindered, new PassiveDefinition(
                passive: PassiveIds.DreadnoughtUnhindered,
                name:    "Unhindered",
                rules:    "Armor worn by this unit has its armor check penalty reduced by 2 (minimum 0).",
                effect:  null // Applied during armor equip evaluation — no persistent stat effect
            )},

            { PassiveIds.DreadnoughtSteamroller, new PassiveDefinition(
                passive: PassiveIds.DreadnoughtSteamroller,
                name:    "Steamroller",
                rules:    "May attempt overrun without moving first. Gain +2 on trip checks when the target braces against the overrun.",
                effect:  null // Checked by forced movement resolver — no persistent stat effect
            )},

            { PassiveIds.DreadnoughtKnockdown, new PassiveDefinition(
                passive: PassiveIds.DreadnoughtKnockdown,
                name:    "Knockdown",
                rules:    "On any melee hit where Power modifier applies to damage, the target must make a Resolve save " +
                         "(DC equal to damage dealt) or fall prone.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new DreadnoughtKnockdownEffect()
                })
            )},

            { PassiveIds.DreadnoughtHeavyArtillery, new PassiveDefinition(
                passive: PassiveIds.DreadnoughtHeavyArtillery,
                name:    "Heavy Artillery",
                rules:    "All weapons are treated as one size category smaller for the purpose of one-hand wield requirements. " +
                         "Two-handed weapons may be wielded in one hand.",
                effect:  null // Checked by weapon equip and attack resolution — no persistent stat effect
            )},

            { PassiveIds.DreadnoughtMasterDefender, new PassiveDefinition(
                passive: PassiveIds.DreadnoughtMasterDefender,
                name:    "Master Defender",
                rules:    "Gain a Defense bonus when fighting defensively (+2) or taking total defense (+2/+4/+6 scaling with " +
                         "class level at levels 4/7/10). Requires medium, heavy, or powered armor. " +
                         "Bastion path level 13 removes the stance requirement.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new DreadnoughtMasterDefenderEffect()
                })
            )},

            // --- Dreadnought Bastion Path ---
            { PassiveIds.BastionDR2, new PassiveDefinition(
                passive: PassiveIds.BastionDR2,
                name:    "Damage Reduction 2/—",
                rules:    "DR 2/—.",
                flavor:   "Your physical mass and conditioning absorb incoming damage.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new DamageReductionEffect(2)
                })
            )},

            { PassiveIds.BastionDR4, new PassiveDefinition(
                passive: PassiveIds.BastionDR4,
                name:    "Damage Reduction 4/—",
                rules:    "DR 4/—.",
                flavor:   "Reinforced physique.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new DamageReductionEffect(4)
                })
            )},

            { PassiveIds.BastionDR6, new PassiveDefinition(
                passive: PassiveIds.BastionDR6,
                name:    "Damage Reduction 6/—",
                rules:    "DR 6/—.",
                flavor:   "Exceptional physical resilience.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new DamageReductionEffect(6)
                })
            )},

            { PassiveIds.BastionDR8, new PassiveDefinition(
                passive: PassiveIds.BastionDR8,
                name:    "Damage Reduction 8/—",
                rules:    "DR 8/—.",
                flavor:   "Apotheosis-level physical endurance.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new DamageReductionEffect(8)
                })
            )},

            { PassiveIds.BastionAnchored, new PassiveDefinition(
                passive: PassiveIds.BastionAnchored,
                name:    "Anchored",
                rules:    "Immune to all forced movement. Stability bonus increases to +8. " +
                         "No bull rush, knockback, or displacement can move this unit.",
                effect:  null // Flag checked by forced movement resolver — supersedes DreadnoughtStability
            )},

            { PassiveIds.BastionMasterDefenderAlways, new PassiveDefinition(
                passive: PassiveIds.BastionMasterDefenderAlways,
                name:    "Master Defender (Always On)",
                rules:    "Master Defender bonus applies regardless of stance. " +
                         "No longer requires fighting defensively or total defense.",
                effect:  null // Flag read by DreadnoughtMasterDefenderEffect.GetStatModifiers
            )},

            { PassiveIds.BastionProtectiveAura, new PassiveDefinition(
                passive: PassiveIds.BastionProtectiveAura,
                name:    "Protective Aura",
                rules:    "Adjacent allies gain +2 Defense bonus while you are above 0 HP. " +
                         "Bastion Apotheosis extends this to all allies within 6 tiles.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new BastionProtectiveAuraEffect()
                })
            )},

            { PassiveIds.BastionFortress, new PassiveDefinition(
                passive: PassiveIds.BastionFortress,
                name:    "Fortress",
                rules:    "Master Defender bonus doubles when fighting defensively.",
                effect:  null // Read by DreadnoughtMasterDefenderEffect — doubles bonus when stance active
            )},

            { PassiveIds.BastionLastStand, new PassiveDefinition(
                passive: PassiveIds.BastionLastStand,
                name:    "Last Stand",
                rules:    "Once per combat, when you would be reduced to 0 HP or below, you instead remain at 1 HP for 1 round.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new BastionLastStandEffect()
                })
            )},

            { PassiveIds.BastionApotheosis, new PassiveDefinition(
                passive: PassiveIds.BastionApotheosis,
                name:    "Bastion Apotheosis",
                rules:    "DR increases to 8/—. Protective Aura extends to all allies within 6 tiles.",
                effect:  null // DR delivered by BastionDR8; aura range handled by BastionProtectiveAuraEffect
            )},

            // --- Dreadnought Juggernaut Path ---
            { PassiveIds.JuggernautShockwave, new PassiveDefinition(
                passive: PassiveIds.JuggernautShockwave,
                name:    "Shockwave",
                rules:    "Knockdown now applies to all enemies adjacent to the primary target on proc. " +
                         "All adjacent enemies must make the same Resolve save.",
                effect:  null // Extends DreadnoughtKnockdownEffect — checked by resolver when passive is present
            )},

            { PassiveIds.JuggernautMomentum, new PassiveDefinition(
                passive: PassiveIds.JuggernautMomentum,
                name:    "Momentum",
                rules:    "Each consecutive melee attack against the same target this combat deals +1 cumulative bonus damage, " +
                         "stacking without limit.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new JuggernautMomentumEffect()
                })
            )},

            { PassiveIds.JuggernautCriticalMass, new PassiveDefinition(
                passive: PassiveIds.JuggernautCriticalMass,
                name:    "Critical Mass",
                rules:    "Melee critical hits force a Knockdown save at +5 DC bonus.",
                effect:  null // Checked by crit resolution — hooks into attack resolution when crits are implemented
            )},

            { PassiveIds.JuggernautRampage, new PassiveDefinition(
                passive: PassiveIds.JuggernautRampage,
                name:    "Rampage",
                rules:    "A killing melee blow grants one immediate free melee attack against an adjacent enemy.",
                effect:  null // Hooks into HandleUnitDeath — same pattern as FrightfulPresenceEffect
            )},

            { PassiveIds.JuggernautAbilitySurgeUpgrade, new PassiveDefinition(
                passive: PassiveIds.JuggernautAbilitySurgeUpgrade,
                name:    "Ability Surge Upgrade",
                rules:    "Ability Surge Power bonus increases to +10.",
                effect:  null // Flag read by AbilitySurge action factory — no persistent stat effect
            )},

            { PassiveIds.JuggernautApotheosis, new PassiveDefinition(
                passive: PassiveIds.JuggernautApotheosis,
                name:    "Juggernaut Apotheosis",
                rules:    "Ability Surge becomes permanent and always active. Cannot be knocked prone by any source.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new JuggernautApotheosisEffect()
                })
            )},

            // --- Dreadnought Artillerist Path ---
            { PassiveIds.ArtilleristSiegeTraining, new PassiveDefinition(
                passive: PassiveIds.ArtilleristSiegeTraining,
                name:    "Siege Training",
                rules:    "Heavy Artillery extends to all weapon categories. " +
                         "Two-handed heavy weapons are treated as one-handed.",
                effect:  null // Extends DreadnoughtHeavyArtillery flag — checked by weapon resolver
            )},

            { PassiveIds.ArtilleristBrace, new PassiveDefinition(
                passive: PassiveIds.ArtilleristBrace,
                name:    "Brace",
                rules:    "Attacks made from a stationary position (no movement this turn) gain +1 to attack rolls " +
                         "and +2 to damage rolls.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new ArtilleristBraceEffect()
                })
            )},

            { PassiveIds.ArtilleristHeavyArtilleristCaliber, new PassiveDefinition(
                passive: PassiveIds.ArtilleristHeavyArtilleristCaliber,
                name:    "Heavy Caliber",
                rules:    "Ranged weapon damage dice increase by one step (d6→d8, d8→d10, etc.).",
                effect:  null // Applied during damage initialization — hooks into RollBaseDamage
            )},

            { PassiveIds.ArtilleristFortifiedPosition, new PassiveDefinition(
                passive: PassiveIds.ArtilleristFortifiedPosition,
                name:    "Fortified Position",
                rules:    "When stationary for a full round, gain DR 2/— and +4 Defense until your next movement.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new ArtilleristFortifiedPositionEffect()
                })
            )},

            // --- Radix Species Traits ---
            { PassiveIds.RadixStability, new PassiveDefinition(
                passive: PassiveIds.RadixStability,
                name:    "Stability",
                rules:    "+4 species bonus on checks to resist bull rush and trip attempts while standing on the ground.",
                effect:  null // No StatType for bull rush/trip resistance yet — stub until M22
            )},

            { PassiveIds.RadixToxinResilience, new PassiveDefinition(
                passive: PassiveIds.RadixToxinResilience,
                name:    "Toxin Resilience",
                rules:    "+2 species bonus on Resolve saves against poisons, drugs, and toxins.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new ConditionalSaveBonusEffect(StatType.Resolve, 2, EffectDescriptor.Poison, PassiveIds.RadixToxinResilience, StatModifier.BonusType.Racial)
                })
            )},

            { PassiveIds.RadixPsionicResilience, new PassiveDefinition(
                passive: PassiveIds.RadixPsionicResilience,
                name:    "Psionic Resilience",
                rules:    "+2 species bonus on Focus saves against psionic powers and effects.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new ConditionalSaveBonusEffect(StatType.Focus, 2, EffectDescriptor.Psionic, PassiveIds.RadixPsionicResilience, StatModifier.BonusType.Racial)
                })
            )},

            { PassiveIds.RadixStructuralIntuition, new PassiveDefinition(
                passive: PassiveIds.RadixStructuralIntuition,
                name:    "Structural Intuition",
                rules:    "Free Investigate check (DC 15) when passing within 10 feet of structural weaknesses, hidden engineering features, unusual construction, or concealed passages in built environments.",
                effect:  null // Tile-adjacency hook not yet implemented — stub until detection system is in place
            )},

            { PassiveIds.RadixRepairAptitude, new PassiveDefinition(
                passive: PassiveIds.RadixRepairAptitude,
                name:    "Repair Aptitude",
                rules:    "+2 species bonus on Repair checks.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new StatBonusEffect(StatType.SkillRepair, 2, PassiveIds.RadixRepairAptitude, StatModifier.BonusType.Racial)
                })
            )},

            { PassiveIds.RadixDarkvision, new PassiveDefinition(
                passive: PassiveIds.RadixDarkvision,
                name:    "Darkvision",
                rules:    "Can see in total darkness up to 60 feet. Vision is black and white only.",
                effect:  null // Stub — darkvision is mechanically distinct from low-light vision; hook pending lighting system
            )},

            // --- Field Medic Base Class Features ---
            { PassiveIds.FieldMedicMedicalSpecialist1, new PassiveDefinition(
                passive: PassiveIds.FieldMedicMedicalSpecialist1,
                name:    "Medical Specialist",
                rules:    "+1 competence bonus on all Treat Injury checks.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new StatBonusEffect(StatType.SkillTreatInjury, 1,
                        PassiveIds.FieldMedicMedicalSpecialist1, StatModifier.BonusType.Competence)
                })
            )},

            { PassiveIds.FieldMedicMedicalSpecialist2, new PassiveDefinition(
                passive: PassiveIds.FieldMedicMedicalSpecialist2,
                name:    "Medical Specialist",
                rules:    "+2 competence bonus on all Treat Injury checks.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new StatBonusEffect(StatType.SkillTreatInjury, 2,
                        PassiveIds.FieldMedicMedicalSpecialist2, StatModifier.BonusType.Competence)
                })
            )},

            { PassiveIds.FieldMedicMedicalSpecialist3, new PassiveDefinition(
                passive: PassiveIds.FieldMedicMedicalSpecialist3,
                name:    "Medical Specialist",
                rules:    "+3 competence bonus on all Treat Injury checks.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new StatBonusEffect(StatType.SkillTreatInjury, 3,
                        PassiveIds.FieldMedicMedicalSpecialist3, StatModifier.BonusType.Competence)
                })
            )},

            { PassiveIds.FieldMedicExpertHealer, new PassiveDefinition(
                passive: PassiveIds.FieldMedicExpertHealer,
                name:    "Expert Healer",
                rules:    "Successful Treat Injury heals restore additional HP equal to the healer's Field Medic class level.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new FieldMedicExpertHealerEffect()
                })
            )},

            { PassiveIds.FieldMedicMedicalMastery, new PassiveDefinition(
                passive: PassiveIds.FieldMedicMedicalMastery,
                name:    "Medical Mastery",
                rules:    "May always Take 10 on Treat Injury checks regardless of stress or distractions.",
                effect:  null // CanTakeTen hook not yet implemented in SkillCheckExecutor — stub consistent with InfiltratorSkillMastery
            )},

            // --- Field Medic Trauma Surgeon Path ---
            { PassiveIds.TSExtendedWindow, new PassiveDefinition(
                passive: PassiveIds.TSExtendedWindow,
                name:    "Extended Window",
                rules:    "Minor Medical Miracle window extends to 1 minute (6 rounds).",
                effect:  null // Flag read by MinorMedicalMiracleEffect — stub until effect reads passive list
            )},

            { PassiveIds.TSTriageProtocol, new PassiveDefinition(
                passive: PassiveIds.TSTriageProtocol,
                name:    "Triage Protocol",
                rules:    "At encounter start, automatically identifies all wounded allies in priority order by HP percentage.",
                effect:  null // Sweep-style passive — hooks into combat start initialization; deferred to UI pass (M27)
            )},

            { PassiveIds.TSExpertHealerUpgrade, new PassiveDefinition(
                passive: PassiveIds.TSExpertHealerUpgrade,
                name:    "Expert Healer (Upgraded)",
                rules:    "Expert Healer bonus increases to class level + INS modifier (was class level alone).",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new TSExpertHealerUpgradeEffect()
                })
            )},

            { PassiveIds.TSSteadyHands, new PassiveDefinition(
                passive: PassiveIds.TSSteadyHands,
                name:    "Steady Hands",
                rules:    "Treat Injury checks are never subject to circumstance penalties from combat, movement, or environmental conditions.",
                effect:  null // Circumstance penalty system not yet implemented — stub consistent with MedicalMastery
            )},

            { PassiveIds.TSMedicalSpecialist4, new PassiveDefinition(
                passive: PassiveIds.TSMedicalSpecialist4,
                name:    "Medical Specialist",
                rules:    "+4 competence bonus on all Treat Injury checks.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new StatBonusEffect(StatType.SkillTreatInjury, 4,
                        PassiveIds.TSMedicalSpecialist4, StatModifier.BonusType.Competence)
                })
            )},

            { PassiveIds.TSMedicalSpecialist5, new PassiveDefinition(
                passive: PassiveIds.TSMedicalSpecialist5,
                name:    "Medical Specialist",
                rules:    "+5 competence bonus on all Treat Injury checks.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new StatBonusEffect(StatType.SkillTreatInjury, 5,
                        PassiveIds.TSMedicalSpecialist5, StatModifier.BonusType.Competence)
                })
            )},

            { PassiveIds.TSExtendedMiracle, new PassiveDefinition(
                passive: PassiveIds.TSExtendedMiracle,
                name:    "Extended Miracle",
                rules:    "Medical Miracle window extends to 10 minutes (60 rounds). DC reduced to 35.",
                effect:  null // Flag read by MedicalMiracleEffect — stub until effect reads passive list
            )},

            { PassiveIds.TSSurgeonApotheosis, new PassiveDefinition(
                passive: PassiveIds.TSSurgeonApotheosis,
                name:    "Surgeon Apotheosis",
                rules:    "Medical Miracle DC reduced to 25. On success, restored HP is maximized (no roll — full max HP).",
                effect:  null // Flag read by MedicalMiracleEffect — stub until effect reads passive list
            )},

            // --- Field Medic Combat Medic Path ---
            { PassiveIds.CMCombatTriage, new PassiveDefinition(
                passive: PassiveIds.CMCombatTriage,
                name:    "Combat Triage",
                rules:    "Treat Injury and Heal Ally actions cost a Move action instead of a Standard action.",
                effect:  null // Action category override — requires ActionDefinition to be mutable per-unit or
                              // a resolver-side check. Deferred to action economy pass; stub for now.
            )},

            { PassiveIds.CMTacticalPositioning, new PassiveDefinition(
                passive: PassiveIds.CMTacticalPositioning,
                name:    "Tactical Positioning",
                rules:    "Does not provoke opportunity attacks when moving to or treating a wounded ally.",
                effect:  null // AoO system not yet implemented — stub consistent with M22 scope
            )},

            { PassiveIds.CMUnderFire, new PassiveDefinition(
                passive: PassiveIds.CMUnderFire,
                name:    "Under Fire",
                rules:    "Can Take 10 on Treat Injury even while taking fire. Extends Medical Mastery.",
                effect:  null // CanTakeTen hook not yet implemented — stub consistent with MedicalMastery
            )},

            { PassiveIds.CMSuppressiveCare, new PassiveDefinition(
                passive: PassiveIds.CMSuppressiveCare,
                name:    "Suppressive Care",
                rules:    "When Harvey treats an ally, that ally gains +2 Defense until the start of Harvey's next turn.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new CMSuppressiveCareEffect()
                })
            )},

            { PassiveIds.CMMedicalSpecialist4, new PassiveDefinition(
                passive: PassiveIds.CMMedicalSpecialist4,
                name:    "Medical Specialist",
                rules:    "+4 competence bonus on all Treat Injury checks.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new StatBonusEffect(StatType.SkillTreatInjury, 4,
                        PassiveIds.CMMedicalSpecialist4, StatModifier.BonusType.Competence)
                })
            )},

            { PassiveIds.CMMedicalSpecialist5, new PassiveDefinition(
                passive: PassiveIds.CMMedicalSpecialist5,
                name:    "Medical Specialist",
                rules:    "+5 competence bonus on all Treat Injury checks.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new StatBonusEffect(StatType.SkillTreatInjury, 5,
                        PassiveIds.CMMedicalSpecialist5, StatModifier.BonusType.Competence)
                })
            )},

            // --- Field Medic Field Pharmacist Path ---
            { PassiveIds.FPCompoundExpertise, new PassiveDefinition(
                passive: PassiveIds.FPCompoundExpertise,
                name:    "Compound Expertise",
                rules:    "Pharmaceutical items Harvey applies have their effect duration doubled.",
                effect:  null // Duration doubling requires buff system to expose duration as a modifiable value.
                              // Stub until buff duration architecture is formalized.
            )},

            { PassiveIds.FPAntitoxinProtocol, new PassiveDefinition(
                passive: PassiveIds.FPAntitoxinProtocol,
                name:    "Antitoxin Protocol",
                rules:    "Successful Treat Injury checks also remove one active poison or toxin status from the target.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new FPAntitoxinProtocolEffect()
                })
            )},

            { PassiveIds.FPCompoundStim, new PassiveDefinition(
                passive: PassiveIds.FPCompoundStim,
                name:    "Compound Stim",
                rules:    "Stim Injection now grants +2 to two stats simultaneously.",
                effect:  null // Flag read by FPStimInjectionEffect — stub until stim action is implemented
            )},

            { PassiveIds.FPOverdose, new PassiveDefinition(
                passive: PassiveIds.FPOverdose,
                name:    "Overdose",
                rules:    "When a stim is applied to an already-stimmed ally, the second stim grants +1 bonus instead of overwriting.",
                effect:  null // Stacking logic for stim effects — deferred to stim action implementation
            )},

            { PassiveIds.FPPharmacologicalMastery, new PassiveDefinition(
                passive: PassiveIds.FPPharmacologicalMastery,
                name:    "Pharmacological Mastery",
                rules:    "Immune to all poison, drug, and toxin effects.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new FPPharmacologicalMasteryEffect()
                })
            )},

            { PassiveIds.FPMedicalSpecialist4, new PassiveDefinition(
                passive: PassiveIds.FPMedicalSpecialist4,
                name:    "Medical Specialist",
                rules:    "+4 competence bonus on all Treat Injury checks.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new StatBonusEffect(StatType.SkillTreatInjury, 4,
                        PassiveIds.FPMedicalSpecialist4, StatModifier.BonusType.Competence)
                })
            )},

            { PassiveIds.FPMedicalSpecialist5, new PassiveDefinition(
                passive: PassiveIds.FPMedicalSpecialist5,
                name:    "Medical Specialist",
                rules:    "+5 competence bonus on all Treat Injury checks.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new StatBonusEffect(StatType.SkillTreatInjury, 5,
                        PassiveIds.FPMedicalSpecialist5, StatModifier.BonusType.Competence)
                })
            )},

            // --- Phytonian Species Traits ---
            { PassiveIds.PhytonianPsionicAwareness, new PassiveDefinition(
                passive: PassiveIds.PhytonianPsionicAwareness,
                name:    "Psionic Awareness",
                rules:    "+2 species bonus on Focus saves against mind-affecting psionic powers.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new ConditionalSaveBonusEffect(StatType.Focus, 2, EffectDescriptor.MindAffecting | EffectDescriptor.Psionic,
                        PassiveIds.PhytonianPsionicAwareness, StatModifier.BonusType.Racial)
                })
            )},

            { PassiveIds.PhytonianEmpathicSenses, new PassiveDefinition(
                passive: PassiveIds.PhytonianEmpathicSenses,
                name:    "Empathic Senses",
                rules:    "+2 species bonus on Perception and Sense Motive checks.",
                effect:  new SimpleEffectSource(new List<StatusEffect>
                {
                    new StatBonusEffect(StatType.SkillPerception,  2, PassiveIds.PhytonianEmpathicSenses, StatModifier.BonusType.Racial),
                    new StatBonusEffect(StatType.SkillSenseMotive, 2, PassiveIds.PhytonianEmpathicSenses, StatModifier.BonusType.Racial),
                })
            )},

            { PassiveIds.PhytonianSleepImmunity, new PassiveDefinition(
                passive: PassiveIds.PhytonianSleepImmunity,
                name:    "Sleep Immunity",
                rules:    "Immune to sleep effects and forced unconsciousness.",
                flavor:   "Phytonians enter a passive cognitive rest state rather than sleeping.",
                effect:  new SimpleEffectSource(new List<StatusEffect> { new PhytonianSleepImmunityEffect() })
            )},

            { PassiveIds.PhytonianConcealedPassage, new PassiveDefinition(
                passive: PassiveIds.PhytonianConcealedPassage,
                name:    "Concealed Passage",
                rules:    "Automatically makes a free Perception or Investigate check when passing within 5 ft of a " +
                         "concealed door, hatch, or hidden passage.",
                effect:  null // Triggered by movement resolver — no stat effect (same stub status as CryptianConcealedDetection)
            )},

            { PassiveIds.TelepathCombatManifestation, new PassiveDefinition(
                passive: PassiveIds.TelepathCombatManifestation,
                name:    "Combat Manifestation",
                rules:    "+4 bonus on concentration checks made to manifest defensively.",
                effect:  null // Checked by ConcentrationManager.RequestDefensiveCheck
            )},

            { PassiveIds.TelepathMaximizePower, new PassiveDefinition(
                passive: PassiveIds.TelepathMaximizePower,
                name:    "Maximize Power",
                rules:    "Spend 6 additional power points to manifest a power at maximum effect: every variable " +
                         "die rolls its highest value.",
                effect:  null // Toggled per action (CombatAction.maximize); checked by ActionValidator
            )},

            { PassiveIds.EmpathCrowdRead, new PassiveDefinition(
                passive: PassiveIds.EmpathCrowdRead,
                name:    "Crowd Read",
                rules:    "Every opposing unit Anyha can see is fully assessed: Full awareness at encounter start " +
                         "and on first detection, with no knowledge check.",
                effect:  null // Checked by AwarenessManager.Evaluate
            )},

            { PassiveIds.EmpathResonance, new PassiveDefinition(
                passive: PassiveIds.EmpathResonance,
                name:    "Resonance",
                rules:    "Successful Charm Person and Suggestion durations are extended by 1 round per Presence modifier.",
                effect:  null // Deferred: Charm Person / Suggestion are stubs; completed in the full power pass
            )},

            { PassiveIds.EmpathEmotionalAnchor, new PassiveDefinition(
                passive: PassiveIds.EmpathEmotionalAnchor,
                name:    "Emotional Anchor",
                rules:    "Mind-affecting powers Anyha manifests cannot be dispelled or ended by damage to the target.",
                effect:  null // Deferred: no damage-ends-effect or dispel hooks yet (Negate Psionics is a stub).
                              // When added, those hooks skip MindAffecting effects whose source has this passive
            )},

            { PassiveIds.EmpathPerfectRead, new PassiveDefinition(
                passive: PassiveIds.EmpathPerfectRead,
                name:    "Perfect Read",
                rules:    "Anyha cannot be surprised and always acts in surprise rounds.",
                effect:  null // Deferred: surprise rounds are player-only; checked when enemy ambushes are added
            )},

            { PassiveIds.EmpathApotheosis, new PassiveDefinition(
                passive: PassiveIds.EmpathApotheosis,
                name:    "Empath Apotheosis",
                rules:    "Anyha has Full awareness of every opposing unit within 60 ft., refreshed every round, " +
                         "including exact HP and emotional state.",
                effect:  null // Applied by AwarenessManager.ApplyApotheosis; HP/emotion display deferred to UI
            )},

            { PassiveIds.EmpathAuraOfCalm, new PassiveDefinition(
                passive: PassiveIds.EmpathAuraOfCalm,
                name:    "Aura of Calm",
                rules:    "While Anyha is conscious, fear conditions (Shaken, Frightened, Panicked) on her and allies " +
                         "within 30 ft. are suppressed. Their durations keep running; any that remain return when " +
                         "the ally leaves the aura or Anyha falls unconscious.",
                effect:  null // Resolved by AuraOfCalm.Suppresses (Unit.IsSuppressed)
            )},
            
            { PassiveIds.InquisitorDeepScan, new PassiveDefinition(
                passive: PassiveIds.InquisitorDeepScan,
                name:    "Deep Scan",
                rules:    "Detect Thoughts reveals three layers of thought at once: surface thoughts, recent memory and intent.",
                effect:  null // Deferred: Detect Thoughts information layers come with the full power pass
            )},

            { PassiveIds.InquisitorRemoteAwareness, new PassiveDefinition(
                passive: PassiveIds.InquisitorRemoteAwareness,
                name:    "Remote Awareness",
                rules:    "Clairaudience/Clairvoyance range doubles and needs no concentration to maintain.",
                effect:  null // Deferred: Clairaudience/Clairvoyance behavior comes with the full power pass
            )},

            { PassiveIds.InquisitorMindwipeUpgrade, new PassiveDefinition(
                passive: PassiveIds.InquisitorMindwipeUpgrade,
                name:    "Mindwipe Mastery",
                rules:    "Mindwipe removes up to 24 hours of memory (instead of 1 hour) and its save DC improves.",
                effect:  null // Deferred: Mindwipe memory removal and the DC increase come with the full power pass
            )},

            { PassiveIds.InquisitorStrategicIntelligence, new PassiveDefinition(
                passive: PassiveIds.InquisitorStrategicIntelligence,
                name:    "Strategic Intelligence",
                rules:    "A full round of Clairaudience/Clairvoyance viewing reveals a target's attributes, equipped " +
                         "items and known powers.",
                effect:  null // Deferred: likely an AwarenessManager raise once Clairaudience/Clairvoyance exists
            )},

            { PassiveIds.InquisitorApotheosis, new PassiveDefinition(
                passive: PassiveIds.InquisitorApotheosis,
                name:    "Inquisitor Apotheosis",
                rules:    "Anyha permanently maintains one Detect Thoughts and one Clairaudience/Clairvoyance at once, " +
                         "with no power point cost.",
                effect:  null // Deferred: free, permanent maintenance comes with the full power pass
            )},

            { PassiveIds.DominatorCascadingDomination, new PassiveDefinition(
                passive: PassiveIds.DominatorCascadingDomination,
                name:    "Cascading Domination",
                rules:    "When Anyha dominates a target, its allies within 15 ft. must make a Focus save or become Shaken.",
                effect:  null // Deferred: needs Domination behavior (full power pass)
            )},

            { PassiveIds.DominatorPsionicPuppeteer, new PassiveDefinition(
                passive: PassiveIds.DominatorPsionicPuppeteer,
                name:    "Psionic Puppeteer",
                rules:    "Dominated targets can be directed to take any action, not only attacks.",
                effect:  null // Deferred: needs Domination behavior (full power pass)
            )},

            { PassiveIds.DominatorIndomitableWill, new PassiveDefinition(
                passive: PassiveIds.DominatorIndomitableWill,
                name:    "Indomitable Will",
                rules:    "Anyha's mind-affecting powers ignore the first 5 points of power resistance.",
                effect:  null // Deferred: needs a penetration bonus hook in PsionicResistanceCalculator
            )},

            { PassiveIds.DominatorPermanentSuggestion, new PassiveDefinition(
                passive: PassiveIds.DominatorPermanentSuggestion,
                name:    "Permanent Suggestion",
                rules:    "Once per combat, a Suggestion lasts indefinitely, until the target acts against it.",
                effect:  null // Deferred: needs Suggestion behavior (full power pass)
            )},

            { PassiveIds.DominatorApotheosis, new PassiveDefinition(
                passive: PassiveIds.DominatorApotheosis,
                name:    "Dominator Apotheosis",
                rules:    "Once per combat, Domination costs 0 power points and the target gets no saving throw.",
                effect:  null // Deferred: needs Domination behavior (full power pass)
            )},
        };

    public static PassiveDefinition Get(string passiveId)
    {
        if (Definitions.TryGetValue(passiveId, out var def))
            return def;

        UnityEngine.Debug.LogWarning($"PassiveDatabase: '{passiveId}' not found.");
        return null;
    }

    //Upgrade tiers that replace a lower tier: higher tier -> the tier it replaces. The Detail panel lists only the
    //highest tier unlocked. Upgrades that add to the lower tier (Hardened Chassis, Signal Scramble, Shadow Step) stay out
    public static readonly Dictionary<string, string> Replaces = new Dictionary<string, string>
    {
        { PassiveIds.NeuralAcuity2, PassiveIds.NeuralAcuity1 },
        { PassiveIds.NeuralAcuity3, PassiveIds.NeuralAcuity2 },
        { PassiveIds.SubdermalWeave2, PassiveIds.SubdermalWeave1 },
        { PassiveIds.TacticalUplink2, PassiveIds.TacticalUplink1 },
        { PassiveIds.HelixRapidHealingEnhanced, PassiveIds.HelixRapidHealing },
        { PassiveIds.HelixRapidHealingImproved, PassiveIds.HelixRapidHealingEnhanced },
        { PassiveIds.HelixRapidHealingGreater, PassiveIds.HelixRapidHealingImproved },
        { PassiveIds.HelixEnhancedMusculatureEnhanced, PassiveIds.HelixEnhancedMusculature },
        { PassiveIds.HelixEnhancedMusculatureImproved, PassiveIds.HelixEnhancedMusculatureEnhanced },
        { PassiveIds.HelixEnhancedMusculatureGreater, PassiveIds.HelixEnhancedMusculatureImproved },
        { PassiveIds.HelixAdrenalineSurgeEnhanced, PassiveIds.HelixAdrenalineSurge },
        { PassiveIds.HelixAdrenalFrenzy, PassiveIds.HelixAdrenalineSurgeEnhanced },
        { PassiveIds.HelixAdrenalFrenzyGreater, PassiveIds.HelixAdrenalFrenzy },
        { PassiveIds.BastionDR4, PassiveIds.BastionDR2 },
        { PassiveIds.BastionDR6, PassiveIds.BastionDR4 },
        { PassiveIds.BastionDR8, PassiveIds.BastionDR6 },
        { PassiveIds.FieldMedicMedicalSpecialist2, PassiveIds.FieldMedicMedicalSpecialist1 },
        { PassiveIds.FieldMedicMedicalSpecialist3, PassiveIds.FieldMedicMedicalSpecialist2 },
        { PassiveIds.TSMedicalSpecialist4, PassiveIds.FieldMedicMedicalSpecialist3 },
        { PassiveIds.TSMedicalSpecialist5, PassiveIds.TSMedicalSpecialist4 },
        { PassiveIds.CMMedicalSpecialist4, PassiveIds.FieldMedicMedicalSpecialist3 },
        { PassiveIds.CMMedicalSpecialist5, PassiveIds.CMMedicalSpecialist4 },
        { PassiveIds.FPMedicalSpecialist4, PassiveIds.FieldMedicMedicalSpecialist3 },
        { PassiveIds.FPMedicalSpecialist5, PassiveIds.FPMedicalSpecialist4 },
    };

    //True if 'higher' is an upgrade of 'lower', directly or through a chain of tiers
    public static bool Supersedes(string higher, string lower)
    {
        while (higher != null && Replaces.TryGetValue(higher, out string replaced))
        {
            if (replaced == lower) return true;
            higher = replaced;
        }
        return false;
    }
}
