using UnityEngine;
using UnityEngine.Rendering.Universal; // Required for Light2D
using System.Collections;

/// <summary>
/// Works out day or night from the score: each block of cycleThreshold points swaps between them.
/// Because it is derived from the score, it can't skip a change or drift when the level reloads.
/// </summary>
public class DayNightCycleManager : MonoBehaviour
{
    [Header("Scene References")]
    public Light2D sunLight; // The Light2D acting as the sun
    public Light2D globalLight; // The global light (ambient light)
    public Transform hat;
    public Transform catHead; // Where the hat sits at night
    public Transform hatOffScreenLocation; // Where the hat waits during the day

    [Header("Cycle Settings")]
    public int cycleThreshold = 50; // Points between day and night
    public float transitionDuration = 2f; // Duration of the transition
    public float hatDropSpeed = 1f; // Speed of the hat dropping/rising

    [Header("Day Settings")]
    public Color daySunColor = Color.white; // Sunlight color for day
    public float daySunIntensity = 1f; // Sunlight intensity for day
    public float dayGlobalIntensity = 1f; // Global light intensity for day

    [Header("Night Settings")]
    public Color nightSunColor = Color.blue; // Sunlight color for night
    public float nightSunIntensity = 0.5f; // Sunlight intensity for night
    public float nightGlobalIntensity = 0.3f; // Global light intensity for night

    private bool isNight = false; // Tracks whether it is currently night

    private void OnEnable()
    {
        ScoreManager.ScoreChanged += OnScoreChanged;
    }

    private void OnDisable()
    {
        ScoreManager.ScoreChanged -= OnScoreChanged;
    }

    private void Start()
    {
        // The score carries over between runs, so the level may need to open at night
        isNight = IsNightAt(ScoreManager.CurrentScore);
        SetLights(isNight ? 1f : 0f);
        hat.localPosition = HatTarget();
    }

    private bool IsNightAt(int score)
    {
        return score / cycleThreshold % 2 == 1;
    }

    private void OnScoreChanged(int score)
    {
        bool shouldBeNight = IsNightAt(score);
        if (shouldBeNight == isNight) return;

        isNight = shouldBeNight;
        StopAllCoroutines();
        StartCoroutine(TransitionLights());
        StartCoroutine(MoveHat());
    }

    private IEnumerator TransitionLights()
    {
        // Start from the current brightness, in case the last transition was cut short
        float start = Mathf.InverseLerp(dayGlobalIntensity, nightGlobalIntensity, globalLight.intensity);
        float target = isNight ? 1f : 0f;

        for (float timer = 0f; timer < transitionDuration; timer += Time.deltaTime)
        {
            SetLights(Mathf.Lerp(start, target, timer / transitionDuration));
            yield return null;
        }

        SetLights(target);
    }

    private void SetLights(float nightAmount)
    {
        sunLight.color = Color.Lerp(daySunColor, nightSunColor, nightAmount);
        sunLight.intensity = Mathf.Lerp(daySunIntensity, nightSunIntensity, nightAmount);
        globalLight.intensity = Mathf.Lerp(dayGlobalIntensity, nightGlobalIntensity, nightAmount);
    }

    private IEnumerator MoveHat()
    {
        // The hat, head and off-screen point all travel with the cat, so move in local space
        Vector3 start = hat.localPosition;

        for (float timer = 0f; timer < 1f; timer += Time.deltaTime * hatDropSpeed)
        {
            hat.localPosition = Vector3.Lerp(start, HatTarget(), Mathf.SmoothStep(0f, 1f, timer));
            yield return null;
        }

        hat.localPosition = HatTarget();
    }

    private Vector3 HatTarget()
    {
        return (isNight ? catHead : hatOffScreenLocation).localPosition;
    }
}
