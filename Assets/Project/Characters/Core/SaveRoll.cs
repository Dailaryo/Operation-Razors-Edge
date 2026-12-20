using UnityEngine;

//Result of a saving throw: the total plus the natural d20 roll. Comparing it against a DC applies the d20 rule:
//natural 20 always succeeds, natural 1 always fails. Prints as the total (with the natural roll on a 1 or 20).
//No implicit conversion to int on purpose: use .total where a plain number is needed
public class SaveRoll
{
    public readonly int total;
    public readonly int natural;
    public StatBreakdown parts; //M33: the d20 and every save part (Unit.RollSave), shown on the log line's tooltip

    public SaveRoll(int total, int natural)
    {
        this.total = total;
        this.natural = natural;
    }

    public bool AutoSuccess => natural == 20;
    public bool AutoFail => natural == 1;

    public bool Beats(int dc) => AutoSuccess || (!AutoFail && total >= dc);

    public static bool operator >=(SaveRoll save, int dc) => save.Beats(dc);
    public static bool operator <=(SaveRoll save, int dc) => !save.Beats(dc + 1);
    public static bool operator >(SaveRoll save, int dc) => save.Beats(dc + 1);
    public static bool operator <(SaveRoll save, int dc) => !save.Beats(dc);

    //Situational bonuses added after the roll (Psychic Crush's Resolve bonus) keep the natural roll
    public static SaveRoll operator +(SaveRoll save, int bonus)
    {
        var sum = new SaveRoll(save.total + bonus, save.natural);
        if (save.parts != null && bonus != 0)
        {
            sum.parts = new StatBreakdown(save.parts.label);
            sum.parts.AddLines(save.parts);
            sum.parts.AddPart("Situational", bonus);
            sum.parts.total = sum.total;
        }
        else sum.parts = save.parts;
        return sum;
    }

    //The roll's parts with the DC it was against, for CombatLog.Add. dcParts: how the DC is built, when the caller has it
    public StatBreakdown Record(int dc, StatBreakdown dcParts = null)
    {
        if (parts == null) return null;

        string result = Beats(dc) ? "saved" : "failed";
        if (AutoSuccess) result += " (natural 20)";
        else if (AutoFail) result += " (natural 1)";

        parts.SetVersus("DC", dc, dcParts, result);
        return parts;
    }

    public override string ToString() =>
        AutoSuccess || AutoFail ? $"{total} (natural {natural})" : total.ToString();
}
