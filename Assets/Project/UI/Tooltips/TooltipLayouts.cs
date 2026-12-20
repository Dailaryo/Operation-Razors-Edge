using UnityEngine;
using System.Text;

//Tooltip layouts (M33 step 11), built as rich text for the window's title and body. All tooltip styling lives here:
//the link color, muted text (flavor, bonuses that don't stack) and the value column of breakdowns
public static class TooltipLayouts
{
    public const string LinkColor = "#8FC1FF";
    public const string MutedColor = "#9AA3AD";
    public const string WarningColor = "#FF9E80"; //Why something is unavailable
    private const string ValueColumn = "72%";

    //A link as every tooltip text shows it: colored, so it reads as something to hover
    public static string Link(string id, string text) => $"<link=\"{id}\"><color={LinkColor}>{text}</color></link>";

    //One line per part with its amount in a column, then the total, what it was compared against (its own section:
    //heading, parts, total, result) and the note. Base values (base 10, ranks, the d20) are unsigned and every other
    //part is signed. Lines that don't count are muted with their reason
    public static TooltipContent Breakdown(StatBreakdown breakdown)
    {
        var body = new StringBuilder();

        foreach (var line in breakdown.lines)
            body.AppendLine(LineText(line));

        body.Append($"<b>Total<pos={ValueColumn}>{breakdown.total}</b>");

        if (!string.IsNullOrEmpty(breakdown.versusLabel))
        {
            body.Append($"\n\n<b>vs {breakdown.versusLabel}</b>");
            if (breakdown.versus != null)
                foreach (var line in breakdown.versus.lines)
                    body.Append("\n" + LineText(line));

            body.Append($"\n<b>Total<pos={ValueColumn}>{breakdown.versusTotal}</b>");
            if (!string.IsNullOrEmpty(breakdown.outcome))
                body.Append($"\n\n<b>Result:</b> {breakdown.outcome}");
        }

        if (!string.IsNullOrEmpty(breakdown.note))
            body.Append($"\n<size=85%><color={MutedColor}>{breakdown.note}</color></size>");

        return new TooltipContent(breakdown.label, body.ToString());
    }

    //One breakdown line: label, then the amount in the value column
    static string LineText(StatBreakdown.Line line)
    {
        string amount = line.isBase ? line.amount.ToString() : Signed(line.amount);
        if (!Mathf.Approximately(line.multiplier, 1f)) amount += $" x{line.multiplier:0.##}";

        return line.counts
            ? $"{line.label}<pos={ValueColumn}>{amount}"
            : $"<color={MutedColor}>{line.label} ({line.mutedReason ?? "doesn't stack"})<pos={ValueColumn}>{amount}</color>";
    }

    //Optional tag line (action type, range, cost), the rules text, then flavor in muted italics
    public static TooltipContent Description(string title, string tags, string rules, string flavor)
    {
        var body = new StringBuilder();

        if (!string.IsNullOrEmpty(tags))
            body.Append($"<size=85%>{tags}</size>\n\n");

        body.Append(string.IsNullOrEmpty(rules) ? $"<color={MutedColor}>Description pending</color>" : rules);

        if (!string.IsNullOrEmpty(flavor))
            body.Append($"\n\n<color={MutedColor}><i>{flavor}</i></color>");


                return new TooltipContent(title, body.ToString());
    }

    //Flavor for a description pane: a muted italic paragraph after the rules, or "" when the ID has none (step 18)
    public static string FlavorFor(string ownerId) =>
        ownerId != null && SourceNames.TryGetText(ownerId, out var text) && !string.IsNullOrEmpty(text.flavor)
            ? $"\n\n<color={MutedColor}><i>{text.flavor}</i></color>"
            : "";

    static string Signed(int value) => value >= 0 ? $"+{value}" : value.ToString();
}
