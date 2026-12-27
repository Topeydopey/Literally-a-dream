using UnityEngine;

public class Mine : MonoBehaviour
{
    public GameObject explosionPrefab; // Reference to the explosion effect prefab
    public AudioClip explosionSound; // Explosion sound
    public int scorePenalty = 20; // Points to deduct when triggered

    private AudioSource audioSource;
    private bool hasExploded = false; // Ensure the mine only goes off once

    private void Awake()
    {
        // Add or get an AudioSource component
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    private void OnEnable()
    {
        hasExploded = false; // This mine may be a reused one
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Cat") || hasExploded) return;

        hasExploded = true;

        // Stop the player's movement
        if (other.TryGetComponent(out PlayerMovement playerMovement))
        {
            playerMovement.enabled = false;
        }

        Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        audioSource.PlayOneShot(explosionSound);

        ScoreManager.instance.AddScore(-scorePenalty);
        FindAnyObjectByType<DeathSequence>().Play();
    }
}
