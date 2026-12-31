using UnityEngine;

public class OverlayShaderController : MonoBehaviour
{
    [SerializeField] private GameObject ui;
    [SerializeField] private Material pauseMaterial;
    [SerializeField] private int pauseLineCount;
    [SerializeField] private int normalLineCount;
    [SerializeField] private float pauseVariation;
    [SerializeField] private float normalVariation;

    private UIHandler uiHandler;
    private bool pauseOpen = false;

    void Start()
    {
        uiHandler = ui.GetComponent<UIHandler>();
        uiHandler.pauseStateChanged += updateShader;
        updateShader(false);
    }

    void Update()
    {
        pauseMaterial.SetFloat("_UnscaledTime", Time.unscaledTime);
    }

    private void OnValidate()
    {
        updateShader(pauseOpen);
    }

    void updateShader(bool pauseOpen)
    {
        this.pauseOpen = pauseOpen;
        if (pauseOpen)
        {
            pauseMaterial.SetFloat("_LineCount", pauseLineCount);
            pauseMaterial.SetFloat("_Variation", pauseVariation);
            pauseMaterial.SetFloat("_Tear", 1f);
        }
        else
        {
            pauseMaterial.SetFloat("_LineCount", normalLineCount);
            pauseMaterial.SetFloat("_Variation", normalVariation);
            pauseMaterial.SetFloat("_Tear", 0f);
        }
    }
}