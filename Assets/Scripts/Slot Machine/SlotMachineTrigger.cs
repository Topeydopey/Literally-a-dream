using UnityEngine;

public class SlotMachineTrigger : MonoBehaviour
{
    public GameObject slotMachineUI; // Reference to the Slot Machine UI (Canvas or parent UI object)

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Cat")) // Check if the colliding object is the cat
        {
            // Pause the cat's movement
            PlayerMovement playerMovement = other.GetComponent<PlayerMovement>();
            if (playerMovement != null)
            {
                playerMovement.PauseMovement();
            }

            // Spawned slot machines can't have the scene's UI assigned beforehand, so look it up
            if (slotMachineUI == null)
            {
                SlotMachineSprites slotMachine = FindAnyObjectByType<SlotMachineSprites>(FindObjectsInactive.Include);
                if (slotMachine != null) slotMachineUI = slotMachine.gameObject;
            }

            // Activate the Slot Machine UI
            if (slotMachineUI != null)
            {
                slotMachineUI.SetActive(true); // Enable the UI first

                // Reset the slot machine state after activation
                SlotMachineSprites slotMachineScript = slotMachineUI.GetComponent<SlotMachineSprites>();
                if (slotMachineScript != null)
                {
                    slotMachineScript.ResetSlotMachine();
                }
                else
                {
                    Debug.LogError("SlotMachineSprites script not found on SlotMachineUI.");
                }
            }

            // Remove the slot machine object after interaction
            PooledObject.Despawn(gameObject);
        }
    }
}
