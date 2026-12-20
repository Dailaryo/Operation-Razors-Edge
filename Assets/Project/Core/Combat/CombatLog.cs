using System.Collections.Generic;
using UnityEngine;

public class CombatLog
{
    static List<string> logEntries = new List<string>();

    //Fired whenever a new log entry is added (used by UI). Lines with a roll record arrive wrapped in a link tag
    public static System.Action<string> OnLogAdded;

    //M33: roll records by id (CombatLog lines link to them as "roll:<id>")
    static Dictionary<int, StatBreakdown> rolls = new Dictionary<int, StatBreakdown>();
    static int nextRollId;

    //M30: on while the level-up session builds its preview copies, so each pick doesn't re-log a whole level-up
    public static bool Muted;

    //roll: the parts behind the line (attack, damage, save), shown when the line is hovered. Null for plain lines
    public static void Add(string message, StatBreakdown roll = null)
    {
        if (Muted) return;
        logEntries.Add(message);
        Debug.Log(message);

        if (roll == null)
        {
            OnLogAdded?.Invoke(message);
            return;
        }

        //Ids never repeat, so a line still on screen from an earlier fight can't point at a newer roll
        int id = nextRollId++;
        rolls[id] = roll;
        OnLogAdded?.Invoke(TooltipLayouts.Link($"roll:{id}", message));
    }

    public static List<string> GetLog()
    {
        return logEntries;
    }

    //M33: the record behind a "roll:<id>" link, for its tooltip
    public static bool TryGetRoll(int id, out StatBreakdown roll) => rolls.TryGetValue(id, out roll);

    public static void Clear()
    {
        logEntries.Clear();
        rolls.Clear();
    }
}
