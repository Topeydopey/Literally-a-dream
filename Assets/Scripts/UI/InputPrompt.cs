using TMPro;
using UnityEngine;

/// <summary>
/// Explains the controls, for the keyboard or for a gamepad when one is connected.
/// </summary>
[RequireComponent(typeof(TextMeshProUGUI))]
public class InputPrompt : MonoBehaviour
{
    [TextArea] public string keyboardText;
    [TextArea] public string gamepadText;

    private TextMeshProUGUI label;

    private void Awake()
    {
        label = GetComponent<TextMeshProUGUI>();
    }

    private void Update()
    {
        // Browsers only report a gamepad once a button is pressed, so keep checking
        label.text = GameInput.HasGamepad ? gamepadText : keyboardText;
    }
}
