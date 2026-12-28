using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Cinemachine;
using UnityEngine.Rendering;

public class VCamController : MonoBehaviour
{
    public CinemachineVirtualCamera vcam;
    static private float currentZoom = 20;
    private ICinemachineCamera highPriorityCam;
    [SerializeField] float zoomSpeed = 5f;
    [SerializeField] float defaultZoom = 20f;
    [SerializeField] float duration = .12f;
    [SerializeField] float shakeMagnitude = .2f;
    [SerializeField] float shootMagnitude = 2f;
    [SerializeField] bool shake = false;
    [SerializeField] bool shakeContinuously = false;
    [SerializeField] GameObject hand;
    private Vector3 originalLocal;
    private Vector2 direction = Vector2.zero;
    private bool active = false;
    private readonly Dictionary<Collider2D, CameraZoneController> cameraZones = new Dictionary<Collider2D, CameraZoneController>();
    private readonly List<Collider2D> cameraZoneOrder = new List<Collider2D>();

    void Start()
    {
        active = isActive();
        vcam.m_Lens.OrthographicSize = currentZoom;
        originalLocal = new Vector3(transform.localPosition.x,transform.localPosition.y,transform.localPosition.z);
        foreach (Camera cam in Camera.allCameras)
        {
            cam.orthographicSize = currentZoom;
        }
    }

    // Update is called once per frame
    void Update()
    {
        active = isActive();

        if (shake)
        {
            StartCoroutine(shakeFunc());
            shake = false;
        }

        if(direction != Vector2.zero)
        {
             if (hand != null && hand.transform.childCount > 0)
             {
                GunController gunController = hand.transform.GetChild(0).GetComponent<GunController>();
                if(gunController != null)
                {
                    shootMagnitude = gunController.getRecoilAmount();
                    StartCoroutine(gunRecoil(direction));
                    direction = Vector2.zero;
                }
             }
        }

        foreach (Camera cam in Camera.allCameras)
        {
            cam.orthographicSize = Mathf.Lerp(cam.orthographicSize,currentZoom,zoomSpeed * Time.deltaTime);
        }


        if (active)
        {
            LensSettings lens = vcam.m_Lens;
            lens.OrthographicSize = Mathf.Lerp(lens.OrthographicSize,currentZoom,zoomSpeed * Time.deltaTime);
            vcam.m_Lens = lens;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.layer == LayerMask.NameToLayer("cameraZone")&&active)
        {
            CameraZoneController cameraZone = collision.GetComponent<CameraZoneController>();
            
            if (!cameraZones.ContainsKey(collision))
            {
                cameraZones.Add(collision, cameraZone);
                cameraZoneOrder.Add(collision);
            }
            currentZoom = cameraZone.getZoomLevel();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("cameraZone")&&active)
        {
            if (cameraZones.Remove(collision))
            {
                cameraZoneOrder.Remove(collision);
            }

            if (cameraZoneOrder.Count > 0)
            {
                Collider2D latestZoneCollider = cameraZoneOrder[cameraZoneOrder.Count - 1];
                currentZoom = cameraZones[latestZoneCollider].getZoomLevel();
            }
            else
            {
                currentZoom = defaultZoom;
            }
        }
    }

    private bool isActive()
    {
        CinemachineBrain brain = Camera.main.GetComponent<CinemachineBrain>();
        return (brain != null && brain.ActiveVirtualCamera is CinemachineVirtualCamera virtualCam);
    }

    private IEnumerator shakeFunc()
    {
        transform.localPosition = new Vector3(originalLocal.x,originalLocal.y,originalLocal.z);
        float elapsedTime = 0f;
        while(elapsedTime < duration||shakeContinuously) //shake continuously is for keping the camera shaking at high velocities
        {
            float xOffset = Random.Range(-.5f, .5f) * shakeMagnitude;
            float yOffset = Random.Range(-.5f, .5f) * shakeMagnitude;

            transform.localPosition = new Vector3(xOffset, yOffset+20, transform.localPosition.z);

            elapsedTime += Time.deltaTime;

            yield return null;
        }
        transform.localPosition = new Vector3(originalLocal.x, originalLocal.y, originalLocal.z);
    }

    private IEnumerator gunRecoil(Vector2 direction)
    {
        direction = HelperFunctions.rotateVector(direction, -transform.eulerAngles.z); //this is to account for the rotation of the player
        float elapsedTime = 0f;
        float recoilDuration = duration * .35f;
        while (elapsedTime < recoilDuration)
        {
            float progress = elapsedTime / recoilDuration;
            float offset = Mathf.Sin(progress * Mathf.PI * .5f) * shootMagnitude;
            transform.localPosition = originalLocal + new Vector3(direction.x * offset, direction.y * offset, 0f);

            elapsedTime += Time.deltaTime;

            yield return null;
        }
        elapsedTime = 0f;
        while (elapsedTime < recoilDuration)
        {
            float progress = elapsedTime / recoilDuration;
            float offset = (1f - progress) * shootMagnitude;
            transform.localPosition = originalLocal + new Vector3(direction.x * offset, direction.y * offset, 0f);

            elapsedTime += Time.deltaTime;

            yield return null;
        }
        transform.localPosition = originalLocal;
    }

    public void setShake(bool shake)
    {
        this.shake = shake;
    }

    public static void setZoom(float zoom)
    {
        currentZoom = zoom;
    }

    public void setShakeContinuously(bool shakeContinuously)
    {
        this.shakeContinuously = shakeContinuously;
    }

    public void setShakeMagnitude(float shakeMagnitude)
    {
        this.shakeMagnitude = shakeMagnitude;
    }

    public void setGunRecoil(Vector2 direction)
    {
        this.direction = direction;
    }

}
