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

    //M32 (D1): base attack and base saves are each class's whole-number bonus at its own class level, added together
    public static int GetTotalBab(CharacterData data)
    {
        int total = 0;
        foreach (var classId in data.GetClassesInOrder())
        {
            var classDef = ClassDatabase.Get(classId);
            if (classDef != null) total += classDef.GetBAB(data.GetClassLevel(classId));
        }
        return total;
    }

    public static int GetTotalSave(CharacterData data,
        System.Func<ClassDefinition, ClassDefinition.SaveProgression> progression)
    {
        int total = 0;
        foreach (var classId in data.GetClassesInOrder())
        {
            var classDef = ClassDatabase.Get(classId);
            if (classDef != null) total += classDef.GetSaveBonus(progression(classDef), data.GetClassLevel(classId));
        }
        return total;
    }

    public static string Signed(int value)
    {
        return value >= 0 ? $"+{value}" : value.ToString();
    }
}