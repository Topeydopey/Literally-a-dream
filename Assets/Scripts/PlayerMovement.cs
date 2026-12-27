using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f; // Speed of player-controlled movement
    public float autoMoveSpeed = 2f; // Constant automatic speed to the right
    public Rigidbody2D body;

    [Header("Player 2 Settings")]
    public GameObject player2; // Reference to Player 2 GameObject

    public bool isPaused = false; // Variable to track if the cat is paused

    private void Update()
    {
        if (Time.timeScale == 0f) return; // The pause menu is open

        if (!isPaused) // Only handle movement if not paused
        {
            HandleMovement();
        }

        HandlePlayer2Toggle();
    }

    private void HandleMovement()
    {
        Vector2 input = GameInput.Player1Move;

        // The cat always walks to the right, and moving right only speeds it up
        float xVelocity = autoMoveSpeed + Mathf.Max(input.x, 0f) * moveSpeed;

        // Keep the current Y velocity if there's no vertical input
        float yVelocity = input.y != 0f ? input.y * moveSpeed : body.linearVelocity.y;

        // Set the Rigidbody2D velocity to combine automatic rightward movement and player input
        body.linearVelocity = new Vector2(xVelocity, yVelocity);
    }

    private void HandlePlayer2Toggle()
    {
        // Check if the toggle key is pressed
        if (GameInput.TogglePlayer2Pressed)
        {
            // Toggle Player 2's active state
            if (player2 != null)
            {
                player2.SetActive(!player2.activeSelf);
            }
        }
    }

    public void PauseMovement()
    {
        isPaused = true; // Pause the cat's movement
        body.linearVelocity = Vector2.zero; // Stop all velocity
    }

    public void ResumeMovement()
    {
        isPaused = false; // Resume the cat's movement
    }
}
