using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class CameraZoom: MonoBehaviour
{
    public CinemachineVirtualCamera virtualCamera;
    public float zoomIncrement = 1f;
    public float maxZoomSize = 10f;
    public float minZoomSize = 5f;

    void Start()
    {
        if (virtualCamera == null)
        {
            Debug.LogError("La cámara virtual no está asignada en el inspector.");
            enabled = false;
        }
    }
    public void ZoomIn()
    {
        if (virtualCamera.m_Lens.OrthographicSize < maxZoomSize)
        {
            virtualCamera.m_Lens.OrthographicSize += zoomIncrement;
            ClampZoom();
        }
    }
    public void ZoomOut()
    {
        if (virtualCamera.m_Lens.OrthographicSize > minZoomSize)
        {
            virtualCamera.m_Lens.OrthographicSize -= zoomIncrement;
            ClampZoom();
        }
    }
    void ClampZoom()
    {
        virtualCamera.m_Lens.OrthographicSize = Mathf.Clamp(virtualCamera.m_Lens.OrthographicSize, minZoomSize, maxZoomSize);
    }
}
