using TMPro;
using UnityEngine;

/// <summary>
/// The row of items for sale. Handles buying and describes whichever item is selected.
/// </summary>
public class ShopShelf : MonoBehaviour
{
    public TextMeshProUGUI descriptionText;
    public string idleText = "For sale"; // Shown when no item is selected
    public AudioSource audioSource;
    public AudioClip buySound;
    public AudioClip refuseSound;

    private void Start()
    {
        descriptionText.text = idleText;
    }

    public void Describe(string description)
    {
        descriptionText.text = description;
    }

    public void StopDescribing()
    {
        descriptionText.text = idleText;
    }

    public void TryToBuy(ShopItem item, int price)
    {
        if (Inventory.Has(item))
        {
            Refuse("You already have this");
        }
        else if (ScoreManager.CurrentScore < price)
        {
            Refuse("Not enough points");
        }
        else
        {
            ScoreManager.instance.DeductScore(price);
            Inventory.Add(item);
            audioSource.PlayOneShot(buySound);
            descriptionText.text = "Sold!";
        }
    }

    private void Refuse(string reason)
    {
        audioSource.PlayOneShot(refuseSound);
        descriptionText.text = reason;
    }
}
