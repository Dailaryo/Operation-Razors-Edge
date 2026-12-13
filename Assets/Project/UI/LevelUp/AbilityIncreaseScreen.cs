using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using static LevelUpStats;

//M30 Ability Increase screen, M31 two modes on one layout (six attribute rows with minus and plus, like Skill ranks):
//  - Point buy (session.IsPointBuy: first level of a new character): base scores 7 to 18 before species modifiers from a
//    25-point budget (CharacterCreationDraft rules). Every change sets the creation draft and rebuilds the character
//    (LevelUpUIController.RebuildFromCreation). A flexible species bonus (Promethean +2) is placed by clicking a name
//  - Increase (ability increase levels, every respec level): +1 to one attribute; minus undoes it. Clicking a name shows
//    that increase's knock-on changes, measured by applying only that increase to the leveled character
public class AbilityIncreaseScreen : LevelUpScreen
{
    [SerializeField] private TMP_Text pointsText;      //point buy budget, or the increase instruction
    [SerializeField] private Transform rowContainer;
    [SerializeField] private SkillRankRow rowTemplate; //inactive template row (name button, minus, plus)

    private static readonly StatType[] Attributes = CharacterCreationDraft.Attributes;

    private readonly List<SkillRankRow> spawnedRows = new List<SkillRankRow>();

    public override LevelUpUIController.Screen ScreenId => LevelUpUIController.Screen.AbilityIncrease;

    public override void Show(LevelUpUIController session)
    {
        foreach (var row in spawnedRows)
            Destroy(row.gameObject);
        spawnedRows.Clear();

        if (session.IsPointBuy)
            ShowPointBuy(session);
        else
            ShowIncrease(session);
    }

    public override bool CanContinue(LevelUpUIController session, out string reason)
    {
        if (session.IsPointBuy)
            return session.CreationDraft.IsPointBuyValid(out reason);

        reason = session.Draft.abilityIncrease.HasValue ? null : "Choose an attribute to increase.";
        return reason == null;
    }

    SkillRankRow SpawnRow()
    {
        var row = Instantiate(rowTemplate, rowContainer);
        row.gameObject.SetActive(true);
        spawnedRows.Add(row);
        row.nameButton.onClick.RemoveAllListeners();
        row.minusButton.onClick.RemoveAllListeners();
        row.plusButton.onClick.RemoveAllListeners();
        return row;
    }

    //Point buy

    void ShowPointBuy(LevelUpUIController session)
    {
        var draft = session.CreationDraft;
        var species = SpeciesDatabase.Get(draft.speciesId);
        bool flexible = draft.HasFlexibleSpeciesBonus;

        foreach (var attribute in Attributes)
        {
            int baseScore = draft.GetBaseScore(attribute);
            int racial = species != null ? species.GetAttributeBonus(attribute, draft.speciesBonusAttribute) : 0;
            int final = baseScore + racial;
            bool hasFlexible = flexible && draft.speciesBonusAttribute == attribute;

            var row = SpawnRow();
            if (row.nameLabel != null)
                row.nameLabel.text = $"{attribute}: {baseScore}" +
                                     (racial != 0 ? $" {Signed(racial)} species{(hasFlexible ? " (chosen)" : "")}" : "") +
                                     $" = {final} ({Signed(CharacterProgression.GetAbilityModifier(final))})" +
                                     $"   cost {CharacterCreationDraft.GetPointCost(baseScore)}";

            row.minusButton.interactable = draft.CanLower(attribute);
            row.plusButton.interactable = draft.CanRaise(attribute);

            var captured = attribute;
            row.minusButton.onClick.AddListener(() => ChangeBaseScore(session, captured, -1));
            row.plusButton.onClick.AddListener(() => ChangeBaseScore(session, captured, +1));
            row.nameButton.onClick.AddListener(() => OnPointBuyNameClicked(session, captured));
        }

        if (pointsText != null)
        {
            int left = draft.PointsLeft;
            string text = $"Points left: {left} of {CharacterCreationDraft.PointBuyBudget}" +
                          (left > 0 ? "   (unspent points are lost)" : "");
            if (flexible)
                text += draft.speciesBonusAttribute.HasValue
                    ? $"\n{Signed(species.flexibleAttributeBonus)} species bonus on {draft.speciesBonusAttribute.Value} (click another name to move it)"
                    : $"\nClick a name to place your {Signed(species.flexibleAttributeBonus)} species bonus";
            pointsText.text = text;
        }

        session.ShowDescription("Level 1 with these scores", DescribeDerived(session));
    }

    void ChangeBaseScore(LevelUpUIController session, StatType attribute, int delta)
    {
        var draft = session.CreationDraft;
        if (delta > 0 && !draft.CanRaise(attribute)) return;
        if (delta < 0 && !draft.CanLower(attribute)) return;

        draft.SetBaseScore(attribute, draft.GetBaseScore(attribute) + delta);
        session.RebuildFromCreation(); //redraws this screen with the rebuilt character
    }

    //Places a flexible species bonus; otherwise shows what the attribute's modifier feeds
    void OnPointBuyNameClicked(LevelUpUIController session, StatType attribute)
    {
        var draft = session.CreationDraft;
        if (draft.HasFlexibleSpeciesBonus && draft.speciesBonusAttribute != attribute)
        {
            draft.speciesBonusAttribute = attribute;
            session.RebuildFromCreation();
            return;
        }

        session.ShowDescription(attribute.ToString(), $"Modifier feeds: {GetModifierUses(attribute)}\n\n" +
                                                      DescribeDerived(session));
    }

