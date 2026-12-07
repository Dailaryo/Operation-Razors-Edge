using UnityEngine;
using System.Collections.Generic;

public static class MapDatabase
{
    public static Dictionary<string, MapDefinition> Definitions =
        new Dictionary<string, MapDefinition>()
        {
            { MapIds.Default, BuildDefaultMap() },
            { MapIds.TestRoom, BuildTestRoomMap() },
            { MapIds.TrainingRange, BuildTrainingRangeMap() },
            { MapIds.FiringLine, BuildFiringLineMap() },
            { MapIds.RetargetDrill, BuildRetargetDrillMap() },
            { MapIds.MovementDrill, BuildMovementDrillMap() },
            { MapIds.InitiativeDrill, BuildInitiativeDrillMap() },
            { MapIds.CloseQuartersDrill, BuildCloseQuartersDrillMap() },
            { MapIds.ExecutionDrill, BuildExecutionDrillMap() },
        };

    // Flat open 10x8 — eight rows so all six pregens spawn in the entry column
    static MapDefinition BuildDefaultMap()
    {
        return new MapDefinition(MapIds.Default, 10, 8);
    }

    // 8x5 map with a room containing a wall, a door, and a window
    // Room: columns 2-5, rows 1-3
    // North wall: north edge of tiles y=3, x=2..4 (east edge of x=5 closes corner)
    // West wall: east edge of tiles x=1, y=1..3
    // East wall: east edge of tiles x=4, y=1..3 — with a window at y=2
    // South wall: north edge of tiles y=0, x=2..4 — with a door at x=3
    static MapDefinition BuildTestRoomMap()
    {
        var map = new MapDefinition(MapIds.TestRoom, 8, 5);

        // Difficult terrain patch outside the room
        map.SetTerrain(0, 2, TileData.TerrainType.Difficult);
        map.SetTerrain(0, 3, TileData.TerrainType.Difficult);
        map.SetTerrain(1, 2, TileData.TerrainType.Difficult);

        // High ground in the top-right corner
        map.SetTerrain(6, 3, TileData.TerrainType.HighGround);
        map.SetTerrain(7, 3, TileData.TerrainType.HighGround);
        map.SetTerrain(6, 4, TileData.TerrainType.HighGround);
        map.SetTerrain(7, 4, TileData.TerrainType.HighGround);

        // North wall of room: north edge of y=3, x=2,3,4,5
        map.SetNorthEdge(2, 3, EdgeData.EdgeType.Wall);
        map.SetNorthEdge(3, 3, EdgeData.EdgeType.Wall);
        map.SetNorthEdge(4, 3, EdgeData.EdgeType.Wall);
        map.SetNorthEdge(5, 3, EdgeData.EdgeType.Wall);

        // South wall of room: north edge of y=0, x=2,3,4,5
        // Door at x=3 (north edge of tile (3,0))
        map.SetNorthEdge(2, 0, EdgeData.EdgeType.Wall);
        map.SetNorthEdge(3, 0, EdgeData.EdgeType.Door);
        map.SetNorthEdge(4, 0, EdgeData.EdgeType.Wall);
        map.SetNorthEdge(5, 0, EdgeData.EdgeType.Wall);

        // West wall of room: east edge of x=1, y=1,2,3
        map.SetEastEdge(1, 1, EdgeData.EdgeType.Wall);
        map.SetEastEdge(1, 2, EdgeData.EdgeType.Wall);
        map.SetEastEdge(1, 3, EdgeData.EdgeType.Wall);

        // East wall of room: east edge of x=5, y=1,2,3
        // Window at y=2
        map.SetEastEdge(5, 1, EdgeData.EdgeType.Wall);
        map.SetEastEdge(5, 2, EdgeData.EdgeType.Window);
        map.SetEastEdge(5, 3, EdgeData.EdgeType.Wall);

        return map;
    }

    // 10x8 open map for TR-05 Firing Line: range bands and line of sight without edges (walls, doors and windows
    // are descoped until edges have visual indicators; TestRoom keeps them for that work).
    // Marksmen (range 2-5, never move) stand 7-8 columns from the squad's entry edge, so the squad must advance.
    static MapDefinition BuildFiringLineMap()
    {
        var map = new MapDefinition(MapIds.FiringLine, 10, 8);

        // Difficult terrain on the squad's approach
        map.SetTerrain(2, 3, TileData.TerrainType.Difficult);
        map.SetTerrain(3, 3, TileData.TerrainType.Difficult);
        map.SetTerrain(2, 4, TileData.TerrainType.Difficult);

        // High ground on the enemy side, holding one Marksman
        map.SetTerrain(8, 5, TileData.TerrainType.HighGround);
        map.SetTerrain(9, 5, TileData.TerrainType.HighGround);
        map.SetTerrain(8, 6, TileData.TerrainType.HighGround);
        map.SetTerrain(9, 6, TileData.TerrainType.HighGround);

        // Authored Marksman spawns: one in the open, one on high ground
        map.enemySpawnTiles = new List<Vector2Int>
        {
            new Vector2Int(7, 2),
            new Vector2Int(8, 5)
        };

        return map;
    }

