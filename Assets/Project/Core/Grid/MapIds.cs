using UnityEngine;

public static class MapIds
{
    public const string Default = "Default";
    public const string TestRoom = "TestRoom";
    public const string TrainingRange = "TrainingRange"; //Milestone 28: 12x8 range for the larger drills
    public const string FiringLine = "FiringLine"; //Milestone 28: 10x8 open map for TR-05 (edges descoped until they have visual indicators)
    public const string RetargetDrill = "RetargetDrill";     //Milestone 29: TR-10 (Impassable block for line of sight)
    public const string MovementDrill = "MovementDrill";     //Milestone 29: TR-11 (one-tile corridor along row 4)
    public const string InitiativeDrill = "InitiativeDrill"; //Milestone 29: TR-12 (open, authored spawns near the squad)
    public const string CloseQuartersDrill = "CloseQuartersDrill"; //Milestone 29: TR-13 (one Dummy beside the squad)
    public const string ExecutionDrill = "ExecutionDrill"; //Milestone 29: TR-14 (two Executioners beside Meharel)
}