    //The level-1 character with these scores and no picks yet (session.LeveledBase), read through a throwaway unit
    static string DescribeDerived(LevelUpUIController session)
    {
        var leveled = session.LeveledBase;
        //M32: the class taken at this level (ranks per level is shown for it)
        string levelClassId = leveled.GetClassAtLevel(leveled.level);
        var classDef = string.IsNullOrEmpty(levelClassId) ? null : ClassDatabase.Get(levelClassId);
        var unit = CreateUnit(leveled);

        var sb = new StringBuilder();
        sb.AppendLine($"Hit points: {unit.GetMaxHP()}");
        sb.AppendLine($"Defense: {unit.GetDefense()}");
        sb.AppendLine($"Resolve {Signed(unit.GetSaveValue(Unit.SaveType.Resolve))}, " +
                      $"Response {Signed(unit.GetSaveValue(Unit.SaveType.Response))}, " +
                      $"Focus {Signed(unit.GetSaveValue(Unit.SaveType.Focus))}");
        sb.AppendLine($"Initiative: {Signed(unit.GetDerivedStat(StatType.Initiative))}");
        if (classDef != null)
            sb.AppendLine($"Skill ranks per level: {leveled.GetSkillRanksPerLevel(classDef)}");
        if (unit.powerPoints != null)
            sb.AppendLine($"Power points: {unit.powerPoints.max}");
        return sb.ToString();
    }

    //Increase

    void ShowIncrease(LevelUpUIController session)
    {
        var chosen = session.Draft.abilityIncrease;

        foreach (var attribute in Attributes)
        {
            int score = session.LeveledBase.GetAttributeScore(attribute);
            int modBefore = CharacterProgression.GetAbilityModifier(score);
            bool selected = chosen == attribute;

            var row = SpawnRow();
            if (row.nameLabel != null)
            {
                if (selected)
                {
                    int modAfter = CharacterProgression.GetAbilityModifier(score + 1);
                    string modText = modAfter != modBefore ? $"{Signed(modBefore)} -> {Signed(modAfter)}" : Signed(modBefore);
                    row.nameLabel.text = $"<b>{attribute}: {score} -> {score + 1} ({modText})</b>";
                }
                else
                {
                    row.nameLabel.text = $"{attribute}: {score} ({Signed(modBefore)})";
                }
            }

            row.plusButton.interactable = !chosen.HasValue;
            row.minusButton.interactable = selected;

            var captured = attribute;
            row.plusButton.onClick.AddListener(() => SetIncrease(session, captured));
            row.minusButton.onClick.AddListener(() => SetIncrease(session, null));
            row.nameButton.onClick.AddListener(() => ShowKnockOn(session, captured));
        }

        if (pointsText != null)
            pointsText.text = chosen.HasValue
                ? $"Increase: {chosen.Value} +1 (minus undoes it)"
                : "Increase one attribute by 1.";

        if (chosen.HasValue)
            ShowKnockOn(session, chosen.Value);
    }

    void SetIncrease(LevelUpUIController session, StatType? attribute)
    {
        session.Draft.abilityIncrease = attribute;
        session.RefreshPreview();
        Show(session);
    }

    //The increase alone, applied to the leveled character, compared with the leveled character
    void ShowKnockOn(LevelUpUIController session, StatType attribute)
    {
        var before = session.LeveledBase;
        var after = session.PreviewWith(new LevelUpDraft { abilityIncrease = attribute });

        int score = before.GetAttributeScore(attribute);
        int modBefore = CharacterProgression.GetAbilityModifier(score);
        int modAfter = CharacterProgression.GetAbilityModifier(score + 1);

        var sb = new StringBuilder();
        sb.AppendLine($"{attribute} {score} -> {score + 1}");

        if (modAfter == modBefore)
        {
            sb.AppendLine($"Modifier stays {Signed(modBefore)}: no other change until it rises.");
        }
        else
        {
            sb.AppendLine($"Modifier {Signed(modBefore)} -> {Signed(modAfter)}");

            int hpGain = after.baseMaxHP - before.baseMaxHP;
            if (hpGain != 0)
                sb.AppendLine($"Hit points {Signed(hpGain)} (every level, from the stored hit die rolls)");

            int rankGain = after.skillRanksAvailable - before.skillRanksAvailable;
            if (rankGain != 0)
                sb.AppendLine($"Skill ranks to spend {Signed(rankGain)} (every level so far)");

            GetUnitStats(before, out _, out int ppBefore);
            GetUnitStats(after, out _, out int ppAfter);
            if (ppAfter != ppBefore)
                sb.AppendLine($"Power point pool {ppBefore} -> {ppAfter}");

            sb.AppendLine("Also improves: " + GetModifierUses(attribute));
        }

        session.ShowDescription($"Increase {attribute}", sb.ToString());
    }
    //What the attribute's modifier feeds (Resolve = Endurance, Response = Agility, Focus = Insight)
    static string GetModifierUses(StatType attribute)
    {
        switch (attribute)
        {
            case StatType.Power: return "melee attack and damage, Power skills";
            case StatType.Agility: return "ranged attack, Defense, Response saves, initiative, Agility skills";
            case StatType.Endurance: return "Resolve saves, Endurance skills";
            case StatType.Cognition: return "Cognition skills";
            case StatType.Insight: return "Focus saves, Insight skills";
            case StatType.Presence: return "Presence skills";
            default: return "";
        }
    }
}
