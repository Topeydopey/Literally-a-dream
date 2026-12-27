using UnityEngine;

/// <summary>
/// A strip of scenery that repeats sideways forever and moves with the camera to look near or far away.
/// The sprite must tile, and its Sprite Renderer must use the Tiled draw mode, wider than the screen.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class ParallaxLayer : MonoBehaviour
{
    [Tooltip("0 stays with the ground, 1 is as far away as the sky, below 0 is closer than the ground")]
    public float distance = 0.5f;
    [Tooltip("How much it moves up and down with the camera, from 0 to 1")]
    public float verticalFollow = 0f;
    public float driftSpeed = 0f; // Moves by itself, like clouds

    private Transform cameraTransform;
    private float tileWidth;
    private float startX;
    private float startY;

    private void Start()
    {
        cameraTransform = Camera.main.transform;
        startX = transform.position.x;
        startY = transform.position.y;

        Sprite sprite = GetComponent<SpriteRenderer>().sprite;
        tileWidth = sprite.rect.width / sprite.pixelsPerUnit * transform.lossyScale.x;
    }

    private void LateUpdate()
    {
        // Slide within one tile of the camera, which looks the same as an endless strip
        Vector3 cameraPosition = cameraTransform.position;
        float slide = Mathf.Repeat(cameraPosition.x * (1f - distance) - startX - driftSpeed * Time.time, tileWidth);
        transform.position = new Vector3(cameraPosition.x - slide, startY + cameraPosition.y * verticalFollow, transform.position.z);
    }
}
