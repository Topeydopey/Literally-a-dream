using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Grows a button's artwork while it is selected or under the mouse.
/// </summary>
public class SelectedHighlight : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler, IPointerExitHandler
{
    public Transform artwork; // What to grow
    public float highlightedScale = 1.12f;
    public float speed = 12f; // How quickly it grows and shrinks

    private Vector3 normalScale;
    private bool isSelected = false;
    private bool isHovered = false;

    private void Awake()
    {
        normalScale = artwork.localScale;
    }

    private void OnDisable()
    {
        isSelected = false;
        isHovered = false;
        artwork.localScale = normalScale;
    }

    public void OnSelect(BaseEventData eventData) => isSelected = true;
    public void OnDeselect(BaseEventData eventData) => isSelected = false;
    public void OnPointerEnter(PointerEventData eventData) => isHovered = true;
    public void OnPointerExit(PointerEventData eventData) => isHovered = false;

    private void Update()
    {
        Vector3 target = isSelected || isHovered ? normalScale * highlightedScale : normalScale;
        artwork.localScale = Vector3.Lerp(artwork.localScale, target, speed * Time.unscaledDeltaTime);
    }
}
