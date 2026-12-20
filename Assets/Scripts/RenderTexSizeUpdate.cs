using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class RenderTexSizeUpdate : MonoBehaviour
{
    private Vector2 sizeLatch = Vector2.zero;

    void Start()
    {
        updateRenderTex();
    }
    void Update()
    {
        updateRenderTex();
    }

    private void updateRenderTex()
    {
        if(Screen.width != sizeLatch.x || Screen.height!= sizeLatch.y)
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