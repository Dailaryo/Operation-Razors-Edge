using System.Collections.Generic;
using UnityEngine;

public static class KeywordDatabase
{
    public static Dictionary<string, KeywordDefinition> Definitions =
        new Dictionary<string, KeywordDefinition>()
        {
            //Saves and checks
            { KeywordIds.Resolve, new KeywordDefinition(KeywordIds.Resolve, "Resolve",
                "Saving throw against physical threats such as poison, disease and massive damage. Based on END.") },
            { KeywordIds.Response, new KeywordDefinition(KeywordIds.Response, "Response",
                "Saving throw for dodging area effects and other dangers that need quick reactions. Based on AGI.") },
            { KeywordIds.Focus, new KeywordDefinition(KeywordIds.Focus, "Focus",
                "Saving throw against mind-affecting effects and mental assault. Based on INS.") },
            { KeywordIds.SavingThrow, new KeywordDefinition(KeywordIds.SavingThrow, "Saving throw",
                "A d20 roll plus your save bonus against an effect's DC. A natural 20 always succeeds; a natural 1 always fails.") },
            { KeywordIds.SaveDC, new KeywordDefinition(KeywordIds.SaveDC, "Save DC",
                "The number a saving throw must meet, usually 10 + half the source's level (or the power's level) + an ability modifier.") },

            //Combat
            { KeywordIds.Defense, new KeywordDefinition(KeywordIds.Defense, "Defense",
                "How hard you are to hit: 10 + AGI modifier + armor + natural armor + other bonuses. An attack hits if its total meets or beats it.") },
            { KeywordIds.BaseAttackBonus, new KeywordDefinition(KeywordIds.BaseAttackBonus, "Base attack bonus",
                "Your attack bonus from class levels, added to every attack roll. Each class adds its own: full, ¾ or ½ of its level.") },
            { KeywordIds.Initiative, new KeywordDefinition(KeywordIds.Initiative, "Initiative",
                "Sets turn order: d20 + AGI modifier + Initiative bonuses, rolled when combat starts.") },
            { KeywordIds.FlatFooted, new KeywordDefinition(KeywordIds.FlatFooted, "Flat-footed",
                "Before your first action in combat. You lose your AGI bonus to Defense and can't take attacks of opportunity.") },
            { KeywordIds.AttackOfOpportunity, new KeywordDefinition(KeywordIds.AttackOfOpportunity, "Attack of opportunity",
                "A free melee attack an enemy takes when you leave a tile it threatens, or make a ranged attack or other provoking action next to it. Normally one per round.") },
            { KeywordIds.Threatened, new KeywordDefinition(KeywordIds.Threatened, "Threatened",
                "A tile an enemy can reach with a melee attack, normally the tiles next to it.") },
            { KeywordIds.LineOfSight, new KeywordDefinition(KeywordIds.LineOfSight, "Line of sight",
                "A clear line from you to the target. Ranged attacks and most powers need it; walls and full cover block it.") },
            { KeywordIds.MissChance, new KeywordDefinition(KeywordIds.MissChance, "Miss chance",
                "A percentage chance that an attack that would hit misses anyway, from concealment or effects such as blurring.") },
            { KeywordIds.DamageReduction, new KeywordDefinition(KeywordIds.DamageReduction, "Damage reduction",
                "DR X/— subtracts X from the damage of each hit you take.") },
            { KeywordIds.MassiveDamage, new KeywordDefinition(KeywordIds.MassiveDamage, "Massive damage",
                "A single hit at or above your threshold (END score + 2 × level) that leaves you above 0 HP forces a DC 15 Resolve save. Failure drops you to −1 HP and dying.") },
            { KeywordIds.Unarmed, new KeywordDefinition(KeywordIds.Unarmed, "Unarmed",
                "Fighting without a weapon. Unarmed strikes use your melee attack bonus; feats such as Brawl and Combat Martial Arts improve them.") },
            { KeywordIds.Proficiency, new KeywordDefinition(KeywordIds.Proficiency, "Proficiency",
                "Weapon and armor training from feats. Attacking with a weapon you aren't proficient with gives −4 on attack rolls.") },

            //Actions
            { KeywordIds.StandardAction, new KeywordDefinition(KeywordIds.StandardAction, "Standard action",
                "Your main action each round: an attack, a power or most class abilities.") },
            { KeywordIds.MoveAction, new KeywordDefinition(KeywordIds.MoveAction, "Move action",
                "Moving up to your speed, or another action of similar length. You can give up your standard action for a second move.") },
            { KeywordIds.SwiftAction, new KeywordDefinition(KeywordIds.SwiftAction, "Swift action",
                "A very quick action, taken alongside your standard and move actions.") },
            { KeywordIds.FreeAction, new KeywordDefinition(KeywordIds.FreeAction, "Free action",
                "Takes almost no time and doesn't use up your standard or move action.") },
            { KeywordIds.FullRoundAction, new KeywordDefinition(KeywordIds.FullRoundAction, "Full-round action",
                "Uses both your standard and move actions for the round.") },
            { KeywordIds.Reaction, new KeywordDefinition(KeywordIds.Reaction, "Reaction",
                "An action you arm in advance that fires when its trigger happens, outside turn order. It uses your attacks-of-opportunity count for the round.") },

            //Health
            { KeywordIds.HitDice, new KeywordDefinition(KeywordIds.HitDice, "Hit dice",
                "The die each class level adds to your hit points (d6 to d12), plus your END modifier per level.") },
            { KeywordIds.Disabled, new KeywordDefinition(KeywordIds.Disabled, "Disabled",
                "At exactly 0 HP. You can still move, but a standard action costs 1 HP once it's done, leaving you dying.") },
            { KeywordIds.Dying, new KeywordDefinition(KeywordIds.Dying, "Dying",
                "Below 0 HP. You lose 1 HP each round unless you stabilize (DC 20 Resolve save), and die at minus your END score. Ordinary enemies die at 0 HP instead.") },
            { KeywordIds.Stable, new KeywordDefinition(KeywordIds.Stable, "Stable",
                "Below 0 HP but no longer losing HP. Healing brings you back.") },

            //Bonuses
            { KeywordIds.BonusTypes, new KeywordDefinition(KeywordIds.BonusTypes, "Bonus types",
                "Bonuses of the same type don't stack; only the highest counts. Untyped and dodge bonuses always stack. Of penalties of one type, only the worst counts.") },

            //Psionics
            { KeywordIds.PowerPoints, new KeywordDefinition(KeywordIds.PowerPoints, "Power points",
                "The pool you spend to manifest psionic powers: each psionic class's table at its level, plus key ability modifier × manifester level ÷ 2. A Power Crystal's points are spent first. Restored by resting.") },
            { KeywordIds.ManifesterLevel, new KeywordDefinition(KeywordIds.ManifesterLevel, "Manifester level",
                "Your level for psionic powers. It sets range, duration, how far you can augment and your checks against power resistance.") },
            { KeywordIds.PowerLevel, new KeywordDefinition(KeywordIds.PowerLevel, "Power level",
                "A power's level, 1 to 9. It costs 2 × level − 1 power points, and its save DC is 10 + power level + your key ability modifier.") },
            { KeywordIds.Augment, new KeywordDefinition(KeywordIds.Augment, "Augment",
                "Spending extra power points on a power to strengthen it. Total points spent can't exceed your manifester level.") },
            { KeywordIds.Concentration, new KeywordDefinition(KeywordIds.Concentration, "Concentration",
                "Keeping a power going, or manifesting while threatened or hurt, can call for an Autohypnosis check. Failing ends or loses the power.") },
            { KeywordIds.MindAffecting, new KeywordDefinition(KeywordIds.MindAffecting, "Mind-affecting",
                "Effects that work on the mind, such as fear, charm and compulsion. Usually resisted with Focus saves; some traits grant immunity.") },
            { KeywordIds.PowerResistance, new KeywordDefinition(KeywordIds.PowerResistance, "Power resistance",
                "A defense against psionics: the manifester must beat it with d20 + manifester level, or the power has no effect on you.") },

            //Classes and skills
            { KeywordIds.ClassSkill, new KeywordDefinition(KeywordIds.ClassSkill, "Class skill",
                "+3 on the skill once you have at least 1 rank. A background pick that your class also lists gains +1 competence instead.") },
            { KeywordIds.TrainedOnly, new KeywordDefinition(KeywordIds.TrainedOnly, "Trained only",
                "Can't be attempted without at least 1 rank.") },
            { KeywordIds.Apotheosis, new KeywordDefinition(KeywordIds.Apotheosis, "Apotheosis",
                "The capstone of a level-10 path, gained at level 20 in that class.") },
            { KeywordIds.CyberneticCapacity, new KeywordDefinition(KeywordIds.CyberneticCapacity, "Cybernetic capacity",
                "How many implants you can run: 2 + END modifier (minimum 1). Each implant over capacity gives −2 on Resolve and Response saves.") },
        };

    public static KeywordDefinition Get(string id)
    {
        if (Definitions.TryGetValue(id, out KeywordDefinition keyword)) return keyword;

        Debug.LogWarning($"[KeywordDatabase] Keyword not found: {id}");
        return null;
    }
}