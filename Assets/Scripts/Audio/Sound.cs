using UnityEngine;

/// <summary>
/// A sound and how loud to play it. The recordings differ a lot in loudness, so each one is evened out here
/// in the Inspector: jackpots and explosions stand out, and everything else sits just above the music.
/// </summary>
[System.Serializable]
public class Sound
{
    public AudioClip clip;
    [Range(0f, 1f)] public float volume = 1f;

    public void PlayOn(AudioSource source)
    {
        if (clip != null) source.PlayOneShot(clip, volume);
    }
}
