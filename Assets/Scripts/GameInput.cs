using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

/// <summary>
/// Every key and gamepad button the game uses, in one place.
/// Player 2 gets their own gamepad if two are connected, and shares player 1's right stick if not.
/// </summary>
public static class GameInput
{
    // Player 1 walks forward by themselves, so there is no key for moving back
    public static Vector2 Player1Move => Combine(Keys(Key.None, Key.D, Key.S, Key.W), LeftStick(0));

    public static Vector2 Player2Move => Combine(
        Keys(Key.LeftArrow, Key.RightArrow, Key.DownArrow, Key.UpArrow),
        Gamepad.all.Count > 1 ? LeftStick(1) : RightStick(0));

    public static bool TogglePlayer2Pressed => KeyPressed(Key.M) || AnyPadPressed(pad => pad.selectButton);

    // Browsers use Escape to leave fullscreen, so P does the same job
    public static bool PausePressed => KeyPressed(Key.P) || KeyPressed(Key.Escape) || AnyPadPressed(pad => pad.startButton);

    public static bool BackPressed => AnyPadPressed(pad => pad.buttonEast);

    // For moving on where there is no button to select, so a click counts too
    public static bool ConfirmPressed => KeyPressed(Key.Space) || KeyPressed(Key.E) || KeyPressed(Key.Enter)
        || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) || AnyPadPressed(pad => pad.buttonSouth);

    public static bool HasGamepad => Gamepad.all.Count > 0;

    private static Vector2 Keys(Key left, Key right, Key down, Key up)
    {
        return new Vector2(Held(right) - Held(left), Held(up) - Held(down));
    }

    private static float Held(Key key)
    {
        return key != Key.None && Keyboard.current != null && Keyboard.current[key].isPressed ? 1f : 0f;
    }

    private static bool KeyPressed(Key key)
    {
        return Keyboard.current != null && Keyboard.current[key].wasPressedThisFrame;
    }

    private static Vector2 LeftStick(int padIndex)
    {
        if (padIndex >= Gamepad.all.Count) return Vector2.zero;

        Gamepad pad = Gamepad.all[padIndex];
        return Combine(pad.leftStick.ReadValue(), pad.dpad.ReadValue());
    }

    private static Vector2 RightStick(int padIndex)
    {
        return padIndex < Gamepad.all.Count ? Gamepad.all[padIndex].rightStick.ReadValue() : Vector2.zero;
    }

    private static bool AnyPadPressed(System.Func<Gamepad, ButtonControl> button)
    {
        foreach (Gamepad pad in Gamepad.all)
        {
            if (button(pad).wasPressedThisFrame) return true;
        }
        return false;
    }

    // Using two inputs at once shouldn't move the cat faster than one
    private static Vector2 Combine(Vector2 a, Vector2 b)
    {
        return new Vector2(Mathf.Clamp(a.x + b.x, -1f, 1f), Mathf.Clamp(a.y + b.y, -1f, 1f));
    }
}
