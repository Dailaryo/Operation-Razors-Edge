using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Text;
using TMPro;
using static LevelUpStats;

//M30 level-up Summary screen, shown for every level just before Confirm (M31 D11): what the level grants (compared with
//session.LeveledBase: the level applied, no picks) and the totals with this level's picks applied (session.Preview).
//Confirm lists the picks themselves. HP shows the hit die result and the Endurance modifier (the roll is also logged);
//a natural 1 can be rerolled here by choice (purists keep it)
//M31: on a new character's first level it opens with the character being created (AppendCreationReview)
public class SummaryScreen : LevelUpScreen
{
    [SerializeField] private TMP_Text summaryText;
    [SerializeField] private Button rerollHitDieButton;

    public override LevelUpUIController.Screen ScreenId => LevelUpUIController.Screen.Summary;

    public override void Show(LevelUpUIController session)
    {
        if (rerollHitDieButton != null)
        {
            rerollHitDieButton.onClick.RemoveAllListeners();
            rerollHitDieButton.onClick.AddListener(session.RerollHitDie);
            rerollHitDieButton.gameObject.SetActive(session.CanRerollHitDie());
        }

        if (summaryText == null) return;

        var before = session.Character;
        var after = session.LeveledBase;
        var classDef = ClassDatabase.Get(after.classId);
        var sb = new StringBuilder();

        //M31: a new character's Summary opens with the character being created
        if (session.CreationDraft != null && session.CreationDraft.pointBuy && session.CanChangeClass)
            AppendCreationReview(sb, session);

        //Hit points: max HP from built units (every source counts). The total includes this level's picks (an Endurance
        //increase raises HP for every level); the level's own gain is broken down from its roll
        GetUnitStats(before, out int hpBefore, out int ppBefore);
        GetUnitStats(session.Preview, out int hpFinal, out int ppFinal);

        int roll = after.hitDieRolls.Count > 0 ? after.hitDieRolls[after.hitDieRolls.Count - 1] : 0;
        int endMod = CharacterProgression.GetAbilityModifier(after.GetAttributeScore(StatType.Endurance));
        int endModFinal = CharacterProgression.GetAbilityModifier(session.Preview.GetAttributeScore(StatType.Endurance));
        int levelGain = after.baseMaxHP - before.baseMaxHP;
        string die = classDef != null ? $"d{classDef.hitDie} " : "";
        string rollKind = session.NewLevel <= 1 ? "maximum" : "roll";

        sb.AppendLine($"Hit points: {hpBefore} -> {hpFinal}");
        sb.AppendLine($"   This level: {die}{rollKind} {roll} {Signed(endMod)} Endurance = +{levelGain}");
        if (endModFinal != endMod)
            sb.AppendLine($"   Endurance increase: {Signed(endModFinal - endMod)} HP for every level");
        if (session.CanRerollHitDie())
            sb.AppendLine("   Natural 1: reroll it, or keep it.");

        if (classDef != null)
        {
            sb.AppendLine($"Base attack bonus: {Signed(classDef.GetBAB(before.level))} -> {Signed(classDef.GetBAB(after.level))}");
            sb.AppendLine($"Base saves: Resolve {SaveChange(classDef, classDef.resolveSave, before, after)}, " +
                          $"Response {SaveChange(classDef, classDef.responseSave, before, after)}, " +
                          $"Focus {SaveChange(classDef, classDef.focusSave, before, after)}");
        }

        //Class features unlocked by the class level table at this level
        var newFeatures = new List<string>();
        foreach (var id in after.unlockedActions)
            if (!before.unlockedActions.Contains(id))
                newFeatures.Add(ActionDatabase.Get(id)?.DisplayName ?? id);
        foreach (var id in after.unlockedPassiveIds)
            if (!before.unlockedPassiveIds.Contains(id))
                newFeatures.Add(PassiveDatabase.Get(id)?.displayName ?? id);

        sb.AppendLine(newFeatures.Count > 0
            ? "New class features: " + string.Join(", ", newFeatures)
            : "New class features: none at this level");

        if (classDef?.resource != null)
            sb.AppendLine($"{classDef.resource.displayName} maximum: " +
                          $"{classDef.resource.GetMaxAtLevel(before.level)} -> {classDef.resource.GetMaxAtLevel(after.level)}");

        if (classDef != null && classDef.isPsionicClass)
        {
            sb.AppendLine($"Manifester level: {before.manifesterLevel} -> {after.manifesterLevel}");
            sb.AppendLine($"Power points: {ppBefore} -> {ppFinal}"); //with this level's picks (a key ability increase counts)
        }

        summaryText.text = sb.ToString();
    }

    //M31 new character (first level of creation): the character being created. Background skill picks show as new class
    //skills or +1 competence, read from the preview's competence modifiers (BackgroundDefinition.Apply), once the class
    //is known (D2)
    static void AppendCreationReview(StringBuilder sb, LevelUpUIController session)
    {
        var draft = session.CreationDraft;
        var preview = session.Preview;
        var species = SpeciesDatabase.Get(draft.speciesId);
        var background = BackgroundDatabase.Get(draft.backgroundId);
        var classDef = ClassDatabase.Get(draft.classId);

        sb.AppendLine($"<b>{draft.name}</b>: {species?.displayName ?? draft.speciesId} {classDef?.displayName ?? draft.classId}, " +
                      $"{background?.displayName ?? draft.backgroundId} background");

        var scores = new List<string>();
        foreach (var attribute in CharacterCreationDraft.Attributes)
        {
            int score = preview.GetAttributeScore(attribute);
            scores.Add($"{attribute} {score} ({Signed(CharacterProgression.GetAbilityModifier(score))})");
        }
        sb.AppendLine("Attributes: " + string.Join(", ", scores));
        if (draft.speciesBonusAttribute.HasValue)
            sb.AppendLine($"   Species bonus on {draft.speciesBonusAttribute.Value}");

        var picks = new List<string>();
        foreach (var skill in draft.backgroundSkillChoices)
        {
            bool competence = preview.backgroundSkillBonuses.Exists(m => m.source == draft.backgroundId + "_" + skill);
            picks.Add($"{SkillName(skill)} ({(competence ? "already a class skill: +1 competence" : "new class skill")})");
        }
        sb.AppendLine("Background skills: " + (picks.Count > 0 ? string.Join(", ", picks) : "none"));

        if (!string.IsNullOrEmpty(draft.backgroundFeatChoice))
        {
            string featName = FeatDatabase.Get(draft.backgroundFeatChoice)?.displayName ?? draft.backgroundFeatChoice;
            bool taken = preview.equippedFeatIds.Contains(draft.backgroundFeatChoice);
            sb.AppendLine($"Background feat: {featName}{(taken ? "" : " (taken once its prerequisites are met)")}");
        }

        sb.AppendLine();
    }

    static string SkillName(SkillType skill) =>
        SkillDatabase.Definitions.TryGetValue(skill.ToString(), out var def) ? def.displayName : skill.ToString();

    static string SaveChange(ClassDefinition classDef, ClassDefinition.SaveProgression progression,
        CharacterData before, CharacterData after)
    {
        return $"{Signed(classDef.GetSaveBonus(progression, before.level))} -> " +
               $"{Signed(classDef.GetSaveBonus(progression, after.level))}";
    }
}
