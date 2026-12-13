using UnityEngine;

public class CharacterBackup
{
    private CharacterSnapshot snapshot; //M32: includes the class history and favored class choices
    private int respecCount;
    private bool followsRoute; //M30: respec clears it; cancelling restores it

    public static CharacterBackup Capture(CharacterData data)
    {
        var backup = new CharacterBackup();
        backup.snapshot = CharacterSnapshot.Capture(data);
        backup.respecCount = data.respecCount;
        backup.followsRoute = data.followsRoute;
        return backup;
    }

    public void Restore(CharacterData data)
    {
        snapshot.Restore(data);
        data.respecCount = respecCount;
        data.followsRoute = followsRoute;
    }
}