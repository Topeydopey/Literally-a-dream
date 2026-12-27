using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Fades a light out quickly after it appears, such as an explosion's.
/// </summary>
[RequireComponent(typeof(Light2D))]
public class LightFlash : MonoBehaviour
{
    public float duration = 0.5f;

    private Light2D flash;
    private float peak;

    private void Awake()
    {
        flash = GetComponent<Light2D>();
        peak = flash.intensity;
    }

    private void OnEnable()
    {
        flash.intensity = peak;
    }

    private void Update()
    {
        flash.intensity = Mathf.MoveTowards(flash.intensity, 0f, peak / duration * Time.deltaTime);
    }
}
