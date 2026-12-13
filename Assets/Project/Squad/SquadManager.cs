using UnityEngine;
using System.Collections.Generic;

public class SquadManager : MonoBehaviour
{
    public static SquadManager Instance;

    public CreditBalance creditBalance = new CreditBalance();

    //M30: respecs finalized across the whole squad this campaign; sets the respec cost (RespecCostCalculator). Saved
    public int squadRespecCount = 0;

    public Inventory squadInventory = new Inventory(0f);

    private List<CharacterData> squad = new List<CharacterData>();
    private List<SquadRuntime> runtimeSquad = new List<SquadRuntime>();
    private List<Unit> liveCombatUnits = new List<Unit>(); //Set by GameFlowManager.StartCombat

    void Awake()
    {
        Instance = this;
        InitializeSquad();
    }

    void InitializeSquad()
    {
        squad.Clear();
        CreateRuntimeSquad();
    }

    //Create combat Units from CharacterData
    public List<Unit> CreateCombatUnits()
    {
        List<Unit> units = new List<Unit>();

        foreach (var runtime in runtimeSquad)
        {
            if (runtime.isIncapacitated) continue;

            Unit unit = CharacterFactory.CreatePlayerUnit(runtime);
            if (unit.currentHP <= 0) continue;

            units.Add(unit);
        }

        return units;
    }

    //Apply combat results back to persistent data
    public void ApplyCombatResults(List<Unit> units)
    {
        foreach (var unit in units)
        {
            var runtime = runtimeSquad.Find(r => r.source == unit.sourceCharacterData);

            if (runtime != null)
            {
                runtime.hpDamage = Mathf.Max(0, unit.GetMaxHP() - unit.currentHP);

                //Effects lasting 1 hour+ carry between encounters until the Hub restore clears them (TEMP until time mechanics are implemented)
                runtime.persistentEffects.Clear();
                foreach (var effect in unit.activeEffects)
                    if (effect.lastsUntilHub && effect.maintainerCount == 0)
                        runtime.persistentEffects.Add(effect);

                if (unit.powerPoints != null)
                {
                    runtime.powerPointsSpent = unit.powerPoints.max - unit.powerPoints.current;
                    runtime.zeroLevelUsesSpent = unit.powerPoints.freeZeroLevelUsed;
                }
            }
        }

        liveCombatUnits.Clear(); //combat is over; cards fall back to runtime damage
    }

    //Squad's combat Units for the encounter in progress, so cards can show live HP.  Cleared when combat ends
    public void SetLiveCombatUnits(List<Unit> units)
    {
        liveCombatUnits = new List<Unit>(units);
    }

    //Current and max HP as the squad stands right now: the live combat Unit during combat,
    //otherwise this deployment's runtime damage, otherwise the character data (Hub: full HP)
    public void GetCurrentHP(CharacterData character, out int current, out int max)
    {
        Unit live = liveCombatUnits.Find(unit => unit.sourceCharacterData == character);
        if (live != null)
        {
            current = live.currentHP;
            max = live.GetMaxHP();
            return;
        }

        Unit temp = CharacterFactory.CreatePlayerUnit(character);
        max = temp.GetMaxHP();

        var runtime = runtimeSquad.Find(r => r.source == character);
        current = runtime != null ? max - runtime.hpDamage : temp.currentHP;
    }

    //The live combat Unit for this character during combat; null outside combat
    public Unit GetLiveUnit(CharacterData character)
    {
        return liveCombatUnits.Find(unit => unit.sourceCharacterData == character);
    }

    //Called when returning to hub
    public void ResetSquadToFull()
    {
        foreach (var runtime in runtimeSquad)
        {
            runtime.HealToFull();
        }

        CommitRuntimeToCharacters();

        foreach (var character in squad)
            character.hpDamage = 0;

        RechargeStoredPowerPoints();
    }

    public void CreateRuntimeSquad()
    {
        runtimeSquad.Clear();

        UpdateSquadInventoryCapacity();

        foreach (var character in squad)
        {
            var runtime = new SquadRuntime(character);
            runtime.snapshot = CharacterSnapshot.Capture(character);
            runtimeSquad.Add(runtime);
        }
    }

