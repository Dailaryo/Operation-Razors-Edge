using UnityEngine;
using System.Collections.Generic;

//The numbers one rules text can show (M33 3.4), by token name ("dc" fills {dc}). Each value is the text that replaces
//the token and, when there is a character, the breakdown its link opens. The builders cover the formulas effects
//use, so an effect reports a value in one line
public class RulesValues
{
    public class Value
    {
        public string text; //Shown in place of the token: "15", "2d6 + 3", or a formula with no character
        public StatBreakdown breakdown; //Opened by the value's link; null = plain text, no link
    }

    public readonly Unit user; //null = no character: builders report formulas
    private readonly Dictionary<string, Value> values = new Dictionary<string, Value>();

    public RulesValues(Unit user)
    {
        this.user = user;
    }

    public bool TryGet(string token, out Value value) => values.TryGetValue(token, out value);

    //The first value for a token wins; a second one is a data mistake (two effects reporting the same token)
    public void Add(string token, string text, StatBreakdown breakdown = null)
    {
        if (values.ContainsKey(token))
        {
            Debug.LogWarning($"[RulesValues] Token {{{token}}} reported twice; keeping the first");
            return;
        }
        values[token] = new Value { text = text, breakdown = breakdown };
    }

    //Class feature save DC: 10 + 1/2 class level + ability (Unit.GetClassFeatureDC)
    public void AddClassFeatureDC(string token, string classId, StatType ability, string label)
    {
        if (user == null)
        {
            string className = ClassDatabase.Definitions.TryGetValue(classId, out var classDef)
                ? classDef.displayName : classId;
            Add(token, $"10 + 1/2 {className} level + {StatBreakdowns.Abbreviation(ability)}");
            return;
        }

        var breakdown = StatBreakdowns.ClassFeatureDC(user, classId, ability, label);
        Add(token, breakdown.total.ToString(), breakdown);
    }

    //Character-level save DC: 10 + 1/2 character level + ability (Unit.GetCharacterLevelDC)
    public void AddCharacterLevelDC(string token, StatType ability, string label)
    {
        if (user == null)
        {
            Add(token, $"10 + 1/2 character level + {StatBreakdowns.Abbreviation(ability)}");
            return;
        }

        var breakdown = StatBreakdowns.CharacterLevelDC(user, ability, label);
        Add(token, breakdown.total.ToString(), breakdown);
    }

    //Power save DC: 10 + power level + key ability modifier (PsionicPowerDefinition.GetSaveDC)
    public void AddPowerDC(string token, PsionicPowerDefinition power)
    {
        if (user == null)
        {
            Add(token, $"10 + {power.powerLevel} (power level) + key ability modifier");
            return;
        }

        var breakdown = StatBreakdowns.PowerDC(user, power);
        Add(token, breakdown.total.ToString(), breakdown);
    }

    //Dice with an optional flat bonus: "2d6", "1d8 + 2".  The dice are the same for every character, so no breakdown
    public void AddDice(string token, int count, int sides, int flatBonus = 0)
    {
        string text = $"{count}d{sides}";
        if (flatBonus > 0) text += $" + {flatBonus}";
        else if (flatBonus < 0) text += $" - {-flatBonus}";
        Add(token, text);
    }

    //Effects that hold other effects (save gates, multi-target, target limits) pass their lists here, so a token
    //reported by a nested effect still fills
    public void AddFrom(IEnumerable<IActionEffect> effects)
    {
        if (effects == null) return;

        foreach (var effect in effects)
            if (effect is IRulesTextSource source) source.AddRulesValues(this);
    }
}
