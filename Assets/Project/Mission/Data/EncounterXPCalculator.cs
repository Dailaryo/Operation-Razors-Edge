using UnityEngine;
using System.Collections.Generic;

public static class EncounterXPCalculator
{
    // Scaling thresholds from the design doc.
    // levelDelta = characterLevel - encounterLevel
    // Positive delta means the character is above the encounter level.
    private const int FullXPThreshold = 2; //delta <= this: full XP
    private const int HighXPThreshold = 3; //delta <= this: 75% XP
    private const int MidXPThreshold = 4; //delta <= this: 50% XP
    private const int LowXPThreshold = 5; //delta <= this: 25% XP
    private const int MinimalXPThreshold = 6; //delta <= this: 5% XP
    //delta > 6: no XP

    private const float HighXPRate = 0.75f;
    private const float MidXPRate = 0.5f;
    private const float LowXPRate = 0.25f;
    private const float MinimalXPRate = 0.05f;

    // Calculates scaled XP for a single character against a single encounter level.
    // encounterLevel is the effective level of the encounter — for combat encounters
    // this is the highest enemy level in the group; for skill challenges and other
    // non-combat encounters this is set by the EncounterDefinition directly.
    public static int Calculate(int baseXp, int encounterLevel, int characterLevel)
    {
        int delta = characterLevel - encounterLevel;

        if (delta <= FullXPThreshold) return baseXp;
        if (delta <= HighXPThreshold) return Mathf.RoundToInt(baseXp * HighXPRate);
        if (delta <= MidXPThreshold) return Mathf.RoundToInt(baseXp * MidXPRate);
        if (delta <= LowXPThreshold) return Mathf.RoundToInt(baseXp * LowXPRate);
        if (delta <= MinimalXPThreshold) return Mathf.RoundToInt(baseXp * MinimalXPRate);

        return 0;
    }

    // XP pool (GDD 3.2): the encounter's authored xpReward when set, otherwise the sum of the xpValue of every enemy
    // spawned in the encounter (reinforcements included; dead and removed enemies still count)
    public static int GetPool(EncounterData encounter, List<Unit> spawnedEnemies)
    {
        if (encounter.xpReward > 0) return encounter.xpReward;

        int pool = 0;
        foreach (Unit enemy in spawnedEnemies) pool += enemy.xpValue;
        return pool;
    }

    // Survivors share the pool (GDD 3.2): the pool divided by the number of survivors, rounded down, then scaled per
    // survivor by the level-gap table. Returns a Dictionary keyed by characterId for GrantXPToSquadScaled()
    public static Dictionary<string, int> CalculateShares(int pool, int encounterLevel, List<CharacterData> survivors)
    {
        var result = new Dictionary<string, int>();
        if (survivors.Count == 0) return result;

        int share = pool / survivors.Count;

        foreach (CharacterData character in survivors)
            result[character.characterId] = Calculate(share, encounterLevel, character.level);

        return result;
    }
}
