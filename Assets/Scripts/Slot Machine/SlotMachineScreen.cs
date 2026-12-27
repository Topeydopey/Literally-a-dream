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

    public void Open()
    {
        if (gameObject.activeSelf) return;

        gameObject.SetActive(true);
        GamePause.Hold(this);
        slotMachine.spinButton.Select();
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

        // The sound is only paused while the pause menu is open on top, which uses the same button
        if (GameInput.BackPressed && !AudioListener.pause)
        {
            Close();
        }
    }
}
