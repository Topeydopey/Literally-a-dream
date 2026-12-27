using UnityEngine;

public class ArrowKeyPlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f; // Speed of player-controlled movement
    public float autoMoveSpeed = 2f; // Constant automatic speed to the right
    public Rigidbody2D body;

    void Update()
    {
        Vector2 input = GameInput.Player2Move;

        // Unlike player 1, this cat can also slow down and walk backward
        float xVelocity = autoMoveSpeed + input.x * moveSpeed;

        // Keep the current Y velocity if there's no vertical input
        float yVelocity = input.y != 0f ? input.y * moveSpeed : body.linearVelocity.y;

        // Set the Rigidbody2D velocity to combine automatic rightward movement and player input
        body.linearVelocity = new Vector2(xVelocity, yVelocity);
    }
}
