using UnityEngine;

public class DoorController : MonoBehaviour,IEvent
{
    public bool interactable { get; set; } = false;
    [SerializeField] bool open = false;
    [SerializeField] GameObject door;
    [SerializeField] float openAngle = 90f;
    [SerializeField] float rotationSpeed = 90f;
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
        float nextAngle = Mathf.MoveTowards(
            rotationAmount,
            targetAngle,
            rotationSpeed * Time.deltaTime);

        Vector3 pivotWorldPosition = pivotParent != null
            ? pivotParent.TransformPoint(pivotPosition)
            : pivotPosition;

        Vector3 rotationAxis = door.transform.parent != null
            ? door.transform.parent.forward
            : Vector3.forward;
        door.transform.RotateAround(pivotWorldPosition, rotationAxis, nextAngle - rotationAmount);
        rotationAmount = nextAngle;
    }

    public void interact()
    {
        open = true;
    }
}
