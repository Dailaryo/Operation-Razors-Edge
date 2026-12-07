using UnityEngine;

public static class SaveVersion
{
    public const int V0 = 0;
    public const int V1 = 1;
    public const int V2 = 2;
    public const int V3 = 3; //M31: character identity; the squad is rebuilt from the save. Older saves are discarded (D7)

    public const int Current = V3;
}
