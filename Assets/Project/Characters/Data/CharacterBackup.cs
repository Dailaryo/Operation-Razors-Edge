using UnityEngine;

public class CharacterBackup
{
    private CharacterSnapshot snapshot;
    private int respecCount;
    private bool followsRoute; //M30: respec clears it; cancelling restores it
    private string classId;    //M31 (D8): respec can change the class; cancelling restores it

    public static CharacterBackup Capture(CharacterData data)
    {
        var backup = new CharacterBackup();
        backup.snapshot = CharacterSnapshot.Capture(data);
        backup.respecCount = data.respecCount;
        backup.followsRoute = data.followsRoute;
        backup.classId = data.classId;
        return backup;
    }

    public void Restore(CharacterData data)
    {
        data.classId = classId; //first, so anything restored after it sees the original class
        snapshot.Restore(data);
        data.respecCount = respecCount;
        data.followsRoute = followsRoute;
    }
}