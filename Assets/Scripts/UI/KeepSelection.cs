using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Keeps one button selected so a menu can always be used with a gamepad or keyboard.
/// Unity drops the selection when a button is disabled, such as the slot machine's while it spins.
/// </summary>
public class KeepSelection : MonoBehaviour
{
    public Selectable firstSelected; // Selected when the scene starts

    private Selectable lastSelected;

    private void Update()
    {
        GameObject current = EventSystem.current.currentSelectedGameObject;
        if (current != null && current.activeInHierarchy)
        {
            lastSelected = current.GetComponent<Selectable>();
            return;
        }

        if (lastSelected == null || !lastSelected.isActiveAndEnabled)
        {
            lastSelected = firstSelected;
        }

        if (lastSelected.IsInteractable())
        {
            lastSelected.Select();
        }
    }
}
