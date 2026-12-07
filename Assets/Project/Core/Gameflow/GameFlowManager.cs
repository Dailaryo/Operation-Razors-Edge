using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameFlowManager : MonoBehaviour
{
    public static GameFlowManager Instance;
    
    //Controls high-level game flow between hub, missions and combat
    public enum GameState
    {
        Hub,
        SystemMap,
        MissionBrief,
        PlanetSide,
        Combat,
        MissionResult,
        Ending,
        MainMenu
    }

    public GameState currentState;

    PlanetData selectedPlanet;
    public PlanetData SelectedPlanet => selectedPlanet;

    // Tracks whether the current combat originated from a zone event (true)
    // or was launched directly as a standalone encounter (false).
    // Controls post-combat routing in EndCombat().
    private bool isZoneEncounter;

    EncounterData selectedEncounter;
    private EncounterData lastEncounter;
    public EncounterData SelectedEncounter => selectedEncounter;

    private CombatEndState lastCombatEndState;
    public CombatEndState LastCombatEndState => lastCombatEndState;

    private ZoneEventDefinition activeZoneEvent;

    [SerializeField] GameObject gridRoot;
    [SerializeField] private CombatManager combatManager;
    [SerializeField] private CampaignManager campaignManager;
    [SerializeField] private CharacterCreationManager characterCreationManager;

    void Start()
    {
        HideAllPanels();

        gridRoot.SetActive(false);

        if (combatManager != null)
        {
            combatManager.OnCombatEnded += HandleCombatEnded;
        }
        else
        {
            Debug.LogError("CombatManager not assigned in GameFlowManager");
        }

        //M30: launch shows the Main Menu. The squad and the save aren't touched until
        //New Game (GameFlowManager.NewGame) or Continue/Load (GameFlowManager.LoadGame)
        EnterMainMenu();
    }

    void HideAllPanels()
    {
        
    }

    public void EnterHub()
    {
        currentState = GameState.Hub;

        if (HubUIController.Instance != null)
            HubUIController.Instance.Show();

        gridRoot.SetActive(false);

        CombatLog.Add("=== HUB ===");

        SquadManager.Instance.RestoreIncapacitatedCharacters();
        SquadManager.Instance.ResetSquadToFull();

        if (HubEntryController.Instance != null)
            HubEntryController.Instance.RunHubEntryComparison();

        CheckLevelUpPending();
        OnStateChanged?.Invoke(currentState);
        AudioEventBus.Fire(AudioEventIds.GameFlow.HubEntered);
    }

    //M30 Main Menu: a screen in the existing scene. Hides the grid and fires the state change;
    //doesn't touch the squad or the save. Reached at launch and through ReturnToMainMenu
    public void EnterMainMenu()
    {
        currentState = GameState.MainMenu;

        gridRoot.SetActive(false);

        CombatLog.Add("=== MAIN MENU ===");
        OnStateChanged?.Invoke(currentState);
    }

    //Main Menu is unavailable only while a combat turn is resolving
    public bool CanReturnToMainMenu =>
        currentState != GameState.Combat || (combatManager != null && combatManager.CanPlan);

    //M30 sidebar Main Menu button (after its warning): leaves the game in progress without saving.
    //In combat the encounter is abandoned first. The squad and campaign state left in memory
    //are replaced by New Game or Continue/Load
    public bool ReturnToMainMenu()
    {
        //Refused silently: the caller (the sidebar button) tells the player why
        if (!CanReturnToMainMenu) return false;

        if (currentState == GameState.Combat)
        {
            combatManager.AbandonCombat();
            activeZoneEvent = null;
            isZoneEncounter = false;
        }

        EnterMainMenu();
        return true;
    }

    //M30 Continue and Load: load the save, then enter the Hub (interim; see DEFERRED below). ResetSession clears the
    //current session first, so nothing from it survives into the loaded game. M31: the save rebuilds the squad itself
    //(identity, then progression), so the roster is only cleared here. A failed load lands on the Main Menu
    public bool LoadGame()
    {
        if (campaignManager == null)
        {
            Debug.LogError("[GameFlow] CampaignManager not assigned: cannot load");
            return false;
        }

        ResetSession();
        SquadManager.Instance.ClearRoster(); //a failed load leaves no squad from the discarded session

        if (!campaignManager.LoadSaveIfPresent())
        {
            CombatLog.Add("[GameFlow] Load failed: returning to the Main Menu");
            EnterMainMenu();
            return false;
        }

        CombatLog.Add("[GameFlow] Save loaded");

        //DEFERRED (M31 save work): resume where the save was made (game state, planet, zone, exploration position)
        //instead of always entering the Hub. Until then a save made off the Hub loads into the Hub's full restore
        EnterHub();
        return true;
    }

    public void StartCombat(bool surpriseRound = false)
    {
        currentState = GameState.Combat;

        gridRoot.SetActive(true);

        // Load map for this encounter
        var mapDef = MapDatabase.Get(selectedEncounter.mapId);
        if (mapDef != null)
            GridManager.Instance.LoadMap(mapDef);
        else
            GridManager.Instance.LoadMap();

        // Register the emergency extraction zone based on the map's entry edge.
        // This zone is always generated so emergency extraction is available on any map.
        GridManager.Instance.GenerateExtractionZone(
            mapDef != null ? mapDef.squadEntryZone : MapDefinition.EntryZone.West);

        //G20: redraw tiles at this map's size (Rebuild also applies terrain colors)
        if (GridVisualizer.Instance != null)
            GridVisualizer.Instance.Rebuild();

        CombatLog.Add("Combat Started");

        if (combatManager != null)
        {
            var playerUnits = SquadManager.Instance.CreateCombatUnits();
            SquadManager.Instance.SetLiveCombatUnits(playerUnits);
            //Training encounters live on no campaign planet; tier 1 without the lookup warning
            int planetTier = selectedEncounter.isTraining
                ? 1
                : campaignManager.GetPlanetTierForEncounter(selectedEncounter);
            var enemyUnits = new List<Unit>();

            if (activeZoneEvent != null && activeZoneEvent.enemySpawnEntries.Count > 0)
            {
                foreach (var entry in activeZoneEvent.enemySpawnEntries)
                {
                    //spawnLevel 0 = match the squad (highest squad level), so drills follow the debug level control
                    int level = entry.spawnLevel > 0 ? entry.spawnLevel : SquadManager.Instance.GetHighestLevel();
                    var spawned = EnemyFactory.CreateGroup(entry.enemyId, entry.count, level, planetTier);
                    enemyUnits.AddRange(spawned);
                }
            }
            else
            {
                //Fallback: hub path or zone event without authored spawn entries
                enemyUnits = EnemyFactory.CreateGroup(EnemyIds.BasicDrone, selectedEncounter.enemyCount, 1, planetTier);
            }

            //Exploration stealth is the only surprise source so far, and it is always the squad's.
            //DEFERRED: enemy ambushes (SurpriseSide.Enemies) need an encounter-level source when the first one is authored.
            var surpriseSide = surpriseRound ? CombatManager.SurpriseSide.Squad : CombatManager.SurpriseSide.None;

            combatManager.StartCombat(selectedEncounter, playerUnits, enemyUnits, surpriseSide);
        }
        else
        {
            CombatLog.Add("CombatManager not found");
        }

        lastEncounter = selectedEncounter;
        OnStateChanged?.Invoke(currentState);
    }

    public void EndCombat(CombatEndState endState)
    {
        lastCombatEndState = endState;

        currentState = GameState.MissionResult;

        //D8: drills leave flags, journal, act progress and the save file untouched
        if (!lastEncounter.isTraining)
            campaignManager.RecordEncounterOutcome(lastEncounter, endState);
        else
            CombatLog.Add($"[Training] {lastEncounter.encounterName} ended ({endState}): campaign state unchanged.");

        gridRoot.SetActive(false);

        // Handle post-combat loot
        if (endState == CombatEndState.Retreat)
        {
            // Squad is extracting — no time to loot
            LootQueue.Clear();
        }
        // Otherwise loot screen will be shown by UI pass (Milestone 26 deferred)
        // LootQueue.HasLoot can be checked here to gate the screen when it exists

        // Route to ending screen if this was the final mission and player won
        if (endState == CombatEndState.FullVictory && lastEncounter.isFinalEncounter)
        {
            currentState = GameState.Ending;

            EndingData ending = campaignManager.GetEnding();

            activeZoneEvent = null;
            OnStateChanged?.Invoke(currentState);
            return;
        }
        
        // Route back to PlanetSide if this was a zone encounter
        if (isZoneEncounter)
        {
            isZoneEncounter = false;

            bool success = endState != CombatEndState.Defeat;

            //D8: drills don't mark completion, stamp zone flags or save planet state
            if (ExplorationController.Instance != null && !lastEncounter.isTraining)
                ExplorationController.Instance.CompleteEncounter(activeEncounterId, success);

            ReturnToPlanetSide();
            OnStateChanged?.Invoke(currentState);
            return;
        }

        CheckLevelUpPending();

        if (endState == CombatEndState.Defeat)
            AudioEventBus.Fire(AudioEventIds.GameFlow.CombatDefeat);
        else
            AudioEventBus.Fire(AudioEventIds.GameFlow.CombatVictory);
        OnStateChanged?.Invoke(currentState);
    }

    public void ReturnToHub()
    {
        EnterHub();
    }

    void HandleCombatEnded(List<Unit> playerUnits, CombatEndState endState)
    {
        SquadManager.Instance.ApplyCombatResults(playerUnits);

        //Drills grant no XP and resolve no objective rewards
        if (lastEncounter.isTraining)
        {
            CombatLog.Add("[Training] Drill ended: no XP or rewards granted.");
            return;
        }

        int encounterLevel = lastEncounter.encounterLevel > 0 ? lastEncounter.encounterLevel : 1;

        List<Unit> spawnedEnemies = combatManager.GetAllUnits().FindAll(u => u.isEnemy);
        int pool = EncounterXPCalculator.GetPool(lastEncounter, spawnedEnemies);

        //Survivors (GDD 3.2): deployed squad members above their death threshold at the end. Disabled, Dying,
        //Stabilized, extracted and Microcosm-removed members count (HP threshold, not Unit.IsDead). The dead get nothing
        var survivors = new List<CharacterData>();
        foreach (Unit unit in playerUnits)
        {
            if (unit.sourceCharacterData == null) continue;

            if (unit.currentHP > unit.GetDeathThreshold())
                survivors.Add(unit.sourceCharacterData);
            else
                CombatLog.Add($"{unit.unitName} died: no XP.");
        }

        string poolSource = lastEncounter.xpReward > 0 ? "authored" : "sum of spawned enemies' XP";
        int share = survivors.Count > 0 ? pool / survivors.Count : 0;
        CombatLog.Add($"XP pool: {pool} ({poolSource}), shared by {survivors.Count} survivor(s): " +
                      $"{share} each before level scaling.");

        SquadManager.Instance.GrantXPToSquadScaled(
            EncounterXPCalculator.CalculateShares(pool, encounterLevel, survivors));

        //Defeat: survivors still share the pool (above), but objective rewards don't resolve
        if (endState == CombatEndState.Defeat) return;

        MissionState missionState = combatManager.GetMissionState();
        if (missionState == null) return;

        // Resolve primary objective reward if completed
        if (lastEncounter.primaryObjective != null &&
            missionState.objectiveCompleted.ContainsKey(lastEncounter.primaryObjective.objectiveId))
        {
            CombatLog.Add($"[Reward] Primary complete: {lastEncounter.primaryObjective.description}");
            ResolveMissionReward(lastEncounter.primaryObjective.reward);
        }

        // Resolve completed secondary objective rewards
        if (lastEncounter.secondaryObjectives != null)
        {
            foreach (var objective in lastEncounter.secondaryObjectives)
            {
                if (missionState.objectiveCompleted.ContainsKey(objective.objectiveId))
                {
                    CombatLog.Add($"[Reward] Secondary complete: {objective.description}");
                    ResolveMissionReward(objective.reward);
                }
            }
        }
    }

    void ResolveMissionReward(MissionReward reward)
    {
        if (reward == null || reward.IsEmpty()) return;

        //Flat credit grant
        if (reward.credits > 0)
            SquadManager.Instance.AddCredits(reward.credits);

        //Specific item grants: deposited in squad inventory
        foreach (string itemId in reward.itemRewards)
        {
            if (!ItemDatabase.Definitions.ContainsKey(itemId))
            {
                Debug.LogWarning($"[Reward] Item definition not found: {itemId}. Skipping.");
                continue;
            }

            ItemInstance item = ItemInstanceFactory.CreateInstance(itemId);
            SquadManager.Instance.squadInventory.AddItem(item);
            CombatLog.Add($"[Reward] Item granted: {itemId}");
        }

        //Loot table roll: deposited in squad inventory
        if (!string.IsNullOrEmpty(reward.lootTableId))
        {
            List<ItemInstance> lootItems = LootResolver.ResolveLoot(reward.lootTableId);
            foreach (var item in lootItems)
            {
                SquadManager.Instance.squadInventory.AddItem(item);
            }

            if (lootItems.Count >0)
                CombatLog.Add($"[Reward] {lootItems.Count} item(s) from loot table deposited in inventory");
        }
    }

    void Awake()
    {
        Instance = this;
    }

    //M30: called by the New Game flow's Start. Starts a clean session at the chosen difficulty with the squad from the
    //squad page (M31). The existing save is not deleted: with a single save file the next save overwrites it
    public void NewGame(DifficultySettings.DifficultyLevel difficulty, List<CharacterData> squad)
    {
        ResetSession();
        DifficultySettings.Current = difficulty;

        CombatLog.Add($"[GameFlow] New Game started ({difficulty})");

        CharacterCreationManager.Instance.StartNewGame(squad);

        EnterHub();
    }

    //M30: clears everything a game in progress leaves in memory, so New Game and Continue/Load start clean
    //(including after Return to Main Menu). The squad itself is rebuilt by CharacterCreationManager.StartNewGame.
    //M31: also called when the New Game squad page opens, so an abandoned session's flags can't unlock creation options
    public void ResetSession()
    {
        NarrativeFlagManager.ClearAll();
        NarrativeJournal.ClearAll();
        ShipInventory.Clear();
        SquadManager.Instance.squadInventory = new Inventory(0f);
        SquadManager.Instance.creditBalance = new CreditBalance();
        SquadManager.Instance.squadRespecCount = 0;
        LootQueue.Clear();

        if (campaignManager != null)
            campaignManager.ResetCampaign();

        if (ExplorationController.Instance != null)
            ExplorationController.Instance.ResetExploration();

        selectedPlanet = null;
        selectedEncounter = null;
        activeZoneEvent = null;
        isZoneEncounter = false;

        //A respec in progress belongs to the discarded session
        if (RespecManager.Instance != null)
            RespecManager.Instance.AbandonRespec();
    }

    //M30: lights the Level Up button for every squad member with a banked level. Portraits also read this on every refresh
    public void CheckLevelUpPending()
    {
        foreach (var character in SquadManager.Instance.GetSquad())
        {
            if (character.CanLevelUp)
                OnLevelUpPending?.Invoke(character);
        }
    }

    public static event System.Action<CharacterData> OnLevelUpPending;
    public static event System.Action<GameState> OnStateChanged;

    public void EnterSystemMap()
    {
        currentState = GameState.SystemMap;

        HideAllPanels();
        //SystemMap UI panel hookup deferred

        if (HubUIController.Instance != null)
            HubUIController.Instance.Hide();

        CombatLog.Add("=== SYSTEM MAP ===");
        CombatLog.Add("Select a destination.");
        OnStateChanged?.Invoke(currentState);
    }

    public void SelectPlanet(PlanetData planet)
    {
        selectedPlanet = planet;
        CombatLog.Add($"[GameFlow] Planet selected: {planet.planetName}");
        EnterPlanetSide();
    }

    void ShowPlanetBriefing()
    {
        currentState = GameState.MissionBrief;

        HideAllPanels();
        //Briefing panel hookup deferred

        CombatLog.Add("=== MISSION BRIEF ===");
        CombatLog.Add($"Planet: {selectedPlanet.planetName}");
        CombatLog.Add("Confirm deployment to enter planet-side.");
        OnStateChanged?.Invoke(currentState);
    }

    public void EnterPlanetSide()
    {
        currentState = GameState.PlanetSide;
        SquadManager.Instance.CreateRuntimeSquad();

        HideAllPanels();
        // PlanetSide zone navigation panel hookup deferred

        CombatLog.Add("=== PLANET SIDE ===");
        CombatLog.Add($"Arrived at {selectedPlanet.planetName}. Select a zone.");

        if (ExplorationController.Instance != null)
            ExplorationController.Instance.EnterPlanet(selectedPlanet);
        else
            Debug.LogWarning("[GameFlow] ExplorationController not found on EnterPlanetSide");
        OnStateChanged?.Invoke(currentState);
    }

    public void ReturnToPlanetSide()
    {
        currentState= GameState.PlanetSide;

        HideAllPanels() ;
        gridRoot.SetActive(false);
        // PlanetSide zone navigation panel hookup deferred

        CombatLog.Add("=== PLANET SIDE ===");
        CombatLog.Add($"Returned to {selectedPlanet?.planetName}. Select a zone.");
        OnStateChanged?.Invoke(currentState);
    }

    // Called by ExplorationController before launching zone combat.
    // Stores the active encounter id so EndCombat() can pass it back.
    private string activeEncounterId;

    public void SetZoneEncounter(bool isZone, string encounterId)
    {
        isZoneEncounter = isZone;
        activeEncounterId = encounterId;
    }

    // Launches combat from a zone event using an authored EncounterData.
    // Mirrors StartEncounter() but does not create a new runtime squad —
    // the squad is already active from entering PlanetSide.
    public void LaunchZoneCombat(ZoneEventDefinition zoneEvent, bool surpriseRound = false)
    {
        activeZoneEvent = zoneEvent;
        selectedEncounter = EncounterDatabase.Get(zoneEvent.combatEncounterId);

        if (selectedEncounter == null)
            Debug.LogError($"[GameFlow] EncounterDatabase returned null for id: {zoneEvent.combatEncounterId}");

        CombatLog.Add($"[GameFlow] Zone combat launched: {selectedEncounter.encounterName}");

        StartCombat(surpriseRound);
    }
}