    // 12x8 open range for the larger drills (Crowd Control, Escalation, Large Target): six pregens plus
    // four or more enemies, room for ranged bands (RangedAttack 2-5) and area effects. No walls.
    static MapDefinition BuildTrainingRangeMap()
    {
        var map = new MapDefinition(MapIds.TrainingRange, 12, 8);

        // Difficult terrain mid-field: approach costs and forced-movement checks
        map.SetTerrain(5, 2, TileData.TerrainType.Difficult);
        map.SetTerrain(5, 3, TileData.TerrainType.Difficult);
        map.SetTerrain(6, 4, TileData.TerrainType.Difficult);
        map.SetTerrain(6, 5, TileData.TerrainType.Difficult);

        // High ground on the enemy side: range and elevation checks
        map.SetTerrain(9, 6, TileData.TerrainType.HighGround);
        map.SetTerrain(9, 7, TileData.TerrainType.HighGround);
        map.SetTerrain(10, 6, TileData.TerrainType.HighGround);
        map.SetTerrain(10, 7, TileData.TerrainType.HighGround);

        return map;
    }

    // 10x8 for TR-10 Retarget (M29). Impassable column x=4, y=5-7 blocks line of sight (edges are still invisible).
    // Spawn tiles in ZoneEvent order: Skirmisher (1,2), Anchor (Wounded) (1,3), Anchor (1,4), Runner (3,4).
    // Squad slots 2/4/6 stand at (0,3)/(0,2)/(0,1), all adjacent to the Skirmisher; slot 3 at (0,5) sees the Runner
    static MapDefinition BuildRetargetDrillMap()
    {
        var map = new MapDefinition(MapIds.RetargetDrill, 10, 8);

        map.SetTerrain(4, 5, TileData.TerrainType.Impassable);
        map.SetTerrain(4, 6, TileData.TerrainType.Impassable);
        map.SetTerrain(4, 7, TileData.TerrainType.Impassable);

        map.enemySpawnTiles = new List<Vector2Int>
        {
            new Vector2Int(1, 2),
            new Vector2Int(1, 3),
            new Vector2Int(1, 4),
            new Vector2Int(3, 4)
        };

        return map;
    }

    // 10x8 for TR-11 Movement (M29), staged for round 1. Corridor tile (1,4) between Impassable (1,3) and the Anchor
    // (idle, invulnerable) at (1,5). The Interceptor (home (4,4)) takes T = (2,4) on odd rounds. A move planned onto T
    // from (0,4) or (0,3) stops at (1,4), the only free tile 1 from T at the lowest path cost. The Anchor is beside
    // (1,4) and diagonal to T with open corners, so melee from either tile has line of sight (M29-15, M29-18)
    static MapDefinition BuildMovementDrillMap()
    {
        var map = new MapDefinition(MapIds.MovementDrill, 10, 8);

        map.SetTerrain(1, 3, TileData.TerrainType.Impassable);

        map.enemySpawnTiles = new List<Vector2Int> { new Vector2Int(4, 4), new Vector2Int(1, 5) };

        return map;
    }

    // 10x8 open map for TR-12 Initiative Ties (M29). Duelists spawn three tiles from the squad, so each one moves
    // and attacks in round 1 (two actions per unit for the back-to-back check). Order: Quick, Steady, Steady
    static MapDefinition BuildInitiativeDrillMap()
    {
        var map = new MapDefinition(MapIds.InitiativeDrill, 10, 8);

        map.enemySpawnTiles = new List<Vector2Int>
        {
            new Vector2Int(3, 4),
            new Vector2Int(3, 3),
            new Vector2Int(3, 5)
        };

        return map;
    }

    // 10x8 for TR-13 Close Quarters (M29). Dummy (mortal, idle) at (1,4), next to squad slots 1-3 at (0,3)-(0,5).
    // Target (Static) at (9,0) behind Impassable tiles: out of reach and sight, so it is never a retarget candidate,
    // and as an invulnerable unit it keeps the encounter running after the Dummy dies (Kill Units checks)
    static MapDefinition BuildCloseQuartersDrillMap()
    {
        var map = new MapDefinition(MapIds.CloseQuartersDrill, 10, 8);

        map.SetTerrain(8, 0, TileData.TerrainType.Impassable);
        map.SetTerrain(8, 1, TileData.TerrainType.Impassable);
        map.SetTerrain(9, 1, TileData.TerrainType.Impassable);

        map.enemySpawnTiles = new List<Vector2Int> { new Vector2Int(1, 4), new Vector2Int(9, 0) };

        return map;
    }
    // 10x8 open: Executioners beside Meharel (0,5); the second is also beside Harvey (0,6), the only other squad member in reach
    static MapDefinition BuildExecutionDrillMap()
    {
        var map = new MapDefinition(MapIds.ExecutionDrill, 10, 8);

        map.enemySpawnTiles = new List<Vector2Int> { new Vector2Int(1, 5), new Vector2Int(1, 6) };

        return map;
    }

    public static MapDefinition Get(string id)
    {
        if (Definitions.TryGetValue(id, out MapDefinition map)) return map;

        Debug.LogWarning($"[MapDatabase] Map not found: {id}");
        return null;
    }
}
