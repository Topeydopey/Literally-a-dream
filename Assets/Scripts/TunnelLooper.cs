using UnityEngine;

public class TunnelLooper : MonoBehaviour
{
    public float speed = 5f; // Speed at which the tunnel moves to the left
    public float resetPosition = 10f; // The X position to reset to
    public float offscreenPosition = -10f; // The X position when the tunnel is off-screen

    void Update()
    {
        // Move the tunnel to the left
        transform.Translate(Vector2.left * speed * Time.deltaTime);

        // Check if the tunnel has moved off-screen
        if (transform.position.x <= offscreenPosition)
        {
            // Jump by the full distance instead of snapping to resetPosition. Snapping loses the bit
            // it overshot, which leaves a thin gap between the two pieces.
            transform.position += Vector3.right * (resetPosition - offscreenPosition);
        }
    }
}
