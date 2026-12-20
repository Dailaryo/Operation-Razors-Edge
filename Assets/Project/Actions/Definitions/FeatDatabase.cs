using UnityEngine;
using System.Collections.Generic;

public static class FeatDatabase
{
    public static Dictionary<string, FeatDefinition> Definitions =
        new Dictionary<string, FeatDefinition>()
        {
            //Combat Feats
            {FeatIds.PowerAttack, new FeatDefinition(
                featId: FeatIds.PowerAttack,
                displayName: "Power Attack",
                rulesText: "Toggle each round: -1 to melee attack rolls for +2 melee damage. The trade increases by -1/+2 at BAB +4 and every 4 thereafter.",
                category: FeatDefinition.FeatCategory.Combat,
                tags: new List<FeatDefinition.FeatTag> {FeatDefinition.FeatTag.Melee},
                requiredLevel: 1,
                actionSource: new FeatActionSource(FeatIds.PowerAttack, new List<string> { ActionIds.PowerAttack })
            )},

            {FeatIds.PreciseShot, new FeatDefinition(
                featId:      FeatIds.PreciseShot,
                displayName: "Precise Shot",
                rulesText: "Removes the −4 penalty on ranged attacks when a target is engaged in melee.",
                flavor:    "You have learned to shoot into melee without risk of hitting allies.",
                category:    FeatDefinition.FeatCategory.Combat,
                tags:        new List<FeatDefinition.FeatTag> { FeatDefinition.FeatTag.Ranged },
                requiredLevel: 1,
                requiredFeatIds: new List<string> { FeatIds.PointBlankShot }
            )},

            //Passive Feats
            { FeatIds.Toughness, new FeatDefinition(
                featId:      FeatIds.Toughness,
                displayName: "Toughness",
                rulesText: "Gain +10 Max HP.",
                flavor:    "Years of punishment have hardened your body.",
                category:    FeatDefinition.FeatCategory.Passive,
                requiredLevel: 1,
                effectSource: new FeatEffectSource(
                    FeatIds.Toughness,
                    new List<StatusEffect>
                    {
                        new StatBonusEffect(StatType.MaxHP, 10, FeatIds.Toughness, StatModifier.BonusType.Untyped)
                    }
                )
            )},

            { FeatIds.IronFocus, new FeatDefinition(
                featId:      FeatIds.IronFocus,
                displayName: "Iron Focus",
                rulesText: "Gain +2 to Focus saves.",
                category:    FeatDefinition.FeatCategory.Passive,
                requiredLevel: 1,
                effectSource: new FeatEffectSource(
                    FeatIds.IronFocus,
                    new List<StatusEffect>
                    {
                        new StatBonusEffect(StatType.Focus,  2, FeatIds.IronFocus, StatModifier.BonusType.Untyped)
                    }
                )
            ) { flavorText = "Sheer discipline carries you through." }}, //M33: flavor split from the rules (step 18)

            { FeatIds.CombatReflexes, new FeatDefinition(
                featId:      FeatIds.CombatReflexes,
                displayName: "Combat Reflexes",
                rulesText: "You may take a number of opportunity attacks per round equal to your Agility modifier (minimum 1).",
                flavor:    "Your battlefield awareness lets you strike at multiple openings.",
                category:    FeatDefinition.FeatCategory.Combat,
                requiredLevel: 1,
                effectSource: new FeatEffectSource(
                    FeatIds.CombatReflexes,
                    new List<StatusEffect>
                    {
                       new CombatReflexesEffect()
                    }
                )
            )},

            { FeatIds.TechLiterate, new FeatDefinition(
                featId: FeatIds.TechLiterate,
                displayName: "Tech Literate",
                rulesText: "Gain +2 to Computer Use and Disable Device checks.",
                flavor:    "Extensive technical training sharpens your ability to interface with and disable complex systems.",
                category: FeatDefinition.FeatCategory.Utility,
                tags: new List<FeatDefinition.FeatTag> { FeatDefinition.FeatTag.Tech },
                requiredLevel: 1,
                effectSource: new FeatEffectSource(
                    FeatIds.TechLiterate,
                    new List<StatusEffect>
                    {
                        new StatBonusEffect(StatType.SkillComputerUse, 2, FeatIds.TechLiterate, StatModifier.BonusType.Untyped),
                        new StatBonusEffect(StatType.SkillDisableDevice, 2, FeatIds.TechLiterate, StatModifier.BonusType.Untyped)
                    }
                )
            )},

            { FeatIds.Cybertaker, new FeatDefinition(
                featId: FeatIds.Cybertaker,
                displayName: "Cybertaker",
                rulesText: "Gain +1 cybernetic implant capacity.",
                flavor:    "Your body accepts cybernetic implants more readily than most.",
                category: FeatDefinition.FeatCategory.Passive,
                tags: new List<FeatDefinition.FeatTag> {FeatDefinition.FeatTag.Tech },
                requiredLevel: 1,
                effectSource: new FeatEffectSource(
                    FeatIds.Cybertaker,
                    new List<StatusEffect>
                    {
                        new CybertakerEffect()
                    }
                )
            )},

            { FeatIds.SensorLink, new FeatDefinition(
                featId:      FeatIds.SensorLink,
                displayName: "Sensor Link",
                rulesText: "+1 to Perception checks. Once per turn as a free action, share your Perception result with adjacent allies.",
                flavor:    "Cybernetic sensor integration enhances awareness.",
                category:    FeatDefinition.FeatCategory.Utility,
                tags:        new List<FeatDefinition.FeatTag> { FeatDefinition.FeatTag.Tech },
                requiredLevel: 1,
                actionSource: new FeatActionSource(FeatIds.SensorLink, new List<string>{ActionIds.SensorLinkShare}),
                effectSource: new FeatEffectSource(
                    FeatIds.SensorLink,
                    new List<StatusEffect>
                    {
                        new SensorLinkFeatEffect()
                    }
                )
            )},

            { FeatIds.OverwatchSpecialist, new FeatDefinition(
                featId:      FeatIds.OverwatchSpecialist,
                displayName: "Overwatch Specialist",
                rulesText: "You cover active field zones with deadly precision. When an enemy moves into a tile affected by your DeployField, you may make one ranged opportunity attack against them.",
                category:    FeatDefinition.FeatCategory.Combat,
                tags:        new List<FeatDefinition.FeatTag> { FeatDefinition.FeatTag.Tech, FeatDefinition.FeatTag.Ranged },
                requiredLevel: 1,
                effectSource: new FeatEffectSource(
                    FeatIds.OverwatchSpecialist,
                    new List<StatusEffect>
                    {
                        new OverwatchSpecialistEffect()
                    }
                )
            )},
            { FeatIds.CyberneticMastery, new FeatDefinition(
                featId:      FeatIds.CyberneticMastery,
                displayName: "Cybernetic Mastery",
                rulesText: "Cybernetic Power max +2. Overcharge costs 1 less Cybernetic Power (minimum 0).",
                flavor:    "Deep integration with your cybernetic systems increases their capacity and efficiency.",
                category:    FeatDefinition.FeatCategory.Passive,
                tags:        new List<FeatDefinition.FeatTag> { FeatDefinition.FeatTag.Tech },
                requiredLevel: 1,
                effectSource: new FeatEffectSource(
                    FeatIds.CyberneticMastery,
                    new List<StatusEffect>
                    {
                        new CyberneticMasteryEffect()
                    }
                )
            )},

            { FeatIds.TacticalRelay, new FeatDefinition(
                featId:      FeatIds.TacticalRelay,
                displayName: "Tactical Relay",
                rulesText: "Allies benefiting from Neural Sync gain +1 to damage rolls.",
                flavor:    "Your neural data link carries targeting vectors as well as sensor data.",
                category:    FeatDefinition.FeatCategory.Tactical,
                tags:        new List<FeatDefinition.FeatTag> { FeatDefinition.FeatTag.Tech },
                requiredLevel: 1,
                effectSource: new FeatEffectSource(
                    FeatIds.TacticalRelay,
                    new List<StatusEffect>
                    {
                        new TacticalRelayEffect()
                    }
                )
            )},

            { FeatIds.Resilience, new FeatDefinition(
                featId:      FeatIds.Resilience,
                displayName: "Resilience",
                rulesText: "Once per combat, when you would be reduced to 0 HP or lower, you instead remain at 1 HP.",
                category:    FeatDefinition.FeatCategory.Passive,
                requiredLevel: 1,
                effectSource: new FeatEffectSource(
                    FeatIds.Resilience,
                    new List<StatusEffect>
                    {
                        new ResilienceEffect()
                    }
                )
            )},

            // --- Unarmed Combat Chain ---

            { FeatIds.Brawl, new FeatDefinition(
                featId:      FeatIds.Brawl,
                displayName: "Brawl",
                rulesText: "Training in unarmed combat upgrades your unarmed strike from 1d4 to 1d6 damage.",
                category:    FeatDefinition.FeatCategory.Combat,
                tags:        new List<FeatDefinition.FeatTag> { FeatDefinition.FeatTag.Melee },
                requiredLevel: 1
            )},

            { FeatIds.ImprovedBrawl, new FeatDefinition(
                featId:      FeatIds.ImprovedBrawl,
                displayName: "Improved Brawl",
                rulesText: "Your unarmed strikes deal 1d8 damage.",
                category:    FeatDefinition.FeatCategory.Combat,
                tags:        new List<FeatDefinition.FeatTag> { FeatDefinition.FeatTag.Melee },
                requiredLevel: 1,
                requiredFeatIds: new List<string> { FeatIds.Brawl }
            )},

            { FeatIds.CombatMartialArts, new FeatDefinition(
                featId:      FeatIds.CombatMartialArts,
                displayName: "Combat Martial Arts",
                rulesText: "While unarmed, you threaten nearby enemies and can make attacks of opportunity.",
                category:    FeatDefinition.FeatCategory.Combat,
                tags:        new List<FeatDefinition.FeatTag> { FeatDefinition.FeatTag.Melee },
                requiredLevel: 1,
                requiredFeatIds: new List<string> { FeatIds.Brawl }
            )},

            { FeatIds.ImprovedCombatMartialArts, new FeatDefinition(
                featId:      FeatIds.ImprovedCombatMartialArts,
                displayName: "Improved Combat Martial Arts",
                rulesText: "Your unarmed attacks gain a bonus to attack rolls.",
                category:    FeatDefinition.FeatCategory.Combat,
                tags:        new List<FeatDefinition.FeatTag> { FeatDefinition.FeatTag.Melee },
                requiredLevel: 1,
                requiredFeatIds: new List<string> { FeatIds.CombatMartialArts },
                effectSource: new FeatEffectSource(
                    FeatIds.ImprovedCombatMartialArts,
                    new List<StatusEffect>
                    {
                        new StatBonusEffect(StatType.UnarmedAccuracy, 1, FeatIds.ImprovedCombatMartialArts, StatModifier.BonusType.Untyped)
                    }
                )
            )},

            { FeatIds.AdvancedCombatMartialArts, new FeatDefinition(
                featId:      FeatIds.AdvancedCombatMartialArts,
                displayName: "Advanced Combat Martial Arts",
                rulesText: "Capstone of the unarmed chain. Your unarmed strikes gain a further +1 to attack rolls and deal maximum damage on a critical hit.",
                category:    FeatDefinition.FeatCategory.Combat,
                tags:        new List<FeatDefinition.FeatTag> { FeatDefinition.FeatTag.Melee },
                requiredLevel: 1,
                requiredFeatIds: new List<string> { FeatIds.ImprovedCombatMartialArts },
                effectSource: new FeatEffectSource(
                    FeatIds.AdvancedCombatMartialArts,
                    new List<StatusEffect>
                    {
                        new StatBonusEffect(StatType.UnarmedAccuracy, 1, FeatIds.AdvancedCombatMartialArts, StatModifier.BonusType.Untyped)
                    }
                )
            )},

            //Knockout Punch (Pathfinder Stunning Fist style): grants the Knockout Punch attack; a hit forces a Resolve save
            //(DC 10 + 1/2 level + Insight modifier) or Stunned 1 round. 1 use per 4 character levels per combat (min 1)
            { FeatIds.KnockoutPunch, new FeatDefinition(
                featId:      FeatIds.KnockoutPunch,
                displayName: "Knockout Punch",
                rulesText: "Make a Knockout Punch, an unarmed attack declared before the roll. On a hit the target makes a " +
                             "Resolve save (DC 10 + half your level + Insight modifier) or is Stunned for 1 round. " +
                             "Once per 4 character levels per combat (minimum 1); a miss uses it up.",
                category:    FeatDefinition.FeatCategory.Combat,
                tags:        new List<FeatDefinition.FeatTag> { FeatDefinition.FeatTag.Melee },
                requiredLevel: 1,
                requiredFeatIds: new List<string> { FeatIds.Brawl },
                actionSource: new FeatActionSource(FeatIds.KnockoutPunch, new List<string> { ActionIds.KnockoutPunch }),
                effectSource: new FeatEffectSource(FeatIds.KnockoutPunch,
                    new List<StatusEffect> { new KnockoutPunchEffect(improved: false) })
            )},
            //Improved Knockout Punch (d20 Modern Knockout Punch): an unarmed melee hit on a flat-footed target is an
            //automatic critical hit (double damage; lethal until nonlethal damage exists)
            { FeatIds.ImprovedKnockoutPunch, new FeatDefinition(
                featId:      FeatIds.ImprovedKnockoutPunch,
                displayName: "Improved Knockout Punch",
                rulesText: "Your unarmed hits against flat-footed opponents are automatic critical hits (double damage).",
                category:    FeatDefinition.FeatCategory.Combat,
                tags:        new List<FeatDefinition.FeatTag> { FeatDefinition.FeatTag.Melee },
                requiredLevel: 1,
                requiredFeatIds: new List<string> { FeatIds.KnockoutPunch, FeatIds.ImprovedBrawl },
                effectSource: new FeatEffectSource(FeatIds.ImprovedKnockoutPunch,
                    new List<StatusEffect> { new KnockoutPunchEffect(improved: true) })
            )},

            { FeatIds.ImprovedGrapple, new FeatDefinition(
                featId:      FeatIds.ImprovedGrapple,
                displayName: "Improved Grapple",
                rulesText: "Your grapple checks use your Power modifier and gain a +4 bonus.",
                category:    FeatDefinition.FeatCategory.Combat,
                tags:        new List<FeatDefinition.FeatTag> { FeatDefinition.FeatTag.Melee },
                requiredLevel: 1,
                requiredFeatIds: new List<string> { FeatIds.ImprovedBrawl }
                //Deferred: +4 on grapple checks, applied when grapple is implemented.
                //Not a MeleePower bonus: MeleePower feeds melee damage (Unit.GetDerivedStat)
            )},

            { FeatIds.Streetfighting, new FeatDefinition(
                featId:      FeatIds.Streetfighting,
                displayName: "Streetfighting",
                rulesText: "You deal bonus damage against flanked or surprised targets.",
                category:    FeatDefinition.FeatCategory.Combat,
                tags:        new List<FeatDefinition.FeatTag> { FeatDefinition.FeatTag.Melee },
                requiredLevel: 1,
                requiredFeatIds: new List<string> { FeatIds.Brawl }
            )},

            // --- Cleave Chain ---

            { FeatIds.Cleave, new FeatDefinition(
                featId:      FeatIds.Cleave,
                displayName: "Cleave",
                rulesText: "Cleave (standard action): make a melee attack. If it hits, make one extra melee attack against an enemy adjacent to the first target and within reach. You take -2 Defense until the end of your next round.",
                category:    FeatDefinition.FeatCategory.Combat,
                tags:        new List<FeatDefinition.FeatTag> { FeatDefinition.FeatTag.Melee },
                requiredLevel: 1,
                requiredFeatIds: new List<string> { FeatIds.PowerAttack },
                actionSource: new FeatActionSource(FeatIds.Cleave, new List<string> { ActionIds.Cleave })
            )},

            { FeatIds.GreatCleave, new FeatDefinition(
                featId:      FeatIds.GreatCleave,
                displayName: "Great Cleave",
                rulesText: "Cleave keeps going: after each Cleave hit, attack another enemy adjacent to the last one struck, as long as your attacks hit. No enemy can be struck twice.",
                category:    FeatDefinition.FeatCategory.Combat,
                tags:        new List<FeatDefinition.FeatTag> { FeatDefinition.FeatTag.Melee },
                requiredLevel: 1,
                requiredFeatIds: new List<string> { FeatIds.Cleave }
            )},
            { FeatIds.SimpleWeaponsProficiency, new FeatDefinition(
                featId:      FeatIds.SimpleWeaponsProficiency,
                displayName: "Simple Weapons Proficiency",
                rulesText: "Proficient with all simple weapons. No non-proficiency penalty on attack rolls.",
                category:    FeatDefinition.FeatCategory.Combat,
                requiredLevel: 1
            )},
            { FeatIds.BlindFight, new FeatDefinition(
                featId:      FeatIds.BlindFight,
                displayName: "Blind-Fight",
                rulesText: "Reroll miss chances from concealment once. Invisible attackers gain no advantage on melee attacks against you.",
                category:    FeatDefinition.FeatCategory.Combat,
                tags:        new List<FeatDefinition.FeatTag> { FeatDefinition.FeatTag.Melee },
                requiredLevel: 1
            )},

            // --- Ranged Combat Chain ---

            { FeatIds.PersonalFirearmsProficiency, new FeatDefinition(
                featId:      FeatIds.PersonalFirearmsProficiency,
                displayName: "Personal Firearms Proficiency",
                rulesText: "You are proficient with all personal firearms. No non-proficiency penalty on attack rolls with pistols, rifles, and similar personal ranged weapons.",
                category:    FeatDefinition.FeatCategory.Combat,
                tags:        new List<FeatDefinition.FeatTag> { FeatDefinition.FeatTag.Ranged },
                requiredLevel: 1
            )},

            { FeatIds.AdvancedFirearmsProficiency, new FeatDefinition(
                featId:      FeatIds.AdvancedFirearmsProficiency,
                displayName: "Advanced Firearms Proficiency",
                rulesText: "Unlocks precision rifles and scoped weapon categories. No non-proficiency penalty on advanced ranged weapons.",
                flavor:    "Extended training with high-powered ranged weapons.",
                category:    FeatDefinition.FeatCategory.Combat,
                tags:        new List<FeatDefinition.FeatTag> { FeatDefinition.FeatTag.Ranged },
                requiredLevel: 1,
                requiredFeatIds: new List<string> { FeatIds.PersonalFirearmsProficiency }
            )},

            { FeatIds.PointBlankShot, new FeatDefinition(
                featId:      FeatIds.PointBlankShot,
                displayName: "Point Blank Shot",
                rulesText: "You are accurate at close range. Gain +1 to attack and damage rolls against targets within 30 feet.",
                category:    FeatDefinition.FeatCategory.Combat,
                tags:        new List<FeatDefinition.FeatTag> { FeatDefinition.FeatTag.Ranged },
                requiredLevel: 1,
                effectSource: new FeatEffectSource(
                    FeatIds.PointBlankShot,
                    new List<StatusEffect>
                    {
                        // Conditional — applied by CombatResolver when target is within 30 ft (6 tiles)
                        // Placeholder: no persistent stat effect; checked at attack resolution
                    }
                )
            )},

            { FeatIds.FarShot, new FeatDefinition(
                featId:      FeatIds.FarShot,
                displayName: "Far Shot",
                rulesText: "You can make accurate shots at extreme range. Ranged weapon range increments increase by 50%.",
                category:    FeatDefinition.FeatCategory.Combat,
                tags:        new List<FeatDefinition.FeatTag> { FeatDefinition.FeatTag.Ranged },
                requiredLevel: 1,
                requiredFeatIds: new List<string> { FeatIds.PointBlankShot }
            )},

            { FeatIds.DeadlyAim, new FeatDefinition(
                featId:      FeatIds.DeadlyAim,
                displayName: "Deadly Aim",
                rulesText: "Toggle each round: -1 to ranged attack rolls for +2 ranged damage. The trade increases by " +
                             "-1/+2 at BAB +4 and every 4 thereafter. The bonus doesn't apply to attacks that deal no hit point damage.",
                category:    FeatDefinition.FeatCategory.Combat,
                tags:        new List<FeatDefinition.FeatTag> { FeatDefinition.FeatTag.Ranged },
                requiredLevel: 1,
                requiredFeatIds: new List<string> { FeatIds.FarShot },
                requiredAttributes: new Dictionary<StatType, int> { { StatType.Agility, 13 } },
                actionSource: new FeatActionSource(FeatIds.DeadlyAim, new List<string> { ActionIds.DeadlyAim })
            )},

            { FeatIds.DoubleTap, new FeatDefinition(
                featId:      FeatIds.DoubleTap,
                displayName: "Double Tap",
                rulesText: "A rapid follow-up shot at the same target. Make a second ranged attack at −2 to hit immediately after your first.",
                category:    FeatDefinition.FeatCategory.Combat,
                tags:        new List<FeatDefinition.FeatTag> { FeatDefinition.FeatTag.Ranged },
                requiredLevel: 1,
                requiredFeatIds: new List<string> { FeatIds.PersonalFirearmsProficiency }
            )},

            // --- Skill Feats ---

            { FeatIds.Stealthy, new FeatDefinition(
                featId:      FeatIds.Stealthy,
                displayName: "Stealthy",
                rulesText: "Gain +2 to Stealth checks. May be taken twice.",
                flavor:    "Training in staying out of sight.",
                category:    FeatDefinition.FeatCategory.Utility,
                requiredLevel: 1,
                effectSource: new FeatEffectSource(
                    FeatIds.Stealthy,
                    new List<StatusEffect>
                    {
                        new StatBonusEffect(StatType.SkillStealth, 2, FeatIds.Stealthy, StatModifier.BonusType.Untyped)
                    }
                )
            )},

            { FeatIds.Alertness, new FeatDefinition(
                featId:      FeatIds.Alertness,
                displayName: "Alertness",
                rulesText: "Gain +2 to Perception and Sense Motive checks.",
                flavor:    "Heightened situational awareness.",
                category:    FeatDefinition.FeatCategory.Utility,
                requiredLevel: 1,
                effectSource: new FeatEffectSource(
                    FeatIds.Alertness,
                    new List<StatusEffect>
                    {
                        new StatBonusEffect(StatType.SkillPerception,  2, FeatIds.Alertness, StatModifier.BonusType.Untyped),
                        new StatBonusEffect(StatType.SkillSenseMotive, 2, FeatIds.Alertness, StatModifier.BonusType.Untyped)
                    }
                )
            )},

            { FeatIds.Meticulous, new FeatDefinition(
                featId:      FeatIds.Meticulous,
                displayName: "Meticulous",
                rulesText: "Gain +2 to Investigate checks.",
                flavor:    "Careful, methodical attention to detail.",
                category:    FeatDefinition.FeatCategory.Utility,
                requiredLevel: 1,
                effectSource: new FeatEffectSource(
                    FeatIds.Meticulous,
                    new List<StatusEffect>
                    {
                        new StatBonusEffect(StatType.SkillInvestigate, 2, FeatIds.Meticulous, StatModifier.BonusType.Untyped)
                    }
                )
            )},

            { FeatIds.ImprovedInitiative, new FeatDefinition(
                featId:      FeatIds.ImprovedInitiative,
                displayName: "Improved Initiative",
                rulesText: "Gain +4 to Initiative.",
                flavor:    "Hair-trigger reflexes let you act before most opponents.",
                category:    FeatDefinition.FeatCategory.Combat,
                requiredLevel: 1,
                effectSource: new FeatEffectSource(
                    FeatIds.ImprovedInitiative,
                    new List<StatusEffect>
                    {
                        new StatBonusEffect(StatType.Initiative, 4, FeatIds.ImprovedInitiative, StatModifier.BonusType.Untyped)
                    }
                )
            )},

            { FeatIds.Dodge, new FeatDefinition(
                featId:      FeatIds.Dodge,
                displayName: "Dodge",
                rulesText: "Gain +1 to Defense.",
                flavor:    "Constant movement and awareness keep you harder to hit.",
                category:    FeatDefinition.FeatCategory.Passive,
                requiredLevel: 1,
                effectSource: new FeatEffectSource(
                    FeatIds.Dodge,
                    new List<StatusEffect>
                    {
                        new StatBonusEffect(StatType.Defense, 1, FeatIds.Dodge, StatModifier.BonusType.Dodge)
                    }
                )
            )},

            // --- Armor Proficiency Chain ---

            { FeatIds.ArmorProficiencyLight, new FeatDefinition(
                featId:      FeatIds.ArmorProficiencyLight,
                displayName: "Armor Proficiency (Light)",
                rulesText: "Proficient with all light armor. No armor check penalty on attack rolls or skills.",
                category:    FeatDefinition.FeatCategory.Combat,
                requiredLevel: 1
            )},

            { FeatIds.ArmorProficiencyMedium, new FeatDefinition(
                featId:      FeatIds.ArmorProficiencyMedium,
                displayName: "Armor Proficiency (Medium)",
                rulesText: "Proficient with all medium armor. No armor check penalty on attack rolls or skills.",
                category:    FeatDefinition.FeatCategory.Combat,
                requiredLevel: 1
            )},

            { FeatIds.ArmorProficiencyHeavy, new FeatDefinition(
                featId:      FeatIds.ArmorProficiencyHeavy,
                displayName: "Armor Proficiency (Heavy)",
                rulesText: "Proficient with all heavy armor. No armor check penalty on attack rolls or skills.",
                category:    FeatDefinition.FeatCategory.Combat,
                requiredLevel: 1,
                requiredFeatIds: new List<string> { FeatIds.ArmorProficiencyMedium }
            )},

            // --- Power Attack Derivatives ---

            { FeatIds.ImprovedBullRush, new FeatDefinition(
                featId:      FeatIds.ImprovedBullRush,
                displayName: "Improved Bull Rush",
                rulesText: "You can bull rush opponents without provoking an attack of opportunity. " +
                             "Gain +4 on opposed Power checks when attempting a bull rush.",
                category:    FeatDefinition.FeatCategory.Combat,
                tags:        new List<FeatDefinition.FeatTag> { FeatDefinition.FeatTag.Melee },
                requiredLevel: 1,
                requiredFeatIds: new List<string> { FeatIds.PowerAttack }
            )},

            { FeatIds.Sunder, new FeatDefinition(
                featId:      FeatIds.Sunder,
                displayName: "Sunder",
                rulesText: "You can attempt to damage or destroy an opponent's weapon or equipment. " +
                             "Make a melee attack against the item rather than the target; success deals damage to the item.",
                category:    FeatDefinition.FeatCategory.Combat,
                tags:        new List<FeatDefinition.FeatTag> { FeatDefinition.FeatTag.Melee },
                requiredLevel: 1,
                requiredFeatIds: new List<string> { FeatIds.PowerAttack }
            )},

            // --- Massive Damage Threshold / Fear / Endurance ---

            { FeatIds.ImprovedDamageThreshold, new FeatDefinition(
                featId:      FeatIds.ImprovedDamageThreshold,
                displayName: "Improved Damage Threshold",
                rulesText: "+3 to your massive damage threshold. May be taken multiple times; effects stack.",
                flavor:    "Your body shrugs off blows that would incapacitate others.",
                category:    FeatDefinition.FeatCategory.Passive,
                requiredLevel: 1,
                effectSource: new FeatEffectSource(
                    FeatIds.ImprovedDamageThreshold,
                    new List<StatusEffect>
                    {
                        new StatBonusEffect(StatType.MassiveDamageThreshold, 3,
                            FeatIds.ImprovedDamageThreshold, StatModifier.BonusType.Untyped)
                    }
                )
            )},

            { FeatIds.FrightfulPresence, new FeatDefinition(
                featId:      FeatIds.FrightfulPresence,
                displayName: "Frightful Presence",
                rulesText: "When you reduce an enemy to 0 HP, all enemies within 10 feet must make a Focus save " +
                           "(DC 10 + half level + PRE modifier) or become Shaken for 2 rounds.",
                flavor:    "Your combat ferocity unnerves weaker opponents.",
                category:    FeatDefinition.FeatCategory.Combat,
                tags:        new List<FeatDefinition.FeatTag> { FeatDefinition.FeatTag.Melee },
                requiredLevel: 1,
                effectSource: new FeatEffectSource(
                    FeatIds.FrightfulPresence,
                    new List<StatusEffect>
                    {
                        new FrightfulPresenceEffect()
                    }
                )
            )},

            { FeatIds.Endurance, new FeatDefinition(
                featId:      FeatIds.Endurance,
                displayName: "Endurance",
                rulesText: "Sleep in light armor without penalties. Extended marches and forced activity impose reduced fatigue.",
                flavor:    "Prolonged physical exertion is less taxing for you.",
                category:    FeatDefinition.FeatCategory.Passive,
                requiredLevel: 1
            )},

            // --- Field Medic Feats ---

            { FeatIds.MedicalExpert, new FeatDefinition(
                featId:      FeatIds.MedicalExpert,
                displayName: "Medical Expert",
                rulesText: "A medkit can be used to treat any number of patients per day, removing the standard single-use restriction.",
                flavor:    "Advanced field medicine training.",
                category:    FeatDefinition.FeatCategory.Utility,
                requiredLevel: 1,
                effectSource: new FeatEffectSource(
                    FeatIds.MedicalExpert,
                    new List<StatusEffect>
                    {
                        new MedicalExpertEffect()
                    }
                )
            )},

            { FeatIds.DefensiveMartialArts, new FeatDefinition(
                featId:      FeatIds.DefensiveMartialArts,
                displayName: "Defensive Martial Arts",
                rulesText: "Gain +1 Defense.",
                flavor:    "Training in defensive techniques against melee attackers.",
                category:    FeatDefinition.FeatCategory.Passive,
                requiredLevel: 1,
                effectSource: new FeatEffectSource(
                    FeatIds.DefensiveMartialArts,
                    new List<StatusEffect>
                    {
                        new StatBonusEffect(StatType.Defense, 1, FeatIds.DefensiveMartialArts, StatModifier.BonusType.Dodge)
                    }
                )
            )},

            { FeatIds.Cautious, new FeatDefinition(
                featId:      FeatIds.Cautious,
                displayName: "Cautious",
                rulesText: "Gain +2 to Investigate and Disable Device checks.",
                flavor:    "Careful, methodical attention to your environment.",
                category:    FeatDefinition.FeatCategory.Utility,
                requiredLevel: 1,
                effectSource: new FeatEffectSource(
                    FeatIds.Cautious,
                    new List<StatusEffect>
                    {
                        new StatBonusEffect(StatType.SkillInvestigate,   2, FeatIds.Cautious, StatModifier.BonusType.Untyped),
                        new StatBonusEffect(StatType.SkillDisableDevice, 2, FeatIds.Cautious, StatModifier.BonusType.Untyped),
                    }
                )
            )},

            { FeatIds.Studious, new FeatDefinition(
                featId:      FeatIds.Studious,
                displayName: "Studious",
                rulesText: "Gain +2 to Knowledge checks.",
                flavor:    "A disciplined habit of study and research.",
                category:    FeatDefinition.FeatCategory.Utility,
                requiredLevel: 1,
                effectSource: new FeatEffectSource(
                    FeatIds.Studious,
                    new List<StatusEffect>
                    {
                        new StatBonusEffect(StatType.SkillKnowledge, 2, FeatIds.Studious, StatModifier.BonusType.Untyped)
                    }
                )
            )},

            { FeatIds.Educated, new FeatDefinition(
                featId:      FeatIds.Educated,
                displayName: "Educated",
                rulesText: "Gain +2 to Knowledge checks.",
                flavor:    "Deep academic training or implanted expertise across multiple knowledge domains.",
                category:    FeatDefinition.FeatCategory.Utility,
                requiredLevel: 1,
                requiredFeatIds: new List<string> { FeatIds.Studious },
                effectSource: new FeatEffectSource(
                    FeatIds.Educated,
                    new List<StatusEffect>
                    {
                        new StatBonusEffect(StatType.SkillKnowledge, 2, FeatIds.Educated, StatModifier.BonusType.Untyped)
                    }
                )
            )},

            { FeatIds.Attentive, new FeatDefinition(
                featId:      FeatIds.Attentive,
                displayName: "Attentive",
                rulesText: "Gain +2 to Investigate and Sense Motive checks.",
                flavor:    "You notice what others miss.",
                category:    FeatDefinition.FeatCategory.Utility,
                requiredLevel: 1,
                effectSource: new FeatEffectSource(
                    FeatIds.Attentive,
                    new List<StatusEffect>
                    {
                        new StatBonusEffect(StatType.SkillInvestigate,  2, FeatIds.Attentive, StatModifier.BonusType.Untyped),
                        new StatBonusEffect(StatType.SkillSenseMotive, 2, FeatIds.Attentive, StatModifier.BonusType.Untyped),
                    }
                )
            )},
            { FeatIds.Deceptive, new FeatDefinition(
                featId:      FeatIds.Deceptive,
                displayName: "Deceptive",
                rulesText: "Gain +2 to Bluff checks.",
                flavor:    "You are adept at misdirection.",
                category:    FeatDefinition.FeatCategory.Utility,
                requiredLevel: 1,
                effectSource: new FeatEffectSource(
                    FeatIds.Deceptive,
                    new List<StatusEffect>
                    {
                        new StatBonusEffect(StatType.SkillBluff, 2, FeatIds.Deceptive, StatModifier.BonusType.Untyped),
                    }
                )
            )},

            { FeatIds.Renown, new FeatDefinition(
                featId:      FeatIds.Renown,
                displayName: "Renown",
                rulesText: "Gain +2 to Diplomacy and Intimidate checks.",
                flavor:    "Your name carries weight.",
                category:    FeatDefinition.FeatCategory.Utility,
                requiredLevel: 1,
                effectSource: new FeatEffectSource(
                    FeatIds.Renown,
                    new List<StatusEffect>
                    {
                        new StatBonusEffect(StatType.SkillDiplomacy,  2, FeatIds.Renown, StatModifier.BonusType.Untyped),
                        new StatBonusEffect(StatType.SkillIntimidate, 2, FeatIds.Renown, StatModifier.BonusType.Untyped),
                    }
                )
            )},

            { FeatIds.Focused, new FeatDefinition(
                featId:      FeatIds.Focused,
                displayName: "Focused",
                rulesText: "Gain +2 to Acrobatics and Autohypnosis checks.",
                flavor:    "Your balance and concentration hold under pressure.",
                category:    FeatDefinition.FeatCategory.Utility,
                requiredLevel: 1,
                effectSource: new FeatEffectSource(
                    FeatIds.Focused,
                    new List<StatusEffect>
                    {
                        new StatBonusEffect(StatType.SkillAcrobatics,   2, FeatIds.Focused, StatModifier.BonusType.Untyped),
                        new StatBonusEffect(StatType.SkillAutohypnosis, 2, FeatIds.Focused, StatModifier.BonusType.Untyped),
                    }
                )
            )},

            { FeatIds.Confident, new FeatDefinition(
                featId:      FeatIds.Confident,
                displayName: "Confident",
                rulesText: "Gain +2 on saves against mind-affecting effects.",
                flavor:    "Your sense of self is hard to shake.",
                category:    FeatDefinition.FeatCategory.Passive,
                requiredLevel: 1,
                effectSource: new FeatEffectSource(
                    FeatIds.Confident,
                    new List<StatusEffect>
                    {
                        new ConditionalSaveBonusEffect(StatType.Focus, 2, EffectDescriptor.MindAffecting, FeatIds.Confident),
                        new ConditionalSaveBonusEffect(StatType.Resolve, 2, EffectDescriptor.MindAffecting, FeatIds.Confident),
                        new ConditionalSaveBonusEffect(StatType.Response,   2, EffectDescriptor.MindAffecting, FeatIds.Confident),
                    }
                )
            )},

            // --- Class bonus-list feats: STUBS ---
            // No effect or prerequisites yet; authored when a pregen route or class feature needs them.
            { FeatIds.ActionBoost, new FeatDefinition(featId: FeatIds.ActionBoost, displayName: "Action Boost",
                rulesText: "Stub.", category: FeatDefinition.FeatCategory.Utility) },
            { FeatIds.Acrobatic, new FeatDefinition(featId: FeatIds.Acrobatic, displayName: "Acrobatic",
                rulesText: "Stub. +2 to Acrobatics checks.", category: FeatDefinition.FeatCategory.Utility) },
            { FeatIds.AdvancedTwoWeaponFighting, new FeatDefinition(featId: FeatIds.AdvancedTwoWeaponFighting, displayName: "Advanced Two-Weapon Fighting",
                rulesText: "Stub.", category: FeatDefinition.FeatCategory.Combat) },
            { FeatIds.ArmorProficiencyPowered, new FeatDefinition(featId: FeatIds.ArmorProficiencyPowered, displayName: "Armor Proficiency (powered)",
                rulesText: "Stub. Proficient with powered armor.", category: FeatDefinition.FeatCategory.Passive) },
            { FeatIds.Athletic, new FeatDefinition(featId: FeatIds.Athletic, displayName: "Athletic",
                rulesText: "Stub. +2 to Athletics checks.", category: FeatDefinition.FeatCategory.Utility) },
            { FeatIds.BurstFire, new FeatDefinition(featId: FeatIds.BurstFire, displayName: "Burst Fire",
                rulesText: "Stub.", category: FeatDefinition.FeatCategory.Combat) },
            { FeatIds.CombatExpertise, new FeatDefinition(featId: FeatIds.CombatExpertise, displayName: "Combat Expertise",
                rulesText: "Stub.", category: FeatDefinition.FeatCategory.Combat) },
            { FeatIds.CombatThrow, new FeatDefinition(featId: FeatIds.CombatThrow, displayName: "Combat Throw",
                rulesText: "Stub.", category: FeatDefinition.FeatCategory.Combat) },
            { FeatIds.ElusiveTarget, new FeatDefinition(featId: FeatIds.ElusiveTarget, displayName: "Elusive Target",
                rulesText: "Stub.", category: FeatDefinition.FeatCategory.Combat) },
            { FeatIds.ExoticFirearmsProficiency, new FeatDefinition(featId: FeatIds.ExoticFirearmsProficiency, displayName: "Exotic Firearms Proficiency",
                rulesText: "Stub.", category: FeatDefinition.FeatCategory.Combat) },
            { FeatIds.ExoticMeleeWeaponProficiency, new FeatDefinition(featId: FeatIds.ExoticMeleeWeaponProficiency, displayName: "Exotic Melee Weapon Proficiency",
                rulesText: "Stub.", category: FeatDefinition.FeatCategory.Combat) },
            { FeatIds.GreatResolve, new FeatDefinition(featId: FeatIds.GreatResolve, displayName: "Great Resolve",
                rulesText: "Stub. +2 on Resolve saves.", category: FeatDefinition.FeatCategory.Passive) },
            { FeatIds.ImprovedCombatThrow, new FeatDefinition(featId: FeatIds.ImprovedCombatThrow, displayName: "Improved Combat Throw",
                rulesText: "Stub.", category: FeatDefinition.FeatCategory.Combat) },
            { FeatIds.ImprovedDisarm, new FeatDefinition(featId: FeatIds.ImprovedDisarm, displayName: "Improved Disarm",
                rulesText: "Stub.", category: FeatDefinition.FeatCategory.Combat) },
            { FeatIds.ImprovedTrip, new FeatDefinition(featId: FeatIds.ImprovedTrip, displayName: "Improved Trip",
                rulesText: "Stub.", category: FeatDefinition.FeatCategory.Combat) },
            { FeatIds.ImprovedTwoWeaponFighting, new FeatDefinition(featId: FeatIds.ImprovedTwoWeaponFighting, displayName: "Improved Two-Weapon Fighting",
                rulesText: "Stub.", category: FeatDefinition.FeatCategory.Combat) },
            { FeatIds.LightningResponse, new FeatDefinition(featId: FeatIds.LightningResponse, displayName: "Lightning Response",
                rulesText: "Stub. +2 on Response saves.", category: FeatDefinition.FeatCategory.Passive) },
            { FeatIds.Mobility, new FeatDefinition(featId: FeatIds.Mobility, displayName: "Mobility",
                rulesText: "Stub.", category: FeatDefinition.FeatCategory.Combat) },
            { FeatIds.NervePinch, new FeatDefinition(featId: FeatIds.NervePinch, displayName: "Nerve Pinch",
                rulesText: "Stub.", category: FeatDefinition.FeatCategory.Combat) },
            { FeatIds.Nimble, new FeatDefinition(featId: FeatIds.Nimble, displayName: "Nimble",
                rulesText: "Stub. +2 to Acrobatics and Disable Device checks.", category: FeatDefinition.FeatCategory.Utility) },
            { FeatIds.Run, new FeatDefinition(featId: FeatIds.Run, displayName: "Run",
                rulesText: "Stub.", category: FeatDefinition.FeatCategory.Passive) },
            { FeatIds.SpringAttack, new FeatDefinition(featId: FeatIds.SpringAttack, displayName: "Spring Attack",
                rulesText: "Stub.", category: FeatDefinition.FeatCategory.Combat) },
            { FeatIds.Strafe, new FeatDefinition(featId: FeatIds.Strafe, displayName: "Strafe",
                rulesText: "Stub.", category: FeatDefinition.FeatCategory.Combat) },
            { FeatIds.TwoWeaponFighting, new FeatDefinition(featId: FeatIds.TwoWeaponFighting, displayName: "Two-Weapon Fighting",
                rulesText: "Stub.", category: FeatDefinition.FeatCategory.Combat) },
            { FeatIds.UltraImmuneSystem, new FeatDefinition(featId: FeatIds.UltraImmuneSystem, displayName: "Ultra Immune System",
                rulesText: "Stub.", category: FeatDefinition.FeatCategory.Passive) },
            { FeatIds.WeaponFocus, new FeatDefinition(featId: FeatIds.WeaponFocus, displayName: "Weapon Focus",
                rulesText: "Stub.", category: FeatDefinition.FeatCategory.Combat) },
            { FeatIds.WhirlwindAttack, new FeatDefinition(featId: FeatIds.WhirlwindAttack, displayName: "Whirlwind Attack",
                rulesText: "Stub.", category: FeatDefinition.FeatCategory.Combat) },
            { FeatIds.ZeroGTraining, new FeatDefinition(featId: FeatIds.ZeroGTraining, displayName: "Zero-G Training",
                rulesText: "Stub.", category: FeatDefinition.FeatCategory.Utility) },
        };

    public static FeatDefinition Get(string id)
    {
        if (Definitions.TryGetValue(id, out FeatDefinition feat)) return feat;

        Debug.LogWarning($"[FeatDatabase] Feat not found: {id}");
        return null;
    }
}
