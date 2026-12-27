using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Opens the slot machine over the level and freezes the game until the player leaves.
/// </summary>
public class SlotMachineScreen : MonoBehaviour
{
    public SlotMachineSprites slotMachine;
    public Button leaveButton;

    private bool isStillMoving = false; // Whether the keys that steered the cat here are still held

    public void Open()
    {
        if (gameObject.activeSelf) return;

        gameObject.SetActive(true);
        GamePause.Hold(this);
        slotMachine.spinButton.Select();
        isStillMoving = true;
    }

    // Called by the Leave button's OnClick event in the Inspector
    public void Close()
    {
        if (slotMachine.IsSpinning) return; // Wait for the result, the spin is already paid for

        EventSystem.current.SetSelectedGameObject(null);
        gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        GamePause.Release(this); // Also covers the level being unloaded, such as from the pause menu
    }

    private void Update()
    {
        leaveButton.interactable = !slotMachine.IsSpinning;

        // The movement keys also choose buttons, so don't let running into the machine choose Leave
        if (isStillMoving)
        {
            isStillMoving = GameInput.Player1Move != Vector2.zero;
            slotMachine.spinButton.Select();
        }

        // The sound is only paused while the pause menu is open on top, which uses the same button
        if (GameInput.BackPressed && !AudioListener.pause)
        {
            Close();
        }
    }
}
