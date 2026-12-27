using UnityEngine;

/// <summary>
/// What happened during this run, for the ending to look back on. GameFlow clears it when a new run starts.
/// </summary>
public static class RunStats
{
    public static int TreesStomped;
    public static int HumansStomped;
    public static int SlotSpins;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Clear()
    {
        TreesStomped = 0;
        HumansStomped = 0;
        SlotSpins = 0;
    }
}
