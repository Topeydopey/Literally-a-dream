using UnityEngine;

/// <summary>
/// The player's settings. They are saved on the device, or in the browser for web builds.
/// </summary>
public static class GameSettings
{
    private const string VolumeKey = "Volume";
    private const string MutedKey = "Muted";
    private const float StartingVolume = 0.7f; // Until the player picks their own

    public static float Volume // 0 to 1
    {
        get => PlayerPrefs.GetFloat(VolumeKey, StartingVolume);
        set
        {
            PlayerPrefs.SetFloat(VolumeKey, Mathf.Clamp01(value));
            ApplyVolume();
        }
    }

    public static bool Muted
    {
        get => PlayerPrefs.GetInt(MutedKey, 0) == 1;
        set
        {
            PlayerPrefs.SetInt(MutedKey, value ? 1 : 0);
            ApplyVolume();
        }
    }

    public static void Save()
    {
        PlayerPrefs.Save();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ApplyVolume()
    {
        // Loudness isn't heard evenly, so squaring makes the slider feel smooth
        AudioListener.volume = Muted ? 0f : Volume * Volume;
    }
}
