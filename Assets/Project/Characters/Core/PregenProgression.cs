using System.Collections.Generic;
using UnityEngine;

// Applies a pregen's pre-written level plan for non-interactive builds (pregen Build, Debug Squad Level,
// Debug Grant XP with auto-apply on). The plan becomes a LevelUpDraft, so routes are validated and written
// by the same code as the level-up screens; the same drafts become the screens' pre-selected defaults
public static class PregenProgression
{
    public static void ApplyPlannedLevel(CharacterData data, int level)
    {
        var plan = PregenDatabase.GetPlan(data.characterId);
        if (plan == null) return;

        if (!plan.TryGetValue(level, out var step))
        {
            Warn(data, level, "no plan entry for this level");
            return;
        }

        var draft = LevelUpDraft.FromPlan(step, data);

        var problems = new List<string>();
        draft.ApplyTo(data, problems);
        foreach (var problem in problems)
            Warn(data, level, problem);

        var unresolved = draft.GetUnresolved(data);
        if (unresolved.Count > 0)
            Warn(data, level, "unresolved after plan: " + string.Join(", ", unresolved));
    }

    private static void Warn(CharacterData data, int level, string message)
    {
        Debug.LogWarning($"[PregenProgression] {data.name} level {level}: {message}");
    }
}