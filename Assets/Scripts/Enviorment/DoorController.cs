using UnityEngine;

public class DoorController : MonoBehaviour,IEvent
{
    public bool interactable { get; set; } = false;
    [SerializeField] bool open = false;
    [SerializeField] GameObject door;
    [SerializeField] float openAngle = 90f;
    [SerializeField] float rotationDuration = 1f;
    private float rotationSpeed = 0f;
    private float rotationProgress = 0f;
    private Transform pivotParent;
    private Vector3 pivotPosition;
    private float rotationAmount;

    void Start()
    {
        SpriteRenderer spriteRenderer = door.GetComponent<SpriteRenderer>();

        pivotPosition = spriteRenderer.transform.TransformPoint(spriteRenderer.sprite.bounds.max);
        pivotParent = door.transform.parent;
        pivotPosition = pivotParent.InverseTransformPoint(pivotPosition);
    }

    void Update()
{
    float targetAngle = open ? openAngle : 0f;

    float distance = Mathf.Abs(targetAngle - rotationAmount);

    if (distance > 0.001f)
    {
        float direction = Mathf.Sign(targetAngle - rotationAmount);

        rotationProgress += Time.deltaTime / rotationDuration;
        rotationProgress = Mathf.Clamp01(rotationProgress);

        // Bell-shaped speed multiplier
        float speedMultiplier = Mathf.Sin(rotationProgress * Mathf.PI);

        rotationAmount += direction * rotationSpeed * speedMultiplier * Time.deltaTime;
        rotationAmount = Mathf.MoveTowards(rotationAmount, targetAngle, rotationSpeed * Time.deltaTime);
    }
    else
    {
        rotationAmount = targetAngle;
        rotationProgress = 0f;
    }

    Vector3 pivotWorldPosition = pivotParent != null
        ? pivotParent.TransformPoint(pivotPosition)
        : pivotPosition;

    Vector3 rotationAxis = door.transform.parent != null
        ? door.transform.parent.forward
        : Vector3.forward;

    door.transform.RotateAround(
        pivotWorldPosition,
        rotationAxis,
        rotationAmount - doorRotationAmount
    );

    doorRotationAmount = rotationAmount;
}

    public void interact()
    {
        open = true;
    }
}
