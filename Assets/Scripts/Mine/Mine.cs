using UnityEngine;
using UnityEngine.SceneManagement;

public class Mine : MonoBehaviour
{
    public GameObject explosionPrefab; // Reference to the explosion effect prefab
    public AudioClip explosionSound; // Explosion sound
    public int scorePenalty = 20; // Points to deduct when triggered

    public float blackoutDelay = 0.5f; // Delay before the blackout
    public float transitionDelay = 2f; // Additional delay before transitioning to the shop
    public string shopSceneName = "ShopMenu"; // Name of the shop scene

    [HideInInspector] public GameObject deathScreen; // Set by the MineSpawner, starts inactive in the scene

    private AudioSource audioSource;
    private bool hasExploded = false; // Ensure the mine only goes off once

    private void Start()
    {
        // Add or get an AudioSource component
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Cat") && !hasExploded)
        {
            hasExploded = true;

            // Stop the player's movement
            var playerMovement = other.GetComponent<PlayerMovement>();
            if (playerMovement != null)
            {
                playerMovement.enabled = false; // Disable movement script
            }

            // Trigger the explosion
            Explode();

            // Reduce the player's score
            ScoreManager.instance.AddScore(-scorePenalty);

            // Trigger blackout and transition to the shop
            StartCoroutine(TriggerBlackoutAndTransition());
        }
    }

    private void Explode()
    {
        // Instantiate explosion effect
        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        }

        // Play explosion sound
        if (explosionSound != null)
        {
            audioSource.PlayOneShot(explosionSound);
        }
    }

    private System.Collections.IEnumerator TriggerBlackoutAndTransition()
    {
        // Stop the music immediately
        AmbientMusicManager ambientManager = FindAnyObjectByType<AmbientMusicManager>();
        if (ambientManager != null)
        {
            ambientManager.FadeOutMusic();
        }

        // Wait for the blackout delay
        yield return new WaitForSeconds(blackoutDelay);

        // Black out the screen
        if (deathScreen != null)
        {
            deathScreen.SetActive(true);
        }

        // Wait for the transition delay
        yield return new WaitForSeconds(transitionDelay);

        // Load the shop menu scene
        SceneManager.LoadScene(shopSceneName);
    }
}
