using UnityEngine;
using System.Collections.Generic;

public class CharacterCreationManager : MonoBehaviour
{
    public static CharacterCreationManager Instance;

    void Awake()
    {
        Instance = this;
    }

    //M31 New Game (GameFlowManager.NewGame): the squad from the New Game squad page, in slot order
    public void StartNewGame(List<CharacterData> squad)
    {
        SquadManager.Instance.ClearRoster();
        foreach (var character in squad)
            SquadManager.Instance.AddCharacter(character);
    }

    //M31 Replace member (Hub): a fresh custom character made through the creation screens, joining at the median level of
    //the other five (D4) through the level-up screens. The old member is deleted only when the new character's last level
    //is confirmed; cancelling keeps it unchanged. onDone runs either way (true = replaced) so the Hub can refresh
    public void BeginReplacement(CharacterData member, System.Action<bool> onDone = null)
    {
        if (member == null) return;

        if (GameFlowManager.Instance == null ||
            GameFlowManager.Instance.currentState != GameFlowManager.GameState.Hub)
        {
            Debug.LogWarning("[Creation] Squad members can only be replaced at the Hub.");
            return;
        }

        if (RespecManager.Instance != null && RespecManager.Instance.IsInRespec)
        {
            Debug.LogWarning("[Creation] Finish or cancel the respec in progress before replacing a squad member.");
            return;
        }

        var draft = new CharacterCreationDraft();
        foreach (var character in SquadManager.Instance.GetSquad())
            if (character != member)
                draft.takenNames.Add(character.name);

        int joiningLevel = SquadManager.Instance.GetJoiningLevel(member.characterId);
        string memberId = member.characterId;

        CharacterCreationUIController.Open(draft, joiningLevel, $"Replacing {member.name}",
            onCreated: created =>
            {
                bool replaced = SquadManager.Instance.ReplaceCharacter(memberId, created);
                onDone?.Invoke(replaced);
            },
            onCancelled: () => onDone?.Invoke(false));
    }

    // The six pregens, in PregenIds order, each freshly built: XP and level-ups never mutate the reference copies held
    // in PregenDatabase.Definitions. Do not use PregenDatabase.Get() here: it returns the shared static instance.
    // Also the New Game squad page's starting slots (M31)
    public List<CharacterData> BuildPregenSquad()
    {
        return new List<CharacterData>
        {
            AlexandraIvanova.Build(),
            RogDarrel.Build(),
            MeharelNueva.Build(),
            GrokBaird.Build(),
            HarveyJones.Build(),
            AnyhaMcRae.Build(),
        };
    }
}
