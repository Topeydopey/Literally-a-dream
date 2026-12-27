using UnityEngine;

public class ArrowKeyPlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f; // Speed of player-controlled movement
    public float autoMoveSpeed = 2f; // Constant automatic speed to the right
    public Rigidbody2D body;

    void Update()
    {
        // Get input for horizontal (Left/Right arrows) and vertical (Up/Down arrows) movement
        // The "Horizontal" and "Vertical" axes also respond to WASD, which belongs to player 1
        float xInput = ArrowInput(KeyCode.LeftArrow, KeyCode.RightArrow);
        float yInput = ArrowInput(KeyCode.DownArrow, KeyCode.UpArrow);

        // Set automatic rightward movement
        float xVelocity = autoMoveSpeed;

        // Add player-controlled movement on the X-axis
        if (xInput > 0) // Right arrow key increases speed
        {
            xVelocity += xInput * moveSpeed;
        }
        else if (xInput < 0) // Left arrow key decreases speed
        {
            xVelocity += xInput * moveSpeed; // Reduces velocity, allowing backward movement
        }

        // Add vertical movement
        float yVelocity = body.linearVelocity.y; // Keep the current Y velocity if there's no vertical input
        if (Mathf.Abs(yInput) > 0)
        {
            yVelocity = yInput * moveSpeed; // Player-controlled vertical input
        }

        // Set the Rigidbody2D velocity to combine automatic rightward movement and player input
        body.linearVelocity = new Vector2(xVelocity, yVelocity);
    }

    private static float ArrowInput(KeyCode negative, KeyCode positive)
    {
        return (Input.GetKey(positive) ? 1f : 0f) - (Input.GetKey(negative) ? 1f : 0f);
    }
}
