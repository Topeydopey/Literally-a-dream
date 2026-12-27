using System;
using System.Collections.Generic;
using UnityEngine;

public enum ShopItem
{
    HardHat, // Survive one mine
    GoldenCat, // Everything stomped is worth double
    Catnip, // The cat grows
    LuckySeven // Slot machines match more often
}

/// <summary>
/// What the player has bought. It lasts for the whole run, and GameFlow empties it when a new one starts.
/// </summary>
public static class Inventory
{
    public static event Action Changed;

    private static readonly HashSet<ShopItem> owned = new HashSet<ShopItem>();

    public static bool Has(ShopItem item)
    {
        return owned.Contains(item);
    }

    public static void Add(ShopItem item)
    {
        if (owned.Add(item)) Changed?.Invoke();
    }

    public static void Remove(ShopItem item)
    {
        if (owned.Remove(item)) Changed?.Invoke();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Clear()
    {
        owned.Clear();
        Changed?.Invoke();
    }
}
