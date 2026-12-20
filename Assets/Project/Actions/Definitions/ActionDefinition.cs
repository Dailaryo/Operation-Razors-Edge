using System.Collections.Generic;
using UnityEngine;

public class ActionDefinition
{
    public TargetType targetType;

    public bool requiresTarget;
    public bool dealsDamage;

    public int minRange;
    public int maxRange;
    public int cooldown;
    public int resourceCost = 0;
    public string resourceId; //M32: the class resource pool resourceCost is spent from (ResourceIds); null = none
    public bool requiresLoS;
    public bool provokesOA = false;
    public ReactionTrigger reactionTrigger = ReactionTrigger.None; //Reaction: planned normally, armed for the
                                                                   //round, fires on this trigger
    public bool IsReaction => reactionTrigger != ReactionTrigger.None;
    public int usesPerCombat = 0; //0 = unlimited. Counted when the action resolves; resets at combat start
    public System.Func<Unit, int> usesPerCombatByUnit; //Per-unit use limit (Knockout Punch: 1 per 4 levels); overrides usesPerCombat
    public string usesFormula; //M33: {uses} with no character when usesPerCombatByUnit is set ("1 per 4 levels")
    public int GetUsesPerCombat(Unit unit) => usesPerCombatByUnit != null ? usesPerCombatByUnit(unit) : usesPerCombat;
    public enum TargetingMode
    {
        None, //no target needed
        Tile, //select via grid check
        UI    //select via UI buttons
    }
    public enum ActionCategory
    {
        Move,
        Standard,
        Swift,
        Free
    }

    public enum AttackType
    {
        None,
        Melee,
        Ranged
    }

    public TargetingMode targetingMode;
    public StealthBreakProfile stealthBreakProfile = null;
    public ActionCategory category;

    public List<ActionCategory> consumesCategories;
    public List<IActionEffect> effects;

    public string actionID;

    public AttackType attackType;

    public StatType scalingStat = StatType.Power;

    public float scalingMultiplier = 1f;

    public ActionDefinition(
        string actionID, 
        TargetType targetType,
        bool requiresTarget,
        int minRange,
        int maxRange,
        int cooldown = 0,
        bool dealsDamage = false,
        TargetingMode targetingMode =
        TargetingMode.None,
        ActionCategory category = ActionCategory.Standard,
        List<ActionCategory> consumesCategories = null,
        List<IActionEffect> effects = null,
        AttackType attackType = AttackType.None,
        StatType scalingStat = StatType.Power,
        float scalingMultiplier = 1f,
        int resourceCost = 0,
        bool requiresLoS = true,
        string resourceId = null
    )
    {
        this.actionID = actionID;
        this.targetType = targetType;
        this.requiresTarget = requiresTarget;
        this.minRange = minRange;
        this.maxRange = maxRange;
        this.cooldown = cooldown;
        this.dealsDamage = dealsDamage;
        this.targetingMode = targetingMode;
        this.category = category;
        this.consumesCategories = consumesCategories ?? new List<ActionCategory> { category };
        this.effects = effects ?? new List<IActionEffect>();
        this.attackType = attackType;
        this.scalingStat = scalingStat;
        this.scalingMultiplier = scalingMultiplier;
        this.resourceCost = resourceCost;
        this.resourceId = resourceId;
        this.requiresLoS = requiresLoS;
    }

    //Effective range for this user. Psionic powers override this with manifester-level range bands
    public virtual int GetMaxRange(Unit source)
    {
        return maxRange;
    }

    //Automatic retarget at resolution (GDD 4.8.5): which way HP breaks a distance tie between candidates.
    //Default: lowest HP for actions against enemies, highest for ally actions (buffs). Heals and stabilization set Lowest
    public enum RetargetHP { Default, Lowest, Highest }
    public RetargetHP retargetHP = RetargetHP.Default;
    public bool PrefersLowestHPOnRetarget =>
        retargetHP == RetargetHP.Lowest || (retargetHP == RetargetHP.Default && targetType != TargetType.Ally);

    //Optional player-facing name. Unset: derived from the ID (psi_charm_person -> Charm Person, MeleeAttack -> Melee Attack)
    public string displayName;

    //M33: player-facing rules text (description pane, tooltips) and optional flavor. Unset rules text shows
    //"Description pending" (D5). Inherited by psionic powers. Authored in the sourcebook passes
    public string rulesText;
    public string flavorText; //M33: optional flavor, shown under the rules text in a different style
    public string DisplayName => string.IsNullOrEmpty(displayName) ? FormatActionName(actionID) : displayName;

    public static string FormatActionName(string actionId)
    {
        if (string.IsNullOrEmpty(actionId)) return "";

        string id = actionId.StartsWith("psi_") ? actionId.Substring(4) : actionId;
        var sb = new System.Text.StringBuilder();
        bool capitalizeNext = true;

        for (int i = 0; i < id.Length; i++)
        {
            char c = id[i];

            if (c == '_')
            {
                sb.Append(' ');
                capitalizeNext = true;
                continue;
            }

            //Split camelCase: a capital after a lowercase letter starts a new word
            if (char.IsUpper(c) && i > 0 && char.IsLower(id[i - 1]))
                sb.Append(' ');

            sb.Append(capitalizeNext ? char.ToUpper(c) : c);
            capitalizeNext = false;
        }

        return sb.ToString();
    }
}
