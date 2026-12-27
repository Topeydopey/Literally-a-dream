using Cinemachine;
using UnityEngine;

/// <summary>
/// The scenes are composed for 16:9. On narrower windows this zooms out so nothing is cut off at the sides.
/// </summary>
[RequireComponent(typeof(CinemachineVirtualCamera))]
public class FitNarrowScreens : MonoBehaviour
{
    private const float DesignedAspect = 16f / 9f;

    private CinemachineVirtualCamera virtualCamera;
    private float designedSize;

    private void Awake()
    {
        virtualCamera = GetComponent<CinemachineVirtualCamera>();
        designedSize = virtualCamera.m_Lens.OrthographicSize;
    }

    private void Update()
    {
        // The window can be resized at any time, for example by going fullscreen
        float aspect = (float)Screen.width / Screen.height;
        virtualCamera.m_Lens.OrthographicSize = designedSize * Mathf.Max(1f, DesignedAspect / aspect);
    }
}
