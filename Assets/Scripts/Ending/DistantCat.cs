using UnityEngine;

/// <summary>
/// The dream cat, strolling past far behind the treeline and wearing whatever was bought in the shop.
/// It is a child of the car, so its speeds are how fast it slides across the window.
/// </summary>
[RequireComponent(typeof(SpriteRenderer), typeof(Animator))]
public class DistantCat : MonoBehaviour
{
    public float walkingSpeed = -3.4f;
    public float standingSpeed = -4.4f; // Falls behind a little faster once it stops
    public Color goldenColor = new Color(0.93f, 0.88f, 0.42f); // Paler than up close, because of the distance
    public float catnipScale = 1.4f;
    public GameObject hat;

    private bool isWalking = true;

    private void Start()
    {
        if (Inventory.Has(ShopItem.GoldenCat)) GetComponent<SpriteRenderer>().color = goldenColor;
        if (Inventory.Has(ShopItem.Catnip)) transform.localScale *= catnipScale;
        hat.SetActive(Inventory.Has(ShopItem.HardHat));
    }

    private void Update()
    {
        transform.localPosition += Vector3.right * (isWalking ? walkingSpeed : standingSpeed) * Time.deltaTime;
    }

    /// <summary>Stops and looks back at the car.</summary>
    public void NoticeCar()
    {
        isWalking = false;
        GetComponent<Animator>().speed = 0f;
        transform.localScale = Vector3.Scale(transform.localScale, new Vector3(-1f, 1f, 1f));
    }
}
