using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Freezes the game while a menu is open on top of it. The pause menu can open over the slot machine,
/// so the game only continues once everything holding the pause has let go.
/// </summary>
public static class GamePause
{
    private static readonly HashSet<Object> holders = new HashSet<Object>();

    public static void Hold(Object holder)
    {
        holders.Add(holder);
        Time.timeScale = 0f;
    }

    public static void Release(Object holder)
    {
        holders.Remove(holder);
        if (holders.Count == 0) Time.timeScale = 1f;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset()
    {
        holders.Clear();
        Time.timeScale = 1f;
    }
}
