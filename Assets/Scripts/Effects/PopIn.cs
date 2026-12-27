using UnityEngine;

/// <summary>
/// Makes something land with a squash when it appears, and can make it shrink away again.
/// </summary>
public class PopIn : MonoBehaviour
{
    public Vector2 startScale = new Vector2(0.7f, 1.8f); // Compared to its normal size
    public float popDuration = 0.25f;
    public float vanishAfter = 0f; // Seconds until it shrinks away, 0 to stay
    public float vanishDuration = 0.2f;

    private Vector3 normalScale;
    private float age;
    private bool hasStarted;

    private void OnEnable()
    {
        age = 0f;
        hasStarted = false; // Wait for the first Update, once other scripts have set the size
    }

    private void OnDisable()
    {
        if (hasStarted) transform.localScale = normalScale;
    }

    private void Update()
    {
        if (!hasStarted)
        {
            normalScale = transform.localScale;
            hasStarted = true;
        }

        Vector2 scale = Vector2.LerpUnclamped(startScale, Vector2.one, OvershootEase(Mathf.Clamp01(age / popDuration)));
        if (vanishAfter > 0f)
        {
            scale *= 1f - Mathf.Clamp01((age - vanishAfter) / vanishDuration);
        }

        transform.localScale = new Vector3(normalScale.x * scale.x, normalScale.y * scale.y, normalScale.z);
        age += Time.deltaTime;
    }

    // Goes a little past the end and settles back
    private static float OvershootEase(float t)
    {
        const float overshoot = 1.7f;
        t -= 1f;
        return 1f + (overshoot + 1f) * t * t * t + overshoot * t * t;
    }
}
