using UnityEngine;
using System.Collections.Generic;
using System.Text.RegularExpressions;

//Definition links (M33 3.4): any rules text can write [[id]] or [[id|shown text]], and it shows the definition's
//name (or the shown text) as a link to that definition's description tooltip ("def:<id>"). Works for every ID
//SourceNames can describe: keywords, conditions, actions, powers, feats, passives, classes, resources, and skills
//as "skill:<id>" (the ID may contain ':'). An unknown ID shows as plain text and logs one warning
public static class DefinitionLinks
{
    private static readonly Regex Markup = new Regex(@"\[\[([\w:]+)(?:\|([^\]]+))?\]\]");
    private static readonly HashSet<string> warned = new HashSet<string>();

    public static string Apply(string text)
    {
        if (string.IsNullOrEmpty(text) || text.IndexOf("[[") < 0) return text;
        
        return Markup.Replace(text, match =>
        {
            string id = match.Groups[1].Value;
            bool known = SourceNames.TryGetText(id, out var definition);
            string shown = match.Groups[2].Success ? match.Groups[2].Value : (known ? definition.name : id);

            if (!known)
            {
                if (warned.Add(id))
                    Debug.LogWarning($"[DefinitionLinks] No definition for link [[{id}]]");
                return shown;
            }

            return TooltipLayouts.Link($"def:{id}", shown);
        });
    }

    //Description tooltip for "def:<id>" (context: the Unit the text is about, or null for formulas).
    //Actions and powers add a tag line; tokens and links in it fill like rules text
    public static TooltipContent Provide(TooltipRequest request)
    {
        string id = request.Argument;
        if (!SourceNames.TryGetText(id, out var definition)) return null;

        var user = request.context as Unit;
        string tags = ActionTags(id);
        if (tags != null) tags = Apply(RulesText.Fill(id, tags, user));

        string rules = string.IsNullOrEmpty(definition.rules) ? null : Apply(RulesText.Fill(id, definition.rules, user));
        return TooltipLayouts.Description(definition.name, tags, rules, definition.flavor);
    }

    //"Standard action · Range {range} · {cost} · {uses} per combat", plus a power line:
    //"Power level 2 · Telepathy · Mind-affecting · Focus save DC {dc}". Null for anything that isn't an action or power
    static string ActionTags(string id)
    {
        ActionDefinition action = PowerDatabase.Definitions.TryGetValue(id, out var asPower) ? asPower
            : ActionDatabase.Definitions.TryGetValue(id, out var asAction) ? asAction : null;
        if (action == null) return null;

        var power = action as PsionicPowerDefinition;
        var parts = new List<string> { $"[[{ActionTypeKeyword(action)}]]" };

        if (action.maxRange > 0 || power != null) parts.Add("Range {range}");
        if (power != null || action.resourceCost > 0) parts.Add("{cost}");
        if (action.usesPerCombat > 0 || action.usesPerCombatByUnit != null) parts.Add("{uses} per combat");

        string tags = string.Join(" · ", parts);
        if (power == null) return tags;

        var powerParts = new List<string> { $"Power level {power.powerLevel}", power.discipline.ToString() };
        if ((power.descriptors & EffectDescriptor.MindAffecting) != 0) powerParts.Add($"[[{KeywordIds.MindAffecting}]]");
        if (power.saveType != null) powerParts.Add($"[[{SaveKeyword(power.saveType.Value)}]] save DC {{dc}}");

        return tags + "\n" + string.Join(" · ", powerParts);
    }

    static string ActionTypeKeyword(ActionDefinition action)
    {
        if (action.IsReaction) return KeywordIds.Reaction;
        if (action.consumesCategories.Contains(ActionDefinition.ActionCategory.Standard) &&
            action.consumesCategories.Contains(ActionDefinition.ActionCategory.Move)) return KeywordIds.FullRoundAction;

        switch (action.category)
        {
            case ActionDefinition.ActionCategory.Move: return KeywordIds.MoveAction;
            case ActionDefinition.ActionCategory.Swift: return KeywordIds.SwiftAction;
            case ActionDefinition.ActionCategory.Free: return KeywordIds.FreeAction;
            default: return KeywordIds.StandardAction;
        }
    }

    static string SaveKeyword(Unit.SaveType save)
    {
        switch (save)
        {
            case Unit.SaveType.Resolve: return KeywordIds.Resolve;
            case Unit.SaveType.Response: return KeywordIds.Response;
            default: return KeywordIds.Focus;
        }
    }
}
