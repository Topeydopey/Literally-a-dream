using UnityEngine;

public class Mine : MonoBehaviour
{
    public GameObject explosionPrefab; // The explosion effect, which also plays the sound
    public AudioClip explosionSound; // Explosion sound
    public float explosionDuration = 3f; // Time before the explosion is removed, long enough for its sound
    public int scorePenalty = 20; // Points to deduct when triggered

    private bool hasExploded = false; // Ensure the mine only goes off once

    private void OnEnable()
    {
        hasExploded = false; // This mine may be a reused one
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Cat") || hasExploded) return;

        hasExploded = true;

        GameObject explosion = PooledObject.Spawn(explosionPrefab, transform.position, Quaternion.identity, explosionDuration);
        explosion.GetComponent<AudioSource>().PlayOneShot(explosionSound);

        if (Inventory.Has(ShopItem.HardHat))
        {
            Inventory.Remove(ShopItem.HardHat); // The hat takes the hit instead
            PooledObject.Despawn(gameObject);
            return;
        }

        // Stop the player's movement
        if (other.TryGetComponent(out PlayerMovement playerMovement))
        {
            playerMovement.enabled = false;
        }

        ScoreManager.instance.AddScore(-scorePenalty);
        FindAnyObjectByType<DeathSequence>().Play();
    }
}
