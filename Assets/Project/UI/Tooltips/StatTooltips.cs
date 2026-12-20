using UnityEngine;

//Breakdown tooltips for a character's numbers (M33 3.5): "stat:<name>" with the Unit as context, built when the
//tooltip opens. Names: attr:<StatType> (Power...), hp, bab, defense, resolve, response, focus, initiative, melee,
//ranged, damage, speed, massive, pp, ml, resource:<resourceId>, skill:<SkillType>.
//Screens show these values through Build too, so the number shown and its breakdown can't differ
public static class StatTooltips
{
    public static TooltipContent Provide(TooltipRequest request)
    {
        if (!(request.context is Unit unit)) return null;

        var breakdown = Build(unit, request.Argument);
        return breakdown != null ? TooltipLayouts.Breakdown(breakdown) : null;
    }

    public static StatBreakdown Build(Unit unit, string name)
    {
        int cut = name.IndexOf(':');
        string kind = cut < 0 ? name : name.Substring(0, cut);
        string argument = cut < 0 ? "" : name.Substring(cut + 1);

        switch (kind)
        {
            case "attr":
                return System.Enum.TryParse(argument, out StatType attribute) ? StatBreakdowns.Attribute(unit, attribute) : null;
            case "hp": return StatBreakdowns.MaxHP(unit);
            case "bab": return StatBreakdowns.BAB(unit);
            case "defense": return StatBreakdowns.Defense(unit);
            case "resolve": return StatBreakdowns.Save(unit, Unit.SaveType.Resolve);
            case "response": return StatBreakdowns.Save(unit, Unit.SaveType.Response);
            case "focus": return StatBreakdowns.Save(unit, Unit.SaveType.Focus);
            case "initiative": return StatBreakdowns.Initiative(unit);
            case "melee": return StatBreakdowns.Attack(unit, true);
            case "ranged": return StatBreakdowns.Attack(unit, false);
            case "damage": return StatBreakdowns.MeleeDamageBonus(unit);
            case "speed": return StatBreakdowns.MoveSpeed(unit);
            case "massive": return StatBreakdowns.MassiveDamageThreshold(unit);
            case "pp": return StatBreakdowns.PowerPoints(unit);
            case "ml": return StatBreakdowns.ManifesterLevel(unit);
            case "resource": return StatBreakdowns.ResourceMax(unit, argument);
            case "skill":
                return System.Enum.TryParse(argument, out SkillType skill) ? StatBreakdowns.Skill(unit, skill) : null;
            default:
                return null;
        }
    }
}