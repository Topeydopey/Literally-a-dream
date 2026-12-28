using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Fades the music and rain, blacks out the screen and moves on to the shop after the cat dies.
/// Lives in the scene rather than on the mine, so it always finishes even if the mine is removed.
/// </summary>
public class DeathSequence : MonoBehaviour
{
    public GameObject deathScreen; // Black screen, starts inactive
    public AmbientMusicManager ambientMusic; // Music to fade out
    public RainManager rain; // Rain to fade out with the music
    public float blackoutDelay = 0.1f; // Delay before the blackout
    public float transitionDelay = 1f; // Additional delay before transitioning to the shop
    public string shopSceneName = "ShopMenu"; // Name of the shop scene

    private bool hasStarted = false; // Ensure the cat only dies once

    public void Play()
    {
        if (hasStarted) return;

        hasStarted = true;
        StartCoroutine(BlackoutAndTransition());
    }

    private IEnumerator BlackoutAndTransition()
    {
        ambientMusic.FadeOutMusic();
        rain.FadeOutSound(ambientMusic.fadeOutDuration);
        yield return new WaitForSeconds(blackoutDelay);

        deathScreen.SetActive(true);
        yield return new WaitForSeconds(transitionDelay);

        SceneManager.LoadScene(shopSceneName);
    }
}