    public void CommitRuntimeToCharacters()
    {
        foreach (var runtime in runtimeSquad)
        {
            runtime.source.hpDamage = runtime.hpDamage;
            runtime.source.powerPointsSpent = runtime.powerPointsSpent;
            runtime.source.zeroLevelUsesSpent = runtime.zeroLevelUsesSpent;
        }
    }

    public void GrantXPToSquad(int amount)
    {
        foreach (var character in squad)
        {
            character.GainXP(amount);

            CombatLog.Add($"{character.name} gained {amount} XP ({character.xp}/{character.xpToNextLevel})");

            if (character.CanLevelUp)
                CombatLog.Add($"{character.name} can level up to {character.level + 1}.");
        }
    }

    // Awards individually scaled XP amounts per character.
    // xpByCharacterId maps characterId -> XP amount to grant.
    // Characters not present in the map receive no XP — this is intentional,
    // not an error, since incapacitated characters are excluded by the calculator.
    public void GrantXPToSquadScaled(Dictionary<string, int> xpByCharacterId)
    {
        foreach (CharacterData character in squad)
        {
            if (!xpByCharacterId.TryGetValue(character.characterId, out int amount)) continue;
            if (amount <= 0) continue;

            character.GainXP(amount);

            CombatLog.Add($"{character.name} gained {amount} XP " +
                      $"({character.xp}/{character.xpToNextLevel})");

            if (character.CanLevelUp)
                CombatLog.Add($"{character.name} can level up to {character.level + 1}.");
        }
    }

    public void SetSquad(List<CharacterData> newSquad)
    {
        squad = new List<CharacterData>(newSquad);
        CreateRuntimeSquad();
    }

    public List<CharacterData> GetSquad()
    {
        return squad;
    }

    public void AddCharacter(CharacterData data)
    {
        if (squad.Count >= 6)
        {
            Debug.LogWarning("[SquadManager] Roster is full. Cannot add character.");
            return;
        }

        squad.Add(data);
        UpdateSquadInventoryCapacity();
    }

    public void RemoveCharacter(string characterId)
    {
        if (GameFlowManager.Instance == null ||
            GameFlowManager.Instance.currentState != GameFlowManager.GameState.Hub)
        {
            Debug.LogWarning("[SquadManager] Characters can only be removed at the Hub.");
            return;
        }

        var character = squad.Find(c => c.characterId == characterId);
            
        if (character == null)
        {
            Debug.LogWarning($"[SquadManager] Character '{characterId}' not found in roster.");
            return;
        }

        ShipInventory.DepositFromCharacter(character);
        squad.Remove(character);
        UpdateSquadInventoryCapacity();

        //Clear any corresponding runtime entry
        runtimeSquad.RemoveAll(r => r.source.characterId == characterId);

        CombatLog.Add($"[SquadManager] {character.name} removed from roster");
    }

    //M31 Replace member (Hub only): the old member leaves the game for good and the new character takes its place in
    //squad order, with a fresh runtime and snapshot. Class-granted items are deleted with the old member (D14); the rest
    //of its gear moves to ship storage. Returns false (nothing changed) if the swap can't happen
    public bool ReplaceCharacter(string oldCharacterId, CharacterData replacement)
    {
        if (GameFlowManager.Instance == null ||
            GameFlowManager.Instance.currentState != GameFlowManager.GameState.Hub)
        {
            Debug.LogWarning("[SquadManager] Squad members can only be replaced at the Hub.");
            return false;
        }

        int index = squad.FindIndex(c => c.characterId == oldCharacterId);
        if (index < 0 || replacement == null)
        {
            Debug.LogWarning($"[SquadManager] Replace failed: '{oldCharacterId}' not in the squad, or no replacement.");
            return false;
        }

        var old = squad[index];

        ClassItemGrants.RemoveAllOwned(old);
        ShipInventory.DepositFromCharacter(old);
        squad[index] = replacement;

        var runtime = new SquadRuntime(replacement) { snapshot = CharacterSnapshot.Capture(replacement) };
        int runtimeIndex = runtimeSquad.FindIndex(r => r.source == old);
        if (runtimeIndex >= 0) runtimeSquad[runtimeIndex] = runtime;
        else runtimeSquad.Add(runtime);

        UpdateSquadInventoryCapacity();

        CombatLog.Add($"[SquadManager] {old.name} leaves the squad for good; {replacement.name} joins at level {replacement.level}.");
        return true;
    }

