using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.HableCurve;

public class OpenableElectricFence : MonoBehaviour, IEvent
{
    [SerializeField] private List<GameObject> segments = new List<GameObject>();
    [SerializeField] private bool open = false;
    [SerializeField] private bool cycleOpen = false;
    [SerializeField] private float cycleTime = 1.0f;
    [SerializeField] private float closeWidth = 1.0f;
    [SerializeField] private float openSpeed = 1.0f; 
    public bool interactable { get;set; } = false;
    private float width;
    private bool openLatch = false;
    private Coroutine openingCoroutine;

    void Start()
    {
        openLatch = open;
        width = open ? 0.0f : closeWidth;
        if (cycleOpen)
        {
            openingCoroutine = StartCoroutine(cycleOpenCoroutine());
        }

        foreach (GameObject segment in segments)
        {
            segment.transform.localScale = new Vector2(width, segments[0].transform.localScale.y);
            if (open)
            {
                ElectricFenceController controller = segment.GetComponent<ElectricFenceController>();
                controller.stopSound();
            }
        }
    }

    void Update()
    {

        if(cycleOpen && openingCoroutine == null)
        {
            openingCoroutine = StartCoroutine(cycleOpenCoroutine());
        }
        else if (!cycleOpen && openingCoroutine != null)
        {
            StopCoroutine(openingCoroutine);
            openingCoroutine = null;
        }

        width = open ?  0.0f : closeWidth;

        Vector2 vectorWidth = new Vector2(width, segments[0].transform.localScale.y);
        foreach (GameObject segment in segments)
        {
            segment.transform.localScale = Vector2.Lerp(segment.transform.localScale, vectorWidth, Time.deltaTime * openSpeed);
            if(!openLatch && open) {
                ElectricFenceController controller = segment.GetComponent<ElectricFenceController>();
                controller.stopSound();
            }
            else if(openLatch && !open)
            {
                ElectricFenceController controller = segment.GetComponent<ElectricFenceController>();
                controller.startSound();
            }
        }
        openLatch = open;
    }

    private IEnumerator cycleOpenCoroutine()
    {
        while (true)
        {
            open = !open;
            yield return new WaitForSeconds(cycleTime);
        }
    }

    public void interact()
    {
        open = !open;
    }
}
