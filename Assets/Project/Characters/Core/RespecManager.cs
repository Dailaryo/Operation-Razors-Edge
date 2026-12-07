using UnityEngine;

public class RespecManager : MonoBehaviour
{
    public static RespecManager Instance;

    public bool IsInRespec {  get; private set; }
    public int TargetLevel => targetLevel; //the level the respec re-takes levels up to
    public CharacterCreationDraft RespecDraft => respecDraft; //M31 (D8): the session's creation draft (class choice, no point buy)

    private CharacterData respecTarget;
    private CharacterBackup respecBackup;
    private int respecCost;
    private int targetLevel;
    private CharacterCreationDraft respecDraft;

    void Awake()
    {
        Instance = this;
    }

    public bool TryBeginRespec(CharacterData data, out string failReason)
    {
        if (GameFlowManager.Instance == null ||
            GameFlowManager.Instance.currentState != GameFlowManager.GameState.Hub)
        {
            failReason = "Respec is only available at the Hub";
            return false;
        }

        if (IsInRespec)
        {
            failReason = "A respec is already in progress.";
            return false;
        }

        int cost = RespecCostCalculator.Calculate(data);

        if (cost > 0 && !SquadManager.Instance.creditBalance.CanAfford(cost))
        {
            failReason = $"Insufficient credits. Respec costs {cost}, " +
                         $"balance is {SquadManager.Instance.creditBalance.credits}.";
            return false;
        }

        //All checks passed: commit to starting the respec
        respecTarget = data;
        respecBackup = CharacterBackup.Capture(data);
        respecCost = cost;
        targetLevel = data.level;

        if (cost > 0)
            SquadManager.Instance.SpendCredits(cost);

        IsInRespec = true;

        //Respec treats every character as custom (3.6): a pregen leaves its route for good, so the screens offer no defaults
        data.followsRoute = false;

        //M31 (D8): back to level 0 from a respec draft: the class resets to the new-character default (every class offered
        //on the Class screen); species, background, base scores and the species bonus are kept. The player re-takes every
        //level, 1 to the old level, through the level-up screens (LevelUpUIController.OpenRespec); the last one calls
        //FinalizeRespec
        respecDraft = CharacterCreationDraft.ForRespec(data);
        respecDraft.Apply(data);
        Debug.Log($"[RespecManager] {data.name}: respec to level {targetLevel} begun, class reset to {data.classId}");

        failReason = null;
        return true;
    }

    public void FinalizeRespec()
    {
        if (!IsInRespec)
        {
            Debug.LogWarning("[RespecManager] FinalizeRespec called but no respec is in progress.");
            return;
        }

        ClassItemGrants.RemoveUnearned(respecTarget);
        var unequippedItems = EquipmentValidator.ValidateAndUnequip(respecTarget);

        if (unequippedItems.Count > 0)
            CombatLog.Add($"[Respec] {unequippedItems.Count} item(s) unequipped due to " +
                          $"changed prerequisites: {string.Join(", ", unequippedItems)}");

        respecTarget.respecCount++;
        SquadManager.Instance.squadRespecCount++; //sets the price of the next respec, whichever character

        SquadManager.Instance.CommitNewSnapshot();

        CombatLog.Add($"[Respec] {respecTarget.name} respec finalized. " +
                      $"Total respecs: {respecTarget.respecCount} for this character, " +
                      $"{SquadManager.Instance.squadRespecCount} for the squad");

        Cleanup();
    }

    public void CancelRespec()
    {
        if (!IsInRespec)
        {
            Debug.LogWarning("[RespecManager] CancelRespec called but no respec is in progress.");
            return;
        }

        //Full reset before restoring, to avoid snapshot gaps on partially re-leveled characters
        respecTarget.ResetToLevelOne();
        respecBackup.Restore(respecTarget);

        //M31: a class tried during the respec may have granted an item the restored class doesn't (Power Crystal)
        ClassItemGrants.RemoveUnearned(respecTarget);

        //Refund credits if any were spent
        if (respecCost > 0)
            SquadManager.Instance.AddCredits(respecCost);

        CombatLog.Add($"[Respec] {respecTarget.name} respec cancelled. " +
                      $"{respecCost} credits refunded.");

        Cleanup();
    }

    //Session reset (New Game, Load, Main Menu): the character being respecced is discarded with the rest of the
    //session, so the respec is dropped without restoring or refunding
    public void AbandonRespec()
    {
        if (IsInRespec)
            Cleanup();
    }

    private void Cleanup()
    {
        IsInRespec = false;
        respecTarget = null;
        respecBackup = null;
        respecDraft = null;
        respecCost = 0;
        targetLevel = 0;
    }
}
