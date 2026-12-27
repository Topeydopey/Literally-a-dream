using TMPro;
using UnityEngine;

/// <summary>
/// Points that float up from whatever was just stomped.
/// </summary>
[RequireComponent(typeof(TextMeshPro))]
public class ScorePopup : MonoBehaviour
{
    public float duration = 0.8f;
    public float riseHeight = 2.5f;
    public Color goldenColor = new Color(1f, 0.93f, 0.3f); // While the golden cat doubles points

    private TextMeshPro label;
    private Vector3 startPosition;
    private float age;

    private void Awake()
    {
        label = GetComponent<TextMeshPro>();
    }

    public void Show(int points)
    {
        label.text = "+" + points;
        label.color = Inventory.Has(ShopItem.GoldenCat) ? goldenColor : Color.white;
        startPosition = transform.position;
        age = 0f;
    }

    private void Update()
    {
        age += Time.deltaTime;
        float progress = Mathf.Clamp01(age / duration);
        float slowing = 1f - (1f - progress) * (1f - progress);
        transform.position = startPosition + Vector3.up * riseHeight * slowing;
        label.alpha = 1f - progress * progress;
    }
}
