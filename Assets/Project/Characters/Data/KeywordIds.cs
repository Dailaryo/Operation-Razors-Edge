using UnityEngine;

//Glossary terms (M33 3.4) that no other definition describes. Conditions are StatusEffectIds and class resources
//are ResourceIds, and actions, feats and passives link to their own IDs, so none of those are repeated here.
//Rules text links any of them with [[id]] (DefinitionLinks)
public static class KeywordIds
{
    //Saves and checks
    public const string Resolve = "kw_resolve";
    public const string Response = "kw_response";
    public const string Focus = "kw_focus";
    public const string SavingThrow = "kw_saving_throw";
    public const string SaveDC = "kw_save_dc";

    //Combat
    public const string Defense = "kw_defense";
    public const string BaseAttackBonus = "kw_base_attack_bonus";
    public const string Initiative = "kw_initiative";
    public const string FlatFooted = "kw_flat_footed";
    public const string AttackOfOpportunity = "kw_attack_of_opportunity";
    public const string Threatened = "kw_threatened";
    public const string LineOfSight = "kw_line_of_sight";
    public const string MissChance = "kw_miss_chance";
    public const string DamageReduction = "kw_damage_reduction";
    public const string MassiveDamage = "kw_massive_damage";
    public const string Unarmed = "kw_unarmed";
    public const string Proficiency = "kw_proficiency";

    //Actions
    public const string StandardAction = "kw_standard_action";
    public const string MoveAction = "kw_move_action";
    public const string SwiftAction = "kw_swift_action";
    public const string FreeAction = "kw_free_action";
    public const string FullRoundAction = "kw_full_round_action";
    public const string Reaction = "kw_reaction";

    //Health
    public const string HitDice = "kw_hit_dice";
    public const string Disabled = "kw_disabled";
    public const string Dying = "kw_dying";
    public const string Stable = "kw_stable";

    //Bonuses
    public const string BonusTypes = "kw_bonus_types";

    //Psionics
    public const string PowerPoints = "kw_power_points";
    public const string ManifesterLevel = "kw_manifester_level";
    public const string PowerLevel = "kw_power_level";
    public const string Augment = "kw_augment";
    public const string Concentration = "kw_concentration";
    public const string MindAffecting = "kw_mind_affecting";
    public const string PowerResistance = "kw_power_resistance";

    //Classes and skills
    public const string ClassSkill = "kw_class_skill";
    public const string TrainedOnly = "kw_trained_only";
    public const string Apotheosis = "kw_apotheosis";
    public const string CyberneticCapacity = "kw_cybernetic_capacity";
}