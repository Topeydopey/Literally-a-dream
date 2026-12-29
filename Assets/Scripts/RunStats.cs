using UnityEngine;

/// <summary>
/// What happened during this run, for the ending to look back on. GameFlow clears it when a new run starts.
/// </summary>
public static class RunStats
{
    public static int TreesStomped;
    public static int HumansStomped;
    public static int SlotSpins;
    public static int SlotJackpots;
    public static int SlotSmallWins;
    public static int SlotPointsSpent; // Free spins don't count
    public static int SlotPointsWon;
    public static int SlotProfit => SlotPointsWon - SlotPointsSpent; // Below zero for a loss

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Clear()
    {
        TreesStomped = 0;
        HumansStomped = 0;
        SlotSpins = 0;
        SlotJackpots = 0;
        SlotSmallWins = 0;
        SlotPointsSpent = 0;
        SlotPointsWon = 0;
    }
}
