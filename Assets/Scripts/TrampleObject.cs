using UnityEngine;

/// <summary>
/// Anything the cat can stomp, such as trees and humans.
/// </summary>
public class TrampleObject : MonoBehaviour
{
    public GameObject trampledVersion; // The flattened version left behind, which plays the sound and effects
    public ScorePopup scorePopup; // The points that float up
    public int scoreValue = 10;
    public bool isHuman = false; // Counted apart from trees for the ending
    public string trampleTag = "Cat"; // Tag of the object that can trample this
    public AudioClip[] trampleSounds; // One is picked at random when trampled
    public float soundVolume = 1f; // Volume of the trample sound (0 to 1)
    public float trampledDespawnTime = 10f; // Time before the flattened version is removed, long enough to scroll off screen

    private bool isTrampled = false; // Ensure trample logic runs only once

    private void OnEnable()
    {
        isTrampled = false; // This object may be a reused one
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(trampleTag) && !isTrampled)
        {
            isTrampled = true;
            Trample();
        }
    }

    private void Trample()
    {
        GameObject trampled = PooledObject.Spawn(trampledVersion, transform.position, transform.rotation, trampledDespawnTime);

        if (trampleSounds.Length > 0)
        {
            AudioClip sound = trampleSounds[Random.Range(0, trampleSounds.Length)];
            trampled.GetComponent<AudioSource>().PlayOneShot(sound, soundVolume);
        }

        int points = Inventory.Has(ShopItem.GoldenCat) ? scoreValue * 2 : scoreValue;
        ScoreManager.instance.AddScore(points);
        if (isHuman) RunStats.HumansStomped++; else RunStats.TreesStomped++;

        GameObject popup = PooledObject.Spawn(scorePopup.gameObject, transform.position, Quaternion.identity, scorePopup.duration);
        popup.GetComponent<ScorePopup>().Show(points);

        PooledObject.Despawn(gameObject);
    }
}
