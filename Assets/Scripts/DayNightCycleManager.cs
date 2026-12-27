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
    public Transform catHead; // Where the hat sits when worn, at night or when bought
    public Transform hatOffScreenLocation; // Where the hat waits otherwise

    [Header("Cycle Settings")]
    public int cycleThreshold = 50; // Points between day and night
    public float transitionDuration = 2f; // Duration of the transition
    public float hatDropSpeed = 1f; // Speed of the hat dropping/rising
    public float hatBounce = 0.6f; // How high the hat jumps when a mine hits it at night

    [Header("Day Settings")]
    public Color daySunColor = Color.white; // Sunlight color for day
    public float daySunIntensity = 1f; // Sunlight intensity for day
    public float dayGlobalIntensity = 1f; // Global light intensity for day

    [Header("Night Settings")]
    public Color nightSunColor = Color.blue; // Sunlight color for night
    public float nightSunIntensity = 0.5f; // Sunlight intensity for night
    public float nightGlobalIntensity = 0.3f; // Global light intensity for night

    private bool isNight = false; // Tracks whether it is currently night

    /// <summary>0 in full daylight, 1 at night, and in between while it changes.</summary>
    public float NightAmount { get; private set; }

    private void OnEnable()
    {
        ScoreManager.ScoreChanged += OnScoreChanged;
        Inventory.Changed += OnInventoryChanged;
    }

    private void OnDisable()
    {
        ScoreManager.ScoreChanged -= OnScoreChanged;
        Inventory.Changed -= OnInventoryChanged;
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

    // In the level this only happens when a mine knocks the hard hat off
    private void OnInventoryChanged()
    {
        // At night it bounces and lands again, because the cat still needs the light
        if (isNight) hat.localPosition += Vector3.up * hatBounce;

        StartCoroutine(MoveHat());
    }

    private IEnumerator TransitionLights()
    {
        float start = NightAmount; // The last transition may have been cut short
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
        NightAmount = nightAmount;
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
        bool isWorn = isNight || Inventory.Has(ShopItem.HardHat);
        return (isWorn ? catHead : hatOffScreenLocation).localPosition;
    }
}
