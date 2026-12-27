using UnityEngine;

/// <summary>
/// The slot machine standing in the level. Walking into it opens the slot machine screen.
/// </summary>
public class SlotMachineTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Cat")) return;

        FindAnyObjectByType<SlotMachineScreen>(FindObjectsInactive.Include).Open();
        PooledObject.Despawn(gameObject);
    }
}
