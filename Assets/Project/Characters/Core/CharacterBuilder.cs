using System.Collections.Generic;
using UnityEngine;

public static class CharacterBuilder
{
    //Rebuilds all progression from scratch: reset, species, background (level 0, no class), then levels to target.
    //M32 (D9): each level replays the class it was taken in (classHistory); past the stored history, the default class
    //(CharacterData.GetDefaultLevelUpClassId). Used by pregen Build(), respec, creation, loading and Debug Squad Level,
    //so all of them produce identical characters
    //startingClassId: the level-1 class when there is no history to replay (pregen Build). Ignored otherwise
    public static void BuildToLevel(CharacterData data, int targetLevel, string startingClassId = null)
    {
        int xpProgress = data.xp; //progress within the current level, preserved across the rebuild
        var history = new List<string>(data.classHistory); //ResetToLevelOne clears it; replayed below

        data.ResetToLevelOne();

        var species = SpeciesDatabase.Get(data.speciesId);
        if (species != null) species.Apply(data);

        //Background skill picks become class skills here; competence for overlaps comes with each class's first level
        var background = BackgroundDatabase.Get(data.backgroundId);
        if (background != null) background.Apply(data);

        //Level directly rather than via GainXP: from level 0 the XP totals skip the 0 -> 1 step.
        //Builds are non-interactive, so pregens follow their route automatically
        while (data.level < targetLevel)
            data.LevelUp(GetBuildClassId(data, history, startingClassId), autoApplyRoute: true);

        data.xp = xpProgress;
        data.xpToNextLevel = CharacterProgression.GetXPToNextLevel(data.level);
        data.hpDamage = 0;
    }

    //The class for the next level of a rebuild: the stored history, then the default class rule; with no history at all
    //(a pregen's first build), the starting class given to BuildToLevel
    static string GetBuildClassId(CharacterData data, List<string> history, string startingClassId)
    {
        if (data.level < history.Count) return history[data.level]; //level not yet incremented: index = next level - 1
        return data.GetDefaultLevelUpClassId() ?? startingClassId;
    }
}