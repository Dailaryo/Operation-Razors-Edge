using UnityEngine;
using System.Collections.Generic;

public static class EnemyDatabase
{
    public static Dictionary<string, EnemyDefinition> Definitions =
        new Dictionary<string, EnemyDefinition>()
        {
            {
                EnemyIds.BasicDrone,
                new EnemyDefinition(
                    enemy: EnemyIds.BasicDrone,
                    name: "Drone"
                )
                {
                    baseMaxHP       = 60,
                    babProgression  = ClassDefinition.BABProgression.Full, //placeholder enemy; removed when real enemies are authored
                    moveSpeed       = 6,
                    power           = 12,
                    agility         = 10,
                    endurance       = 10,
                    cognition       = 1,
                    insight         = 1,
                    presence        = 1,
                    xpValue         = 50,
                    lootTableId     = LootTableIds.BasicDrone,
                    additionalActionIds = new List<string> { ActionIds.RangedAttack },
                }
            },
            
            // ===== Training dummies (Milestone 28) =====
            // All: ignore difficulty scaling, no XP, no loot. Attributes still gain +0.5 per level above 1
            // (EnemyScaler pass 1), so expected saves/Defense at level N use the scaled attribute.

            // Target (Static): hit/miss, damage, crits, DR interaction. Invulnerable, never acts.
            {
                EnemyIds.TrainingTargetStatic,
                new EnemyDefinition(
                    enemy: EnemyIds.TrainingTargetStatic,
                    name: "Target (Static)",
                    rules: "Training target. Can't be hurt and never acts."
                )
                {
                    baseMaxHP               = 100,
                    power = 10, agility = 10, endurance = 10,
                    cognition = 10, insight = 10, presence = 10,
                    resolveProgression      = ClassDefinition.SaveProgression.Poor,
                    responseProgression     = ClassDefinition.SaveProgression.Poor,
                    focusProgression        = ClassDefinition.SaveProgression.Poor,
                    ignoreDifficultyScaling = true,
                    isInvulnerableTarget    = true,
                    xpValue                 = 0,
                    attackPattern = new List<PatternStep> { new PatternStep(null, PatternStep.TargetRule.None) },
                }
            },

            // Target (Mindless): as Static but COG 1, so it is immune to mind-affecting effects (G8).
            {
                EnemyIds.TrainingTargetMindless,
                new EnemyDefinition(
                    enemy: EnemyIds.TrainingTargetMindless,
                    name: "Target (Mindless)",
                    rules: "Training target with COG 1, so mind-affecting effects don't work on it. Can't be hurt and never acts."
                )
                {
                    baseMaxHP               = 100,
                    power = 10, agility = 10, endurance = 10,
                    cognition = 1, insight = 10, presence = 1,
                    resolveProgression      = ClassDefinition.SaveProgression.Poor,
                    responseProgression     = ClassDefinition.SaveProgression.Poor,
                    focusProgression        = ClassDefinition.SaveProgression.Poor,
                    ignoreDifficultyScaling = true,
                    isInvulnerableTarget    = true,
                    xpValue                 = 0,
                    attackPattern = new List<PatternStep> { new PatternStep(null, PatternStep.TargetRule.None) },
                }
            },

            // Hardened — Resolve: Resolve-gated effects. Good Resolve, Poor others. Killable (Save Gauntlet).
            {
                EnemyIds.TrainingHardenedResolve,
                new EnemyDefinition(
                    enemy: EnemyIds.TrainingHardenedResolve,
                    name: "Hardened (Resolve)",
                    rules: "Training target with a good Resolve save and poor Response and Focus saves. Can be defeated."
                )
                {
                    baseMaxHP               = 40,
                    power = 10, agility = 10, endurance = 10,
                    cognition = 10, insight = 10, presence = 10,
                    resolveProgression      = ClassDefinition.SaveProgression.Good,
                    riggedSave              = Unit.SaveType.Resolve,
                    responseProgression     = ClassDefinition.SaveProgression.Poor,
                    focusProgression        = ClassDefinition.SaveProgression.Poor,
                    ignoreDifficultyScaling = true,
                    xpValue                 = 0,
                    attackPattern = new List<PatternStep> { new PatternStep(null, PatternStep.TargetRule.None) },
                }
            },

            // Hardened — Response: Response-gated effects. Good Response, Poor others. Killable.
            {
                EnemyIds.TrainingHardenedResponse,
                new EnemyDefinition(
                    enemy: EnemyIds.TrainingHardenedResponse,
                    name: "Hardened (Response)",
                    rules: "Training target with a good Response save and poor Resolve and Focus saves. Can be defeated."
                )
                {
                    baseMaxHP               = 40,
                    power = 10, agility = 10, endurance = 10,
                    cognition = 10, insight = 10, presence = 10,
                    resolveProgression      = ClassDefinition.SaveProgression.Poor,
                    responseProgression     = ClassDefinition.SaveProgression.Good,
                    riggedSave              = Unit.SaveType.Response,
                    focusProgression        = ClassDefinition.SaveProgression.Poor,
                    ignoreDifficultyScaling = true,
                    xpValue                 = 0,
                    attackPattern = new List<PatternStep> { new PatternStep(null, PatternStep.TargetRule.None) },
                }
            },

            // Hardened — Focus: Focus-gated and mind-affecting powers. Good Focus, Poor others. Killable.
            // Phase 1 check: at level 10, INS 14 (+2) + Good save 7 = Focus +9 on any difficulty.
            {
                EnemyIds.TrainingHardenedFocus,
                new EnemyDefinition(
                    enemy: EnemyIds.TrainingHardenedFocus,
                    name: "Hardened (Focus)",
                    rules: "Training target with a good Focus save and poor Resolve and Response saves. Can be defeated."
                )
                {
                    baseMaxHP               = 40,
                    power = 10, agility = 10, endurance = 10,
                    cognition = 10, insight = 10, presence = 10,
                    resolveProgression      = ClassDefinition.SaveProgression.Poor,
                    responseProgression     = ClassDefinition.SaveProgression.Poor,
                    focusProgression        = ClassDefinition.SaveProgression.Good,
                    riggedSave              = Unit.SaveType.Focus,
                    ignoreDifficultyScaling = true,
                    xpValue                 = 0,
                    attackPattern = new List<PatternStep> { new PatternStep(null, PatternStep.TargetRule.None) },
                }
            },

            // Striker: defensive features, OAs, concentration on damage. Full BAB, melees the nearest
            // squad member every round, approaching to reach (D5). Killable.
            {
                EnemyIds.TrainingStriker,
                new EnemyDefinition(
                    enemy: EnemyIds.TrainingStriker,
                    name: "Striker",
                    rules: "Training enemy with full base attack bonus. Moves to and attacks the nearest squad member every round."
                )
                {
                    baseMaxHP               = 30,
                    power = 14, agility = 12, endurance = 12,
                    cognition = 10, insight = 10, presence = 10,
                    babProgression          = ClassDefinition.BABProgression.Full,
                    resolveProgression      = ClassDefinition.SaveProgression.Poor,
                    responseProgression     = ClassDefinition.SaveProgression.Poor,
                    focusProgression        = ClassDefinition.SaveProgression.Poor,
                    ignoreDifficultyScaling = true,
                    xpValue                 = 0,
                    attackPattern = new List<PatternStep>
                    {
                        new PatternStep(ActionIds.MeleeAttack, PatternStep.TargetRule.Nearest, approach: true),
                    },
                }
            },

            // Marksman: LoS, cover, windows, Hide, detection. Full BAB, shoots the lowest-HP squad member,
            // never moves (no approach). RangedAttack range 2–5; no weapon items exist yet (unarmed 1d4).
            {
                EnemyIds.TrainingMarksman,
                new EnemyDefinition(
                    enemy: EnemyIds.TrainingMarksman,
                    name: "Marksman",
                    rules: "Training enemy with full base attack bonus. Never moves; shoots the squad member with the lowest HP from 2 to 5 tiles."
                )
                {
                    baseMaxHP               = 25,
                    power = 10, agility = 14, endurance = 10,
                    cognition = 10, insight = 12, presence = 10,
                    babProgression          = ClassDefinition.BABProgression.Full,
                    resolveProgression      = ClassDefinition.SaveProgression.Poor,
                    responseProgression     = ClassDefinition.SaveProgression.Poor,
                    focusProgression        = ClassDefinition.SaveProgression.Poor,
                    ignoreDifficultyScaling = true,
                    xpValue                 = 0,
                    additionalActionIds     = new List<string> { ActionIds.RangedAttack },
                    attackPattern = new List<PatternStep>
                    {
                        new PatternStep(ActionIds.RangedAttack, PatternStep.TargetRule.LowestHP),
                    },
                }
            },

            // Bruiser: forces Disabled / Dying for triage. High attack (Full BAB, POW 18, +2 BAB offset)
            // and high HP; melees the nearest squad member, approaching to reach. Killable.
            {
                EnemyIds.TrainingBruiser,
                new EnemyDefinition(
                    enemy: EnemyIds.TrainingBruiser,
                    name: "Bruiser",
                    rules: "Hard-hitting training enemy with high HP. Moves to and attacks the nearest squad member."
                )
                {
                    baseMaxHP               = 80,
                    power = 18, agility = 10, endurance = 16,
                    cognition = 10, insight = 10, presence = 10,
                    babProgression          = ClassDefinition.BABProgression.Full,
                    resolveProgression      = ClassDefinition.SaveProgression.Good,
                    responseProgression     = ClassDefinition.SaveProgression.Poor,
                    focusProgression        = ClassDefinition.SaveProgression.Poor,
                    statBonuses = new List<StatModifier>
                    {
                        new StatModifier(StatType.BaseAttackBonus, 2, 1f, null),
                    },
                    ignoreDifficultyScaling = true,
                    xpValue                 = 0,
                    attackPattern = new List<PatternStep>
                    {
                        new PatternStep(ActionIds.MeleeAttack, PatternStep.TargetRule.Nearest, approach: true),
                    },
                }
            },

            // Large Target: 2x2 footprint, reach 2, threat zones, multi-tile targeting. Never acts. Killable.
            {
                EnemyIds.TrainingLargeTarget,
                new EnemyDefinition(
                    enemy: EnemyIds.TrainingLargeTarget,
                    name: "Large Target",
                    rules: "A 2×2 training target with 2-tile reach. Never acts. Can be defeated."
                )
                {
                    baseMaxHP               = 60,
                    power = 14, agility = 8, endurance = 14,
                    cognition = 10, insight = 10, presence = 10,
                    size                    = Unit.SizeCategory.Large,
                    resolveProgression      = ClassDefinition.SaveProgression.Poor,
                    responseProgression     = ClassDefinition.SaveProgression.Poor,
                    focusProgression        = ClassDefinition.SaveProgression.Poor,
                    ignoreDifficultyScaling = true,
                    xpValue                 = 0,
                    attackPattern = new List<PatternStep> { new PatternStep(null, PatternStep.TargetRule.None) },
                }
            },
            
            // Striker (Weak): Crowd Control (TR-07). Striker profile with 6 HP so bursts and area effects
            // can clear several at once. Approaches and melees the nearest squad member. Killable.
            {
                EnemyIds.TrainingStrikerWeak,
                new EnemyDefinition(
                    enemy: EnemyIds.TrainingStrikerWeak,
                    name: "Striker (Weak)",
                    rules: "A Striker with only 6 HP, for clearing several at once with area effects."
                )
                {
                    baseMaxHP               = 6,
                    power = 14, agility = 12, endurance = 12,
                    cognition = 10, insight = 10, presence = 10,
                    babProgression          = ClassDefinition.BABProgression.Full,
                    resolveProgression      = ClassDefinition.SaveProgression.Poor,
                    responseProgression     = ClassDefinition.SaveProgression.Poor,
                    focusProgression        = ClassDefinition.SaveProgression.Poor,
                    ignoreDifficultyScaling = true,
                    xpValue                 = 0,
                    attackPattern = new List<PatternStep>
                    {
                        new PatternStep(ActionIds.MeleeAttack, PatternStep.TargetRule.Nearest, approach: true),
                    },
                }
            },
            
            // ===== Milestone 29 drills =====
            // Movers (Skirmisher, Runner, Interceptor): fixed d20 20 + Initiative bonus 20, so they resolve before the
            // squad. Invulnerable, never attack. Patterns alternate two scripted tiles: odd rounds step 0, even step 1

            // Skirmisher (TR-10): steps out of melee reach on odd rounds, back on even rounds
            {
                EnemyIds.TrainingSkirmisher,
                new EnemyDefinition(
                    enemy: EnemyIds.TrainingSkirmisher,
                    name: "Skirmisher",
                    rules: "Training mover. Steps out of melee reach on odd rounds and back on even rounds. Can't be hurt and never attacks."
                )
                {
                    baseMaxHP               = 30,
                    fixedInitiativeRoll     = 20,
                    statBonuses             = new List<StatModifier> { new StatModifier(StatType.Initiative, 20, 1f, null, StatModifier.BonusType.Untyped) },
                    power = 10, agility = 10, endurance = 10,
                    cognition = 10, insight = 10, presence = 10,
                    resolveProgression      = ClassDefinition.SaveProgression.Poor,
                    responseProgression     = ClassDefinition.SaveProgression.Poor,
                    focusProgression        = ClassDefinition.SaveProgression.Poor,
                    ignoreDifficultyScaling = true,
                    isInvulnerableTarget    = true,
                    xpValue                 = 0,
                    attackPattern = new List<PatternStep>
                    {
                        new PatternStep(ActionIds.Move, PatternStep.TargetRule.None, moveToTile: new Vector2Int(3, 2)),
                        new PatternStep(ActionIds.Move, PatternStep.TargetRule.None, moveToTile: new Vector2Int(1, 2)),
                    },
                }
            },

            // Anchor (TR-10): stands still. Retarget candidate at full HP
            {
                EnemyIds.TrainingAnchor,
                new EnemyDefinition(
                    enemy: EnemyIds.TrainingAnchor,
                    name: "Anchor",
                    rules: "Training target that stands still."
                )
                {
                    baseMaxHP               = 40,
                    power = 10, agility = 10, endurance = 10,
                    cognition = 10, insight = 10, presence = 10,
                    resolveProgression      = ClassDefinition.SaveProgression.Poor,
                    responseProgression     = ClassDefinition.SaveProgression.Poor,
                    focusProgression        = ClassDefinition.SaveProgression.Poor,
                    ignoreDifficultyScaling = true,
                    isInvulnerableTarget    = true,
                    xpValue                 = 0,
                    attackPattern = new List<PatternStep> { new PatternStep(null, PatternStep.TargetRule.None) },
                }
            },

            // Anchor (Wounded) (TR-10): as Anchor with lower max HP, so the HP tie-break picks it (M29-02)
            {
                EnemyIds.TrainingAnchorWounded,
                new EnemyDefinition(
                    enemy: EnemyIds.TrainingAnchorWounded,
                    name: "Anchor (Wounded)",
                    rules: "Stands still. As the Anchor, with lower max HP."
                )
                {
                    baseMaxHP               = 10,
                    power = 10, agility = 10, endurance = 10,
                    cognition = 10, insight = 10, presence = 10,
                    resolveProgression      = ClassDefinition.SaveProgression.Poor,
                    responseProgression     = ClassDefinition.SaveProgression.Poor,
                    focusProgression        = ClassDefinition.SaveProgression.Poor,
                    ignoreDifficultyScaling = true,
                    isInvulnerableTarget    = true,
                    xpValue                 = 0,
                    attackPattern = new List<PatternStep> { new PatternStep(null, PatternStep.TargetRule.None) },
                }
            },

            // Runner (TR-10): ducks behind the Impassable block on odd rounds (no line of sight), back on even rounds
            {
                EnemyIds.TrainingRunner,
                new EnemyDefinition(
                    enemy: EnemyIds.TrainingRunner,
                    name: "Runner",
                    rules: "Training mover. Ducks out of line of sight on odd rounds and steps back on even rounds. Can't be hurt and never attacks."
                )
                {
                    baseMaxHP               = 30,
                    fixedInitiativeRoll     = 20,
                    statBonuses             = new List<StatModifier> { new StatModifier(StatType.Initiative, 20, 1f, null, StatModifier.BonusType.Untyped) },
                    power = 10, agility = 10, endurance = 10,
                    cognition = 10, insight = 10, presence = 10,
                    resolveProgression      = ClassDefinition.SaveProgression.Poor,
                    responseProgression     = ClassDefinition.SaveProgression.Poor,
                    focusProgression        = ClassDefinition.SaveProgression.Poor,
                    ignoreDifficultyScaling = true,
                    isInvulnerableTarget    = true,
                    xpValue                 = 0,
                    attackPattern = new List<PatternStep>
                    {
                        new PatternStep(ActionIds.Move, PatternStep.TargetRule.None, moveToTile: new Vector2Int(5, 6)),
                        new PatternStep(ActionIds.Move, PatternStep.TargetRule.None, moveToTile: new Vector2Int(3, 4)),
                    },
                }
            },

            // Interceptor (TR-11): takes T = (2,4) on odd rounds, back to (4,4) on even rounds.
            // moveToTile ignores squad-planned destinations, so a squad move planned onto (2,4) gets blocked
            {
                EnemyIds.TrainingInterceptor,
                new EnemyDefinition(
                    enemy: EnemyIds.TrainingInterceptor,
                    name: "Interceptor",
                    rules: "Training mover. Takes a contested tile on odd rounds and steps back on even rounds. Can't be hurt and never attacks."
                )
                {
                    baseMaxHP               = 30,
                    fixedInitiativeRoll     = 20,
                    statBonuses             = new List<StatModifier> { new StatModifier(StatType.Initiative, 20, 1f, null, StatModifier.BonusType.Untyped) },
                    power = 10, agility = 10, endurance = 10,
                    cognition = 10, insight = 10, presence = 10,
                    resolveProgression      = ClassDefinition.SaveProgression.Poor,
                    responseProgression     = ClassDefinition.SaveProgression.Poor,
                    focusProgression        = ClassDefinition.SaveProgression.Poor,
                    ignoreDifficultyScaling = true,
                    isInvulnerableTarget    = true,
                    xpValue                 = 0,
                    attackPattern = new List<PatternStep>
                    {
                        new PatternStep(ActionIds.Move, PatternStep.TargetRule.None, moveToTile: new Vector2Int(2, 4)),
                        new PatternStep(ActionIds.Move, PatternStep.TargetRule.None, moveToTile: new Vector2Int(4, 4)),
                    },
                }
            },

            // Duelists (TR-12): equal initiative totals (fixed d20 + Initiative bonus, AGI 10 for both, so level scaling
            // shifts both modifiers alike). Quick 10 + 4 = 14 resolves before Steady 12 + 2 = 14 (higher modifier);
            // the two Steadies tie on modifier and fall to their per-unit tie-break. Weak unarmed attacks (POW 6)
            {
                EnemyIds.TrainingDuelistQuick,
                new EnemyDefinition(
                    enemy: EnemyIds.TrainingDuelistQuick,
                    name: "Duelist (Quick)",
                    rules: "Initiative drill enemy. Ties the Steady duelists' total but acts first with its higher modifier. Weak unarmed attacks."
                )
                {
                    baseMaxHP               = 20,
                    fixedInitiativeRoll     = 10,
                    statBonuses             = new List<StatModifier> { new StatModifier(StatType.Initiative, 4, 1f, null, StatModifier.BonusType.Untyped) },
                    power = 6, agility = 10, endurance = 10,
                    cognition = 10, insight = 10, presence = 10,
                    resolveProgression      = ClassDefinition.SaveProgression.Poor,
                    responseProgression     = ClassDefinition.SaveProgression.Poor,
                    focusProgression        = ClassDefinition.SaveProgression.Poor,
                    ignoreDifficultyScaling = true,
                    xpValue                 = 0,
                    attackPattern = new List<PatternStep>
                    {
                        new PatternStep(ActionIds.MeleeAttack, PatternStep.TargetRule.Nearest, approach: true),
                    },
                }
            },

            {
                EnemyIds.TrainingDuelistSteady,
                new EnemyDefinition(
                    enemy: EnemyIds.TrainingDuelistSteady,
                    name: "Duelist (Steady)",
                    rules: "Initiative drill enemy. Steady duelists tie with each other on initiative. Weak unarmed attacks."
                )
                {
                    baseMaxHP               = 20,
                    fixedInitiativeRoll     = 12,
                    statBonuses             = new List<StatModifier> { new StatModifier(StatType.Initiative, 2, 1f, null, StatModifier.BonusType.Untyped) },
                    power = 6, agility = 10, endurance = 10,
                    cognition = 10, insight = 10, presence = 10,
                    resolveProgression      = ClassDefinition.SaveProgression.Poor,
                    responseProgression     = ClassDefinition.SaveProgression.Poor,
                    focusProgression        = ClassDefinition.SaveProgression.Poor,
                    ignoreDifficultyScaling = true,
                    xpValue                 = 0,
                    attackPattern = new List<PatternStep>
                    {
                        new PatternStep(ActionIds.MeleeAttack, PatternStep.TargetRule.Nearest, approach: true),
                    },
                }
            },
            
            // Dummy (TR-13): mortal and idle, so Kill Units can drop it after an action is planned on it
            {
                EnemyIds.TrainingDummy,
                new EnemyDefinition(
                    enemy: EnemyIds.TrainingDummy,
                    name: "Dummy",
                    rules: "Idle training target that can be defeated."
                )
                {
                    baseMaxHP               = 20,
                    power = 10, agility = 10, endurance = 10,
                    cognition = 10, insight = 10, presence = 10,
                    resolveProgression      = ClassDefinition.SaveProgression.Poor,
                    responseProgression     = ClassDefinition.SaveProgression.Poor,
                    focusProgression        = ClassDefinition.SaveProgression.Poor,
                    ignoreDifficultyScaling = true,
                    xpValue                 = 0,
                    attackPattern = new List<PatternStep> { new PatternStep(null, PatternStep.TargetRule.None) },
                }
            },
                        // Executioners (M29 TR-14): both strike Meharel from beside her; the first always resolves first and kills her
            // at 1 HP, so the second's target is down when it acts (enemy retarget / Defend, M29-10). Hit on anything but a natural 1
            {
                EnemyIds.TrainingExecutionerFirst,
                new EnemyDefinition(
                    enemy: EnemyIds.TrainingExecutionerFirst,
                    name: "Executioner (First)",
                    rules: "Drill enemy. Always acts before the Second Executioner and hits on anything but a natural 1."
                )
                {
                    baseMaxHP               = 100,
                    fixedInitiativeRoll     = 20,
                    statBonuses             = new List<StatModifier>
                    {
                        new StatModifier(StatType.Initiative, 20, 1f, null, StatModifier.BonusType.Untyped),
                        new StatModifier(StatType.BaseAttackBonus, 20, 1f, null, StatModifier.BonusType.Untyped)
                    },
                    power = 30, agility = 10, endurance = 10,
                    cognition = 10, insight = 10, presence = 10,
                    resolveProgression      = ClassDefinition.SaveProgression.Poor,
                    responseProgression     = ClassDefinition.SaveProgression.Poor,
                    focusProgression        = ClassDefinition.SaveProgression.Poor,
                    ignoreDifficultyScaling = true,
                    isInvulnerableTarget    = true,
                    xpValue                 = 0,
                    attackPattern = new List<PatternStep>
                    {
                        new PatternStep(ActionIds.MeleeAttack, PatternStep.TargetRule.SpecificCharacterId, PregenIds.MeharelNueva)
                    },
                }
            },

            {
                EnemyIds.TrainingExecutionerSecond,
                new EnemyDefinition(
                    enemy: EnemyIds.TrainingExecutionerSecond,
                    name: "Executioner (Second)",
                    rules: "Drill enemy. Acts after the First Executioner; if its target is already down, it picks a new target or defends."
                )
                {
                    baseMaxHP               = 100,
                    fixedInitiativeRoll     = 10,
                    statBonuses             = new List<StatModifier>
                    {
                        new StatModifier(StatType.Initiative, 20, 1f, null, StatModifier.BonusType.Untyped),
                        new StatModifier(StatType.BaseAttackBonus, 20, 1f, null, StatModifier.BonusType.Untyped)
                    },
                    power = 30, agility = 10, endurance = 10,
                    cognition = 10, insight = 10, presence = 10,
                    resolveProgression      = ClassDefinition.SaveProgression.Poor,
                    responseProgression     = ClassDefinition.SaveProgression.Poor,
                    focusProgression        = ClassDefinition.SaveProgression.Poor,
                    ignoreDifficultyScaling = true,
                    isInvulnerableTarget    = true,
                    xpValue                 = 0,
                    attackPattern = new List<PatternStep>
                    {
                        new PatternStep(ActionIds.MeleeAttack, PatternStep.TargetRule.SpecificCharacterId, PregenIds.MeharelNueva)
                    },
                }
            },
        };

    public static EnemyDefinition Get(string id)
    {
        if (Definitions.TryGetValue(id, out EnemyDefinition enemy)) return enemy;

        Debug.LogWarning($"[EnemyDatabase] Enemy not found: {id}");
        return null;
    }
}
