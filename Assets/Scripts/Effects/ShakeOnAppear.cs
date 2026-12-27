using Cinemachine;
using UnityEngine;

/// <summary>
/// Shakes the camera when this object appears.
/// </summary>
[RequireComponent(typeof(CinemachineImpulseSource))]
public class ShakeOnAppear : MonoBehaviour
{
    public float strength = 0.2f;

    private CinemachineImpulseSource source;

    private void Awake()
    {
        source = GetComponent<CinemachineImpulseSource>();
    }

    private void OnEnable()
    {
        source.GenerateImpulse(Random.insideUnitCircle.normalized * strength);
    }
}
