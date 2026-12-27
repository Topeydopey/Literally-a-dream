using UnityEngine;

/// <summary>
/// Makes things smaller the further up the field they stand, so the field looks like it stretches to the horizon.
/// </summary>
public class FieldDepth : MonoBehaviour
{
    // The field runs from right below the car window to the horizon
    private const float NearY = -12f;
    private const float FarY = 7f;
    private const float NearScale = 1.25f;
    private const float FarScale = 0.7f;

    private Vector3 normalScale;

    private void Awake()
    {
        normalScale = transform.localScale;
    }

    private void OnEnable()
    {
        transform.localScale = normalScale * ScaleAt(transform.position.y);
    }

    public static float ScaleAt(float y)
    {
        return Mathf.Lerp(NearScale, FarScale, Mathf.InverseLerp(NearY, FarY, y));
    }
}
