using TMPro;
using UnityEngine;

/// <summary>
/// Shows the controls for a few seconds at the start of a new run, then fades away.
/// </summary>
[RequireComponent(typeof(TextMeshProUGUI))]
public class ControlsHint : MonoBehaviour
{
    [TextArea] public string keyboardText;
    [TextArea] public string gamepadText; // Used instead when a gamepad is connected
    public float showDuration = 8f;
    public float fadeDuration = 1.5f;

    private TextMeshProUGUI hintText;
    private float timer = 0f;

    private void Start()
    {
        // Coming back from the shop with points means the player already knows the controls
        if (ScoreManager.CurrentScore > 0)
        {
            gameObject.SetActive(false);
            return;
        }

        hintText = GetComponent<TextMeshProUGUI>();
    }

    private void Update()
    {
        // Browsers only report a gamepad once a button is pressed, so keep checking
        hintText.text = GameInput.HasGamepad ? gamepadText : keyboardText;

        timer += Time.deltaTime;
        hintText.alpha = 1f - Mathf.Clamp01((timer - showDuration) / fadeDuration);
        if (timer >= showDuration + fadeDuration)
        {
            gameObject.SetActive(false);
        }
    }
}
