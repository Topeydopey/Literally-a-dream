using UnityEngine;
using UnityEngine.Rendering.Universal; // Required for Light2D
using UnityEngine.SceneManagement; // Required for scene-loaded event
using System.Collections;

/// <summary>
/// Works out day or night from the score: each block of cycleThreshold points swaps between them.
/// Because it is derived from the score, it can't skip a change or drift when a scene reloads.
/// </summary>
public class DayNightCycleManager : MonoBehaviour
{
    private Light2D sunLight; // The Light2D acting as the sun
    private Light2D globalLight; // The global light (ambient light)

    [Header("Cycle Settings")]
    public int cycleThreshold = 50; // Points between day and night
    public float transitionDuration = 2f; // Duration of the transition

    [Header("Day Settings")]
    public Color daySunColor = Color.white; // Sunlight color for day
    public float daySunIntensity = 1f; // Sunlight intensity for day
    public float dayGlobalIntensity = 1f; // Global light intensity for day

    [Header("Night Settings")]
    public Color nightSunColor = Color.blue; // Sunlight color for night
    public float nightSunIntensity = 0.5f; // Sunlight intensity for night
    public float nightGlobalIntensity = 0.3f; // Global light intensity for night

    private Transform hat;
    private Transform catHead; // Where the hat sits at night
    private Transform hatOffScreenLocation; // Where the hat waits during the day

    [Header("Hat Settings")]
    public float hatDropSpeed = 5f; // Speed of the hat dropping/rising

    private bool isNight = false; // Tracks whether it is currently night

    // The shop, menu and ending have no sky, so there is nothing to change there
    private bool HasSky => sunLight != null && globalLight != null;

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StopAllCoroutines();
        FindSceneReferences();

        // A freshly loaded level always starts in daylight, so match it to the score straight away
        int score = ScoreManager.instance != null ? ScoreManager.instance.GetScore() : 0;
        isNight = IsNightAt(score);
        ApplyImmediately();
    }

    private void FindSceneReferences()
    {
        sunLight = FindTagged<Light2D>("SunLight");
        globalLight = FindTagged<Light2D>("GlobalLight");
        hat = FindTagged<Transform>("Hat");
        catHead = FindTagged<Transform>("CatHead");
        hatOffScreenLocation = FindTagged<Transform>("HatOffScreenLocation");
    }

    private static T FindTagged<T>(string tag) where T : Component
    {
        GameObject found = GameObject.FindWithTag(tag);
        return found != null ? found.GetComponent<T>() : null;
    }

    private bool IsNightAt(int score)
    {
        return score / cycleThreshold % 2 == 1;
    }

    public void OnScoreChanged(int score)
    {
        bool shouldBeNight = IsNightAt(score);
        if (shouldBeNight == isNight) return;

        isNight = shouldBeNight;

        if (HasSky)
        {
            StopAllCoroutines();
            StartCoroutine(TransitionLights());
            StartCoroutine(MoveHat());
        }
    }

    private IEnumerator TransitionLights()
    {
        Color startSunColor = sunLight.color;
        float startSunIntensity = sunLight.intensity;
        float startGlobalIntensity = globalLight.intensity;

        Color targetSunColor = isNight ? nightSunColor : daySunColor;
        float targetSunIntensity = isNight ? nightSunIntensity : daySunIntensity;
        float targetGlobalIntensity = isNight ? nightGlobalIntensity : dayGlobalIntensity;

        float timer = 0f;
        while (timer < transitionDuration)
        {
            yield return null;
            if (!HasSky) yield break; // The scene changed mid-transition

            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / transitionDuration);
            sunLight.color = Color.Lerp(startSunColor, targetSunColor, t);
            sunLight.intensity = Mathf.Lerp(startSunIntensity, targetSunIntensity, t);
            globalLight.intensity = Mathf.Lerp(startGlobalIntensity, targetGlobalIntensity, t);
        }
    }

    private IEnumerator MoveHat()
    {
        if (hat == null || catHead == null || hatOffScreenLocation == null) yield break;

        // The hat, head and off-screen point all travel with the cat, so move in local space
        Vector3 start = hat.localPosition;
        float timer = 0f;

        while (timer < 1f)
        {
            yield return null;
            if (hat == null) yield break; // The scene changed mid-transition

            timer += Time.deltaTime * hatDropSpeed;
            hat.localPosition = Vector3.Lerp(start, HatTarget(), Mathf.SmoothStep(0f, 1f, timer));
        }
    }

    private Vector3 HatTarget()
    {
        Transform target = isNight ? catHead : hatOffScreenLocation;
        return hat.parent != null ? hat.parent.InverseTransformPoint(target.position) : target.position;
    }

    private void ApplyImmediately()
    {
        if (!HasSky) return;

        sunLight.color = isNight ? nightSunColor : daySunColor;
        sunLight.intensity = isNight ? nightSunIntensity : daySunIntensity;
        globalLight.intensity = isNight ? nightGlobalIntensity : dayGlobalIntensity;

        if (hat != null && catHead != null && hatOffScreenLocation != null)
        {
            hat.localPosition = HatTarget();
        }
    }
}
