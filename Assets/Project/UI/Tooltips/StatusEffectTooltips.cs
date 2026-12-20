using UnityEngine;

//Status effect tooltips (M33 3.5): "effect:<effectName>" with the StatusEffect instance as context. Shows what is
//left of it and its description from sourceId (the owning power, action, feat, passive or condition). Tokens show
//formulas: an effect doesn't record who applied it, so there is no character to fill them for
public static class StatusEffectTooltips
{
    public static TooltipContent Provide(TooltipRequest request)
    {
        if (!(request.context is StatusEffect effect)) return null;

        string rules = null, flavor = null;
        if (SourceNames.TryGetText(effect.sourceId, out var definition))
        {
            if (!string.IsNullOrEmpty(definition.rules))
                rules = DefinitionLinks.Apply(RulesText.Fill(effect.sourceId, definition.rules, null));
            flavor = definition.flavor;
        }

        string tags = DefinitionLinks.Apply($"{Remaining(effect)} · {(effect.isHarmful ? "Harmful" : "Beneficial")}");
        return TooltipLayouts.Description(effect.DisplayName, tags, rules, flavor);
    }

    static string Remaining(StatusEffect effect)
    {
        if (effect.maintainerCount > 0) return $"[[{KeywordIds.Concentration}|Held by concentration]]";
        if (effect.lastsUntilHub) return "Until return to the Hub";
        if (effect.isPersistent || effect.duration <= 0) return "Until removed";
        return effect.duration == 1 ? "1 round left" : $"{effect.duration} rounds left";
    }
}