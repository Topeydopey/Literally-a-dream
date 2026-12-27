using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance; // Singleton instance
    public TextMeshProUGUI scoreText; // Reference to the score text
    private int score = 0;

    [Header("References")]
    public DayNightCycleManager dayNightCycleManager; // Reference to the DayNightCycleManager

    // Rotation effect settings
    private float currentRotationIntensity = 0f; // Current rotation intensity
    public float maxRotationIntensity = 30f; // Maximum rotation intensity
    public float rotationIncreaseRate = 2f; // How quickly the rotation increases
    public float rotationDecreaseRate = 5f; // How quickly the rotation slows down
    public float baseRotationSpeed = 10f; // Speed of the seesaw rotation

    // Color effect settings
    public float baseColorChangeSpeed = 0.02f; // Base speed for the color change
    public float maxColorChangeMultiplier = 3f; // Maximum multiplier for the color speed
    public float colorChangeThreshold = 15f; // Threshold for rotation intensity to trigger color change

    private Color defaultColor = Color.white; // Default white color
    private Coroutine effectRoutine; // The running wobble effect, if any

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public int GetScore()
    {
        return score;
    }

    private void Start()
    {
        UpdateScoreText();
    }

    private void OnEnable()
    {
        // Listen to the sceneLoaded event to dynamically reassign scoreText
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        // Unsubscribe from the sceneLoaded event to avoid memory leaks
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // The old score text was destroyed with its scene, so the effect on it has to stop too
        StopEffects();

        if (scoreText == null)
        {
            // Only the main level has a score text. The menu, shop and ending don't.
            GameObject scoreTextObject = GameObject.FindWithTag("ScoreText");
            if (scoreTextObject != null)
            {
                scoreText = scoreTextObject.GetComponent<TextMeshProUGUI>();
            }
        }

        UpdateScoreText();
    }

    public void AddScore(int amount)
    {
        SetScore(score + amount);

        // Only celebrate gaining points, and only where there is a score text to wobble
        if (amount > 0 && scoreText != null)
        {
            currentRotationIntensity = Mathf.Min(currentRotationIntensity + rotationIncreaseRate, maxRotationIntensity);

            if (effectRoutine == null)
            {
                effectRoutine = StartCoroutine(PlayEffects());
            }
        }
    }

    public bool DeductScore(int amount)
    {
        if (score >= amount)
        {
            SetScore(score - amount);
            return true; // Deduction successful
        }
        return false; // Not enough points
    }

    public void ResetScore()
    {
        SetScore(0);
    }

    private void SetScore(int newScore)
    {
        score = Mathf.Max(newScore, 0);
        UpdateScoreText();

        if (dayNightCycleManager != null)
        {
            dayNightCycleManager.OnScoreChanged(score);
        }
    }

    private void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "Things Stomped: " + score;
        }
    }

    private void StopEffects()
    {
        if (effectRoutine != null)
        {
            StopCoroutine(effectRoutine);
            effectRoutine = null;
        }
        currentRotationIntensity = 0f;
    }

    private IEnumerator PlayEffects()
    {
        float elapsedTime = 0f;

        while (currentRotationIntensity > 0 && scoreText != null)
        {
            elapsedTime += Time.deltaTime;

            // Calculate the rotation angle using a sine wave for smooth oscillation
            float angle = Mathf.Sin(elapsedTime * baseRotationSpeed) * currentRotationIntensity;
            scoreText.transform.rotation = Quaternion.Euler(0f, 0f, angle);

            // Apply color change only if the rotation intensity is above the threshold
            if (currentRotationIntensity >= colorChangeThreshold)
            {
                float colorSpeed = Mathf.Lerp(baseColorChangeSpeed, baseColorChangeSpeed * maxColorChangeMultiplier, currentRotationIntensity / maxRotationIntensity);
                float t = Mathf.PingPong(Time.time * colorSpeed, 1f);
                scoreText.color = Color.HSVToRGB(t, 1f, 1f);
            }
            else
            {
                // Reset to default color if below the threshold
                scoreText.color = defaultColor;
            }

            // Gradually reduce the rotation intensity
            currentRotationIntensity = Mathf.Max(currentRotationIntensity - rotationDecreaseRate * Time.deltaTime, 0f);

            yield return null;
        }

        // Reset rotation and color after the effect ends
        if (scoreText != null)
        {
            scoreText.transform.rotation = Quaternion.identity;
            scoreText.color = defaultColor;
        }
        effectRoutine = null;
    }
}
