using UnityEngine;

/// <summary>
/// Changes the cat to match what was bought in the shop.
/// </summary>
public class CatUpgrades : MonoBehaviour
{
    [Header("Golden Cat")]
    public Color goldenColor = new Color(0.98f, 0.95f, 0.21f);
    public Material goldenMaterial; // Unlit, so the gold glows at night instead of turning brown

    [Header("Catnip")]
    public float catnipScale = 1.5f; // How much bigger the cat gets
    public float catnipReach = 1.5f; // Extra stomping height on top of that
    public Transform[] worn; // Children that grow with the cat, such as the hat

    // Runs in Awake so everything is in place before other scripts read positions in Start
    private void Awake()
    {
        if (Inventory.Has(ShopItem.GoldenCat))
        {
            SpriteRenderer sprite = GetComponent<SpriteRenderer>();
            sprite.color = goldenColor;
            sprite.material = goldenMaterial;
        }

        if (Inventory.Has(ShopItem.Catnip))
        {
            Grow();
        }
    }

    private void Grow()
    {
        // The camera, spawners and lights are children of the cat, so shrink them back to where they were
        foreach (Transform child in transform)
        {
            if (System.Array.IndexOf(worn, child) >= 0) continue;

            child.localPosition /= catnipScale;
            child.localScale /= catnipScale;
        }
        transform.localScale *= catnipScale;

        BoxCollider2D feet = GetComponent<BoxCollider2D>();
        feet.offset += Vector2.up * feet.size.y * (catnipReach - 1f) / 2f; // Reach further up, not into the ground
        feet.size = new Vector2(feet.size.x, feet.size.y * catnipReach);
    }
}
