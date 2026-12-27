using UnityEngine;

public class QuitButton : MonoBehaviour
{
    public void QuitGame()
    {
        Debug.Log("Quit button clicked! Exiting game...");

        // Exit the application, or go back to the main menu where exiting isn't possible
        GameFlow.QuitOrReturnToMenu();
    }
}
