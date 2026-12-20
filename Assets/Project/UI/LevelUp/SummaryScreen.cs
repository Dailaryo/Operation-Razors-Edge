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
        var classDef = LevelUpDraft.GetLevelClass(after); //M32: the class this level is taken in
        int classLevel = classDef != null ? after.GetClassLevel(classDef.classId) : 0;
        var sb = new StringBuilder();

        //M31: a new character's Summary opens with the character being created
        if (session.CreationDraft != null && session.CreationDraft.pointBuy && session.CanChangeClass)
            AppendCreationReview(sb, session);

        //M32 (3.10): the new class level alongside the character level
        if (classDef != null)
            sb.AppendLine($"<b>{Def(classDef.classId, classDef.displayName)} {classLevel}</b> (character level {after.level})");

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

        sb.AppendLine($"Hit points: {hpBefore} -> {Stat("hp", hpFinal.ToString())}");
        sb.AppendLine($"   This level: {die}{rollKind} {roll} {Signed(endMod)} Endurance = +{levelGain}");
        if (endModFinal != endMod)
            sb.AppendLine($"   Endurance increase: {Signed(endModFinal - endMod)} HP for every level");
        if (session.CanRerollHitDie())
            sb.AppendLine("   Natural 1: reroll it, or keep it.");

        //M32 (3.6): favored class bonus, chosen on the Class screen
        if (after.IsFavoredClassLevel(after.level))
        {
            var bonus = session.Draft.favoredClassBonus;
            string favored = bonus == CharacterData.FavoredClassBonus.HitPoint ? "+1 HP"
                           : bonus == CharacterData.FavoredClassBonus.SkillRank ? "+1 skill rank"
                           : "not chosen";
            sb.AppendLine($"Favored class bonus: {favored}");
        }

        //M32 (D1): totals across every class
        sb.AppendLine($"{Def(KeywordIds.BaseAttackBonus, "Base attack bonus")}: {Signed(GetTotalBab(before))} -> {Signed(GetTotalBab(after))}");
        sb.AppendLine($"Base {Def(KeywordIds.SavingThrow, "saves")}: " +
                      $"{Def(KeywordIds.Resolve, "Resolve")} {Signed(GetTotalSave(before, c => c.resolveSave))} -> {Signed(GetTotalSave(after, c => c.resolveSave))}, " +
                      $"{Def(KeywordIds.Response, "Response")} {Signed(GetTotalSave(before, c => c.responseSave))} -> {Signed(GetTotalSave(after, c => c.responseSave))}, " +
                      $"{Def(KeywordIds.Focus, "Focus")} {Signed(GetTotalSave(before, c => c.focusSave))} -> {Signed(GetTotalSave(after, c => c.focusSave))}");

        //Class features unlocked by the class level table at this level
        var newFeatures = new List<string>();
        foreach (var id in after.unlockedActions)
            if (!before.unlockedActions.Contains(id))
                newFeatures.Add(Def(id, ActionDatabase.Get(id)?.DisplayName ?? id));
        foreach (var id in after.unlockedPassiveIds)
            if (!before.unlockedPassiveIds.Contains(id))
                newFeatures.Add(Def(id, PassiveDatabase.Get(id)?.displayName ?? id));

        sb.AppendLine(newFeatures.Count > 0
            ? "New class features: " + string.Join(", ", newFeatures)
            : "New class features: none at this level");

        //M32 (3.5): this class's pool, at its class level
        if (classDef?.resource != null)
        {
            int poolBefore = classLevel > 1 ? classDef.resource.GetMaxAtLevel(classLevel - 1) : 0;
            sb.AppendLine($"{Def(classDef.resource.resourceId, classDef.resource.displayName)} maximum: {poolBefore} -> {classDef.resource.GetMaxAtLevel(classLevel)}");
        }

        if (after.HasPsionicClass)
        {
            sb.AppendLine($"{Def(KeywordIds.ManifesterLevel, "Manifester level")}: {before.manifesterLevel} -> {after.manifesterLevel}");
            sb.AppendLine($"{Def(KeywordIds.PowerPoints, "Power points")}: {ppBefore} -> {Stat("pp", ppFinal.ToString())}"); //with this level's picks (a key ability increase counts)
        }

        summaryText.text = sb.ToString();
        TooltipLinkSource.Enable(summaryText, session.PreviewUnit); //M33: breakdowns show this level's numbers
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
        var classDef = string.IsNullOrEmpty(session.ChosenClassId) ? null : ClassDatabase.Get(session.ChosenClassId);

        sb.AppendLine($"<b>{draft.name}</b>: {Def(draft.speciesId, species?.displayName ?? draft.speciesId)} " +
                      $"{Def(session.ChosenClassId, classDef?.displayName ?? session.ChosenClassId)}, " +
                      $"{Def(draft.backgroundId, background?.displayName ?? draft.backgroundId)} background");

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
            picks.Add($"{Def("skill:" + skill, SkillName(skill))} ({(competence ? "already a class skill: +1 competence" : "new class skill")})");
        }
        sb.AppendLine("Background skills: " + (picks.Count > 0 ? string.Join(", ", picks) : "none"));

        if (!string.IsNullOrEmpty(draft.backgroundFeatChoice))
        {
            string featName = FeatDatabase.Get(draft.backgroundFeatChoice)?.displayName ?? draft.backgroundFeatChoice;
            bool taken = preview.equippedFeatIds.Contains(draft.backgroundFeatChoice);
            sb.AppendLine($"Background feat: {Def(draft.backgroundFeatChoice, featName)}{(taken ? "" : " (taken once its prerequisites are met)")}");
        }

        sb.AppendLine();
    }

    static string SkillName(SkillType skill) =>
        SkillDatabase.Definitions.TryGetValue(skill.ToString(), out var def) ? def.displayName : skill.ToString();

    //M33: links in the summary text. An ID no database describes stays plain text
    static string Def(string id, string name) =>
        SourceNames.TryGetText(id, out _) ? TooltipLayouts.Link("def:" + id, name) : name;
    static string Stat(string name, string shown) => TooltipLayouts.Link("stat:" + name, shown);

}