    //M31 joining level (D4): the median level of the squad without the member being replaced (the lower middle for an
    //even count; 1 for an empty squad)
    public int GetJoiningLevel(string excludedCharacterId)
    {
        var levels = new List<int>();
        foreach (var character in squad)
            if (character.characterId != excludedCharacterId)
                levels.Add(character.level);

        if (levels.Count == 0) return 1;

        levels.Sort();
        return levels[(levels.Count - 1) / 2];
    }

    public List<CharacterData> GetRoster()
    {
        return squad;
    }

    //Highest character level in the squad (1 if empty). Drills use it for spawnLevel 0 = "match the squad";
    //after a debug rebuild every member shares one level.
    public int GetHighestLevel()
    {
        int highest = 1;
        foreach (var character in squad)
            highest = Mathf.Max(highest, character.level);
        return highest;
    }

    public Dictionary<string, CharacterSnapshot> GetSnapshots()
    {
        var result = new Dictionary<string, CharacterSnapshot>();
        foreach (var runtime in runtimeSquad)
        {
            if (runtime.snapshot != null)
                result[runtime.source.characterId] = runtime.snapshot;
        }
        return result;
    }

    public void SetSnapshot(string characterId, CharacterSnapshot snapshot)
    {
        var runtime = runtimeSquad.Find(r => r.source.characterId == characterId);

        if (runtime == null)
        {
            Debug.LogWarning($"[SquadManager] SetSnapshot: no runtime for '{characterId}'.");
            return;
        }

        runtime.snapshot = snapshot;
    }

    public void CommitNewSnapshot()
    {
        foreach (var runtime in runtimeSquad)
        {
            runtime.snapshot = CharacterSnapshot.Capture(runtime.source);
        }
        CombatLog.Add("[SquadManager] Squad snapshots committed.");
    }

    public void SetIncapacitated(Unit unit, bool rollback = true, bool downAtEncounterEnd = false)
    {
        var runtime = runtimeSquad.Find(r => r.source == unit.sourceCharacterData);

        if (runtime == null)
        {
            Debug.LogWarning($"[SquadManager] No runtime found for unit '{unit.unitName}'.");
            return;
        }

        runtime.isIncapacitated = true;
        runtime.source.isIncapacitated = true;
        runtime.source.incapacitatedWithoutRollback = !rollback;
        runtime.downAtEncounterEnd = downAtEncounterEnd;

        UpdateSquadInventoryCapacity();

        CombatLog.Add($"{unit.unitName} has been incapacitated.");

        OnCharacterIncapacitated?.Invoke(unit);
    }

    public event System.Action<Unit> OnCharacterIncapacitated;

    public void RestoreIncapacitatedCharacters()
    {
        foreach (var runtime in runtimeSquad)
        {
            if (!runtime.isIncapacitated) continue;

            if (runtime.source.incapacitatedWithoutRollback)
                CombatLog.Add($"[SquadManager] {runtime.source.name} recovers.");
            else
            {
                runtime.snapshot.Restore(runtime.source);
                CombatLog.Add($"[SquadManager] {runtime.source.name} restored from snapshot.");
            }

            runtime.isIncapacitated = false;
            runtime.source.isIncapacitated = false;
            runtime.source.incapacitatedWithoutRollback = false;
            runtime.downAtEncounterEnd = false;
            runtime.hpDamage = runtime.source.hpDamage;

            UpdateSquadInventoryCapacity();
        }
    }

    public float GetTotalFieldCapacity()
    {
        float total = 0f;

        foreach (var runtime in runtimeSquad)
        {
            if (!runtime.isIncapacitated)
                total += runtime.source.GetMaxCarryWeight();
        }

        return total;
    }

    public void ClearRoster()
    {
        squad.Clear();
        runtimeSquad.Clear();
    }

    public void UpdateSquadInventoryCapacity()
    {
        squadInventory.maxCarryWeight = GetTotalFieldCapacity();
    }

