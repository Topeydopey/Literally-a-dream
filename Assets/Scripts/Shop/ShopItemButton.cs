using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// One item on the shop shelf. Change its price and description here in the Inspector.
/// </summary>
[RequireComponent(typeof(Button))]
public class ShopItemButton : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler, IPointerExitHandler
{
    public ShopItem item;
    public int price = 50;
    public string description = "What it does";

    [Header("References")]
    public ShopShelf shelf;
    public Image icon;
    public TextMeshProUGUI priceText;

    private static readonly Color Faded = new Color(1f, 1f, 1f, 0.4f);

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(() => shelf.TryToBuy(item, price));
    }

    private void OnEnable()
    {
        ScoreManager.ScoreChanged += OnScoreChanged;
        Inventory.Changed += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        ScoreManager.ScoreChanged -= OnScoreChanged;
        Inventory.Changed -= Refresh;
    }

    public void OnSelect(BaseEventData eventData) => shelf.Describe(description);
    public void OnDeselect(BaseEventData eventData) => shelf.StopDescribing();
    public void OnPointerEnter(PointerEventData eventData) => shelf.Describe(description);
    public void OnPointerExit(PointerEventData eventData) => shelf.StopDescribing();

    private void OnScoreChanged(int score) => Refresh();

    private void Refresh()
    {
        bool isOwned = Inventory.Has(item);
        priceText.text = isOwned ? "Owned" : price.ToString();
        priceText.color = isOwned || ScoreManager.CurrentScore >= price ? Color.white : Faded;
        icon.color = isOwned ? Faded : Color.white;
    }
}
