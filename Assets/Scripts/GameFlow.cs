using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Moves between the menu and the level. The score and bought items outlive scene changes, so each of these clears them.
/// </summary>
public static class GameFlow
{
    public static void StartNewRun()
    {
        ResetRun();
        SceneManager.LoadScene("MainLevel");
    }

    public static void ReturnToMainMenu()
    {
        ResetRun();
        SceneManager.LoadScene("MainMenu");
    }

    /// <summary>For when the screen is already black, such as with closed eyes: the menu fades in from there.</summary>
    public static void FadeIntoMainMenu(float duration)
    {
        ResetRun();
        FadeInFromBlack.LoadScene("MainMenu", duration);
    }

    /// <summary>
    /// Closes the game on desktop. A browser tab can't be closed from the game, and neither can
    /// Play Mode in the editor, so there it goes back to the main menu instead.
    /// </summary>
    public static void QuitOrReturnToMenu()
    {
#if UNITY_WEBGL || UNITY_EDITOR
        ReturnToMainMenu();
#else
        Application.Quit();
#endif
    }

    private static void ResetRun()
    {
        Inventory.Clear();
        RunStats.Clear();
        if (ScoreManager.instance != null)
        {
            ScoreManager.instance.ResetScore();
        }
    }
}
