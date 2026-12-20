using UnityEngine;
using System.Collections.Generic;
using System.Text.RegularExpressions;

//Rules text tokens (M33 3.4): fills {range}, {uses}, {cost}, {dc} and any token an effect reports ({damage},
//{duration}) with live numbers for the character, each number with a breakdown linked as "rules:<ownerId>:<token>"
//(the link's context is the Unit). With no character, tokens show their formulas. Owners: actions and powers (their
//definition, then their effects) and feats and passives (the status effects they grant)
public static class RulesText
{
    private static readonly Regex Token = new Regex(@"\{(\w+)\}");
    private static readonly HashSet<string> warned = new HashSet<string>();

    //Rules text with its tokens filled.  ownerId: the action, power, feat or passive the text belongs to
    public static string Fill(string ownerId, string rulesText, Unit user)
    {
        if (string.IsNullOrEmpty(rulesText) || rulesText.IndexOf('{') < 0) return rulesText;

        var values = Collect(ownerId, user);
        return Token.Replace(rulesText, match =>
        {
            string token = match.Groups[1].Value;
            if (!values.TryGet(token, out var value))
            {
                if (warned.Add(ownerId + ":" + token))
                    Debug.LogWarning($"[RulesText] {ownerId}: nothing reports {{{token}}}");
                return match.Value;
            }

            return value.breakdown != null
                ? TooltipLayouts.Link($"rules:{ownerId}:{token}", value.text)
                : value.text;
        });
    }

    //Every value an owner's text can show
    public static RulesValues Collect(string ownerId, Unit user)
    {
        var values = new RulesValues(user);

        if (PowerDatabase.Definitions.TryGetValue(ownerId, out var power))
            AddActionValues(power, values);
        else if (ActionDatabase.Definitions.TryGetValue(ownerId, out var action))
            AddActionValues(action, values);
        else if (FeatDatabase.Definitions.TryGetValue(ownerId, out var feat))
            AddEffectValues(feat.effectSource, values);
        else if (PassiveDatabase.Definitions.TryGetValue(ownerId, out var passive))
            AddEffectValues(passive.effectSource, values);
        else
            Debug.LogWarning($"[RulesText] '{ownerId}' is not an action, power, feat or passive");

        return values;
    }

    //Tooltip for a value link ("rules:<ownerId>:<token>", context = the Unit), recomputed when it opens
    public static TooltipContent Provide(TooltipRequest request)
    {
        string argument = request.Argument;
        int cut = argument.LastIndexOf(':');
        if (cut <= 0 || !(request.context is Unit user)) return null;

        var values = Collect(argument.Substring(0, cut), user);
        if (!values.TryGet(argument.Substring(cut + 1), out var value) || value.breakdown == null) return null;

        return TooltipLayouts.Breakdown(value.breakdown);
    }

    static void AddActionValues(ActionDefinition action, RulesValues values)
    {
        values.Add("range", Range(action, values.user));

        int uses = values.user != null ? action.GetUsesPerCombat(values.user) : action.usesPerCombat;
        if (uses > 0)
            values.Add("uses", uses.ToString());
        else if (values.user == null && action.usesPerCombatByUnit != null)
            values.Add("uses", action.usesFormula ?? "varies by level");

        var power = action as PsionicPowerDefinition;
        if (power != null)
            values.Add("cost", $"{power.basePowerPointCost} PP");
        else if (action.resourceCost > 0)
            values.Add("cost", $"{action.resourceCost} {SourceNames.Get(action.resourceId)}");

        if (power != null && power.saveType != null)
            values.AddPowerDC("dc", power);

        values.AddFrom(action.effects);
    }

    static void AddEffectValues(IEffectSource effectSource, RulesValues values)
    {
        if (effectSource == null) return;

        foreach (var effect in effectSource.GetEffects(values.user))
            if (effect is IRulesTextSource source) source.AddRulesValues(values);
    }

    //Tiles and feet as the game uses them; a power's range band show its formula when there is no character
    static string Range(ActionDefinition action, Unit user)
    {
        if (action is PsionicPowerDefinition power)
        {
            switch (power.rangeBand)
            {
                case PsionicPowerDefinition.PowerRange.Personal: return "personal";
                case PsionicPowerDefinition.PowerRange.Touch: return "touch";
                case PsionicPowerDefinition.PowerRange.Close:
                    if (user == null) return "close (5 tiles + 1 per 2 manifester levels)";
                    break;
                case PsionicPowerDefinition.PowerRange.Medium:
                    if (user == null) return "medium (20 tiles + 2 per manifester level)";
                    break;
                case PsionicPowerDefinition.PowerRange.Long:
                    if (user == null) return "long (80 tiles + 8 per manifester level)";
                    break;
            }
        }

        int tiles = user != null ? action.GetMaxRange(user) : action.maxRange;
        return tiles == 1 ? "1 tile (5 ft)" : $"{tiles} tiles ({tiles * 5} ft)";
    }
}
