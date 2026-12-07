using System.Collections.Generic;
using UnityEngine;

public static class NarrativeFlagManager
{
    //Flags live in memory only (M30): the save file stores them, Load restores them, New Game clears them.
    //They used to be written to PlayerPrefs too, which leaked unsaved flags into later sessions,
    //and ClearAll's PlayerPrefs.DeleteAll wiped the difficulty and other preferences
    private static Dictionary<string, int> Flags = new Dictionary<string, int>();

    public static void SetFlag(string key, int value)
    {
        Flags[key] = value;
    }

    public static int GetFlag(string key)
    {
        if (Flags.TryGetValue(key, out int cached)) return cached;

        return 0;
    }

    public static bool HasFlag(string key)
    {
        return GetFlag(key) != 0;
    }

    public static void ClearAll()
    {
        Flags.Clear();
    }

    public static List<string> GetAllKeys()
    {
        return new List<string>(Flags.Keys);
    }
}
