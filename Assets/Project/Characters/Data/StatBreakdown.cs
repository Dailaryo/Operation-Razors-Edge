using UnityEngine;
using System.Collections.Generic;

//A number and the parts it is built from (M33 3.3), for breakdown tooltips. Built with the same collection and stacking
//code the game uses, so the parts always match the number in play. Lines with counts = true add up to the total
//(multipliers apply after the flat parts, as in Unit.GetStat); lines with counts = false are typed bonuses beaten by a
//higher one of the same type, shown greyed as "does not stack"
public class StatBreakdown
{
    public class Line
    {
        public string label; //Display name: "Base", "AGI", or the modifier source's name (SourceNames)
        public string source; //Raw StatModifier.source ID (null for base and ability lines)
        public int amount;
        public StatModifier.BonusType? bonusType; //Null for base and ability lines
        public bool counts = true;
        public float multiplier = 1f; //Not 1: the line also multiplies the total after the flat parts
        public bool isBase; //A base value: shown unsigned
        public string mutedReason; //Why a line that doesn't count is muted; null = a bonus that doesn't stack
    }

    public string label;
    public int total;
    public string note; //Optional line shown under the parts ("Modifier +4: (score − 10) ÷ 2, rounded down")

    //What a roll was compared against (M33 fix 9), shown as its own section under the total: the opposing save or
    //skill, the DC, or Defense, with its parts and the result. versusLabel null = no comparison
    public string versusLabel;
    public int versusTotal;
    public StatBreakdown versus; //The opposing total's parts; null shows the number alone
    public string outcome; //"success", "saved (natural 20)", "hit"

    public void SetVersus(string againstLabel, int againstTotal, StatBreakdown againstParts, string result)
    {
        versusLabel = againstLabel;
        versusTotal = againstTotal;
        versus = againstParts;
        outcome = result;
    }
    public readonly List<Line> lines = new List<Line>();

    public StatBreakdown(string label)
    {
        this.label = label;
    }

    //A part that isn't a stat modifier: a base value, an ability modifier, armor, a class level.
    //source: optional ID for step 6's name lookup (a species, a passive)
    public void AddPart(string partLabel, int amount, string source = null)
    {
        lines.Add(new Line { label = partLabel, amount = amount, source = source });
    }

    //A base value (base 10, a base score, ranks, the d20): shown unsigned in tooltips; every other part is signed
    public void AddBase(string partLabel, int amount, string source = null)
    {
        lines.Add(new Line { label = partLabel, amount = amount, source = source, isBase = true });
    }

    //A part shown for information but not counted, muted with its reason ("lost: flat-footed")
    public void AddMutedPart(string partLabel, int amount, string reason)
    {
        lines.Add(new Line { label = partLabel, amount = amount, counts = false, mutedReason = reason });
    }

    public void AddModifier(StatModifier mod, bool counts)
    {
        lines.Add(new Line
        {
            label = SourceNames.Get(mod.source),
            source = mod.source,
            amount = mod.flatBonus,
            bonusType = mod.bonusType,
            counts = counts,
            multiplier = mod.multiplier
        });
    }

    //Copies another breakdown's lines into this one (Defense takes in its Defense-stat modifiers, for example).
    //The caller sets this breakdown's total
    public void AddLines(StatBreakdown part)
    {
        lines.AddRange(part.lines);
    }

    //One line for debug logs: "POW +8, Improved Combat Martial Arts +1, Tactical Uplink +2". A bonus beaten by a higher
    //one of the same type is marked, and a line that also multiplies shows its multiplier
    public string ToInlineString()
    {
        var parts = new List<string>();

        foreach (var line in lines)
        {
            string text = $"{line.label} {(line.amount >= 0 ? "+" : "")}{line.amount}";
            if (!Mathf.Approximately(line.multiplier, 1f)) text += $" x{line.multiplier:0.##}";
            if (!line.counts) text += $" ({line.mutedReason ?? "doesn't stack"})";
            parts.Add(text);
        }

        return string.Join(", ", parts);
    }
}
