using UnityEngine;

//M30: shared helpers for the level-up screens
public static class LevelUpStats
{
    //A throwaway Unit built from character data (the portrait cards' path), with build logging muted. Used to read
    //values only a Unit computes: max HP, the power point pool (key ability modifier), skill totals
    public static Unit CreateUnit(CharacterData data)
    {
        bool wasMuted = CombatLog.Muted;
        CombatLog.Muted = true;
        try
        {
            return CharacterFactory.CreatePlayerUnit(data);
        }
        finally
        {
            CombatLog.Muted = wasMuted;
        }
    }

    //Max HP and the power point pool (flat, never rolled; class table + key-ability bonus)
    public static void GetUnitStats(CharacterData data, out int maxHP, out int ppPool)
    {
        var unit = CreateUnit(data);
        maxHP = unit.GetMaxHP();
        ppPool = unit.powerPoints != null ? unit.powerPoints.max : 0;
    }

    public static string Signed(int value)
    {
        return value >= 0 ? $"+{value}" : value.ToString();
    }
}