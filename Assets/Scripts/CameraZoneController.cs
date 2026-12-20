using UnityEngine;

public class CameraZoneController : MonoBehaviour
{
    [SerializeField] private float zoomLevel = 20f;
    public float getZoomLevel()
    {
        return zoomLevel;
    }
}
