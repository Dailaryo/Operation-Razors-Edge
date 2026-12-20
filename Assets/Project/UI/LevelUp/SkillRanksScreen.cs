using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static LevelUpStats;

//M30 level-up Skill ranks screen: every skill the character can use (psionic skills only for psionic classes) with
//its ranks, class-skill marker, governing attribute and current total. Plus and minus spend this level's ranks
//(1 rank per point; ranks in a skill can't exceed character level). All ranks must be spent before continuing.
//Reads the preview, so retroactive Cognition ranks from the Ability increase screen appear here
public class SkillRanksScreen : LevelUpScreen
{
    [SerializeField] private TMP_Text ranksLeftText;
    [SerializeField] private Transform rowContainer; //the scroll view's content
    [SerializeField] private SkillRankRow rowTemplate; //inactive template row

    private readonly List<SkillRankRow> spawnedRows = new List<SkillRankRow>();

    public override LevelUpUIController.Screen ScreenId => LevelUpUIController.Screen.SkillRanks;

    public override void Show(LevelUpUIController session)
    {
        foreach (var row in spawnedRows)
            Destroy(row.gameObject);
        spawnedRows.Clear();

        var preview = session.Preview;
        var unit = CreateUnit(preview);
        int ranksLeft = preview.skillRanksAvailable;

        if (ranksLeftText != null)
            ranksLeftText.text = $"Skill ranks left: {ranksLeft}   (maximum {preview.level} ranks per skill)";

        foreach (SkillType skill in System.Enum.GetValues(typeof(SkillType)))
        {
            if (!SkillResolver.IsSkillAvailable(preview, skill)) continue;

            var def = SkillDatabase.Definitions[skill.ToString()];
            preview.skillRanks.TryGetValue(skill, out int ranks);
            session.Draft.skillRanks.TryGetValue(skill, out int added);
            bool classSkill = preview.classSkills.Contains(skill);
            int total = SkillResolver.GetSkillTotal(unit, skill);

            var row = Instantiate(rowTemplate, rowContainer);
            row.gameObject.SetActive(true);
            spawnedRows.Add(row);

            if (row.nameLabel != null)
                row.nameLabel.text = $"{def.displayName} ({Abbreviate(def.governingAttribute)})" +
                                     $"{(classSkill ? " [class]" : "")}   " +
                                     $"ranks {ranks}{(added > 0 ? $" (+{added})" : "")}   total {Signed(total)}";

            row.plusButton.interactable = ranksLeft > 0 && ranks < preview.level;
            row.minusButton.interactable = added > 0;

            var captured = skill;
            row.plusButton.onClick.RemoveAllListeners();
            row.plusButton.onClick.AddListener(() => ChangeRanks(session, captured, 1));
            row.minusButton.onClick.RemoveAllListeners();
            row.minusButton.onClick.AddListener(() => ChangeRanks(session, captured, -1));

            string description = def.rulesText + (def.trainedOnly ? "\n\nTrained only: needs at least 1 rank to use." : "");
            row.nameButton.onClick.RemoveAllListeners();
            row.nameButton.onClick.AddListener(() => session.ShowDescription(def.displayName, description));
            TooltipTrigger.Attach(row.nameButton, "def:skill:" + captured, session.PreviewUnit); //M33
        }
    }

    public override bool CanContinue(LevelUpUIController session, out string reason)
    {
        int ranksLeft = session.Preview.skillRanksAvailable;

        //Never strand the player: if no skill can take another rank, unspent ranks don't block
        if (ranksLeft > 0 && AnySkillCanTakeRank(session.Preview))
        {
            reason = $"Spend all skill ranks first ({ranksLeft} left).";
            return false;
        }

        reason = null;
        return true;
    }

    void ChangeRanks(LevelUpUIController session, SkillType skill, int change)
    {
        session.Draft.skillRanks.TryGetValue(skill, out int added);
        added = Mathf.Max(0, added + change);

        if (added == 0)
            session.Draft.skillRanks.Remove(skill);
        else
            session.Draft.skillRanks[skill] = added;

        session.RefreshPreview();
        Show(session);
    }

    static bool AnySkillCanTakeRank(CharacterData preview)
    {
        foreach (SkillType skill in System.Enum.GetValues(typeof(SkillType)))
        {
            if (!SkillResolver.IsSkillAvailable(preview, skill)) continue;
            preview.skillRanks.TryGetValue(skill, out int ranks);
            if (ranks < preview.level) return true;
        }
        return false;
    }

    static string Abbreviate(StatType attribute)
    {
        switch (attribute)
        {
            case StatType.Power: return "POW";
            case StatType.Agility: return "AGI";
            case StatType.Endurance: return "END";
            case StatType.Cognition: return "COG";
            case StatType.Insight: return "INS";
            case StatType.Presence: return "PRE";
            default: return attribute.ToString();
        }
    }
}
