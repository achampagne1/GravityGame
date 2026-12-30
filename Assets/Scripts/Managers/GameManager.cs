using UnityEngine;

public class GameManager : MonoBehaviour
{
    private Vector2 sizeLatch = Vector2.zero;

    void Awake()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
        updateRenderTex();
    }

    // Update is called once per frame
    void Update()
    {
        updateRenderTex();
    }

    private void updateRenderTex()
    {
        if (Screen.width != sizeLatch.x || Screen.height != sizeLatch.y)
        {
            Camera[] cameras = FindObjectsByType<Camera>();

            foreach (Camera cam in cameras)
            {
                RenderTexture rt = cam.targetTexture;
                cam.aspect = (float)Screen.width / Screen.height;
                if (rt != null)
                {
                    rt.Release();

                    rt.width = Screen.width;
                    rt.height = Screen.height;

                    rt.Create();
                }
            }

            sizeLatch = new Vector2(Screen.width, Screen.height);
        }
    }
}
