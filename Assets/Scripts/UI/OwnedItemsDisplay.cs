using System;
using UnityEngine;

/// <summary>
/// Shows an icon in the level for each item the player owns.
/// </summary>
public class OwnedItemsDisplay : MonoBehaviour
{
    [Serializable]
    public struct ItemIcon
    {
        public ShopItem item;
        public GameObject icon;
    }

    public ItemIcon[] icons;

    private void OnEnable()
    {
        Inventory.Changed += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        Inventory.Changed -= Refresh;
    }

    private void Refresh()
    {
        foreach (ItemIcon entry in icons)
        {
            entry.icon.SetActive(Inventory.Has(entry.item));
        }
    }
}
