using UnityEngine;
using UnityEngine.SceneManagement;

public static class GameExit
{
    /// <summary>
    /// Closes the game on desktop. A browser tab can't be closed from the game, and neither can
    /// Play Mode in the editor, so there it starts over from the main menu instead.
    /// </summary>
    public static void QuitOrRestart()
    {
#if UNITY_WEBGL || UNITY_EDITOR
        if (ScoreManager.instance != null)
        {
            ScoreManager.instance.ResetScore(); // The score outlives scene changes, so clear it for the new run
        }
        SceneManager.LoadScene("MainMenu");
#else
        Application.Quit();
#endif
    }
}
