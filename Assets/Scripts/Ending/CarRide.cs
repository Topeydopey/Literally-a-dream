using UnityEngine;

/// <summary>
/// Drives along at a steady speed. The camera and car window are children of this object.
/// </summary>
public class CarRide : MonoBehaviour
{
    public float speed = 12f;

    private void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }
}
