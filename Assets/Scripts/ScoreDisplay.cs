using TMPro;
using UnityEngine;

/// <summary>
/// Shows the score on a text, and can wobble and change color as points come in.
/// </summary>
[RequireComponent(typeof(TextMeshProUGUI))]
public class ScoreDisplay : MonoBehaviour
{
    public string label = "Things Stomped: "; // Shown before the score
    public bool wobbleOnGain = true; // Whether gaining points plays the effects below

    [Header("Rotation Effect")]
    public float maxRotationIntensity = 30f; // Maximum rotation intensity
    public float rotationIncreaseRate = 1.8f; // How much each gain adds to the rotation
    public float rotationDecreaseRate = 5f; // How quickly the rotation slows down
    public float baseRotationSpeed = 10f; // Speed of the seesaw rotation

    [Header("Color Effect")]
    public float baseColorChangeSpeed = 0.02f; // Base speed for the color change
    public float maxColorChangeMultiplier = 3f; // Maximum multiplier for the color speed
    public float colorChangeThreshold = 15f; // Rotation intensity needed to start changing color

    private TextMeshProUGUI scoreText;
    private Color defaultColor;
    private int shownScore;
    private float rotationIntensity = 0f; // Current strength of the wobble
    private float wobbleTime = 0f;

    private void Awake()
    {
        scoreText = GetComponent<TextMeshProUGUI>();
        defaultColor = scoreText.color;
    }

    private void OnEnable()
    {
        ScoreManager.ScoreChanged += OnScoreChanged;
        Show(ScoreManager.CurrentScore);
    }

    private void OnDisable()
    {
        ScoreManager.ScoreChanged -= OnScoreChanged;
    }

    private void OnScoreChanged(int score)
    {
        if (wobbleOnGain && score > shownScore)
        {
            if (rotationIntensity <= 0f) wobbleTime = 0f;
            rotationIntensity = Mathf.Min(rotationIntensity + rotationIncreaseRate, maxRotationIntensity);
        }

        Show(score);
    }

    private void Show(int score)
    {
        shownScore = score;
        scoreText.text = label + score;
    }

    private void Update()
    {
        if (rotationIntensity <= 0f) return;

        wobbleTime += Time.deltaTime;

        // A sine wave gives a smooth seesaw. The angle reaches zero as the intensity runs out.
        float angle = Mathf.Sin(wobbleTime * baseRotationSpeed) * rotationIntensity;
        transform.localRotation = Quaternion.Euler(0f, 0f, angle);

        if (rotationIntensity >= colorChangeThreshold)
        {
            float speedMultiplier = Mathf.Lerp(1f, maxColorChangeMultiplier, rotationIntensity / maxRotationIntensity);
            float hue = Mathf.PingPong(Time.time * baseColorChangeSpeed * speedMultiplier, 1f);
            scoreText.color = Color.HSVToRGB(hue, 1f, 1f);
        }
        else
        {
            scoreText.color = defaultColor;
        }

        rotationIntensity -= rotationDecreaseRate * Time.deltaTime;
        if (rotationIntensity <= 0f)
        {
            transform.localRotation = Quaternion.identity;
        }
    }
}
