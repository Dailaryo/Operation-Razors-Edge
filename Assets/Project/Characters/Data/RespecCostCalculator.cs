using UnityEngine;

public static class RespecCostCalculator
{
    //Respec cost counts respecs across the whole squad: the first in a campaign is free, every later one costs,
    //whichever character it is (SquadManager.squadRespecCount, finalized respecs only)
    public static int Calculate(CharacterData data)
    {
        int respecs = SquadManager.Instance != null ? SquadManager.Instance.squadRespecCount : 0;
        if (respecs == 0) return 0;

        return 50 * data.level * (respecs * respecs);
    }
}