    // DEBUG (D11): rebuilds every squad member to targetLevel through CharacterBuilder.BuildToLevel,
    // the same path pregen Build() and respec use. Pregens follow their PregenProgression route.
    // Hub only. Recreates the runtime squad so incapacitation snapshots match the new level.
    public void DebugRebuildSquadToLevel(int targetLevel)
    {
        if (GameFlowManager.Instance == null ||
            GameFlowManager.Instance.currentState != GameFlowManager.GameState.Hub)
        {
            Debug.LogWarning("[SquadManager] Debug squad level can only be set at the Hub.");
            return;
        }

        targetLevel = Mathf.Clamp(targetLevel, 1, 20);

        foreach (var character in squad)
        {
            character.xp = 0; //fresh start at the new level; BuildToLevel preserves in-level progress
            CharacterBuilder.BuildToLevel(character, targetLevel);
            character.NotifyChanged();
        }

        CreateRuntimeSquad();

        CombatLog.Add($"[Debug] Squad rebuilt to level {targetLevel}.");
    }

    //DEBUG: grants XP to every squad member through the normal GainXP path. With autoApply off, XP banks and the
    //cards' Level Up buttons light; with it on, every banked level is applied at once through the pregen route
    //(non-interactive, like Debug Squad Level).  Works outside the Hub (PlanetSide Debug control)
    public void DebugGrantXP(int amount, bool autoApply)
    {
        if (!Debug.isDebugBuild) return;

        GrantXPToSquad(amount);

        if (autoApply)
        {
            foreach (var character in squad)
            {
                while (character.CanLevelUp)
                    character.ApplyBankedLevel(character.GetDefaultLevelUpClassId(), autoApplyRoute: true); //M32: the default class rule (a pregen on its route has a single class)
            }
        }

        foreach (var character in squad)
            character.NotifyChanged(); //cards rebind: level/class line and the Level Up button

        if (GameFlowManager.Instance != null)
            GameFlowManager.Instance.CheckLevelUpPending();

        CombatLog.Add($"[Debug] Granted {amount} XP to the squad");
    }

    //DEBUG (Training): a full rest without returning to the Hub. Every member still in the squad goes to full HP,
    //power points and free 0-level uses, and loses carried "until Hub" effects; stored-PP items recharge.
    //Incapacitated members (dead, or removed by Microcosm-like effects) are untouched: only the Hub restores them.
    //Class resources (Cybernetic Power, Ability Surge) and per-combat uses already refill at combat start
    public void DebugRestoreSquad()
    {
        if (!Debug.isDebugBuild) return;

        int restored = 0;
        int skipped = 0;

        foreach (var runtime in runtimeSquad)
        {
            if (runtime.isIncapacitated && !runtime.downAtEncounterEnd)
            {
                skipped++;
                continue;
            }

            //Down but alive at the end of the last encounter: back in the squad
            if (runtime.isIncapacitated)
            {
                runtime.isIncapacitated = false;
                runtime.source.isIncapacitated = false;
                runtime.source.incapacitatedWithoutRollback = false;
                runtime.downAtEncounterEnd = false;
            }

            runtime.HealToFull();
            runtime.source.NotifyChanged(); //cards rebind to the new HP and drop the incapacitated tag
            restored++;
        }

        UpdateSquadInventoryCapacity(); //returning members count toward field capacity again

        RechargeStoredPowerPoints();

        CombatLog.Add($"[Debug] Restore Squad: {restored} restored to full" +
                      (skipped > 0 ? $", {skipped} incapacitated left as they are." : "."));
    }

    public void AddCredits(int amount)
    {
        creditBalance.Add(amount);
        CombatLog.Add($"[Economy] +{amount} credits. Balance: {creditBalance.credits}");
    }

    public bool SpendCredits(int cost)
    {
        bool success = creditBalance.Spend(cost);
        if (success)
            CombatLog.Add($"[Economy] -{cost} credits. Balance: {creditBalance.credits}");
        else
            CombatLog.Add($"[Economy] Insufficient credits. Need {cost}, have {creditBalance.credits}");
        return success;
    }

    //Power Crystal and similar: stored power points refill at the Hub
    void RechargeStoredPowerPoints()
    {
        var instances = new List<ItemInstance>(squadInventory.GetAll());
        instances.AddRange(ShipInventory.GetAll());
        foreach (var character in squad)
            instances.AddRange(character.equippedItemIds.Values);

        foreach (var inst in instances)
        {
            var def = ItemDatabase.Get(inst.definitionId);
            if (def != null && def.storedPowerPoints > 0)
                inst.charges = def.storedPowerPoints;
        }
    }
}
