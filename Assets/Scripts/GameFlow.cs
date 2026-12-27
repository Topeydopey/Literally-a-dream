using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Moves between the menu and the level. The score outlives scene changes, so each of these clears it.
/// </summary>
public static class GameFlow
{
    public static void StartNewRun()
    {
        ResetScore();
        SceneManager.LoadScene("MainLevel");
    }

    public static void ReturnToMainMenu()
    {
        ResetScore();
        SceneManager.LoadScene("MainMenu");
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

    private static void ResetScore()
    {
        if (ScoreManager.instance != null)
        {
            ScoreManager.instance.ResetScore();
        }
    }
}
