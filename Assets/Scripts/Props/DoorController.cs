using UnityEngine;

public class DoorController : MonoBehaviour,IEvent
{
    [SerializeField] bool open = false;
    [SerializeField] GameObject door;
    [SerializeField] float openAngle = 90f;
    [SerializeField] float rotationSpeed = 90f;
    public bool interactable { get; set; } = false;
    private Quaternion initialRotation;
    private Vector3 hingePosition;
    private Vector3 hingeOffset;

    void Start()
    {
        if (door == null)
        {
            Debug.LogError("DoorController requires a door object.", this);
            enabled = false;
            return;
        }

        SpriteRenderer spriteRenderer = door.GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer == null || spriteRenderer.sprite == null)
        {
            Debug.LogError("DoorController requires a SpriteRenderer with a sprite assigned.", this);
            enabled = false;
            return;
        }

        initialRotation = door.transform.localRotation;
        Bounds spriteBounds = spriteRenderer.sprite.bounds;
        Vector3 spriteTopRight = new Vector3(spriteBounds.max.x, spriteBounds.max.y, spriteBounds.center.z);
        hingeOffset = door.transform.InverseTransformPoint(
            spriteRenderer.transform.TransformPoint(spriteTopRight));
        Vector3 scaledHingeOffset = Vector3.Scale(hingeOffset, door.transform.localScale);
        hingePosition = door.transform.localPosition + initialRotation * scaledHingeOffset;
    }

    void FixedUpdate()
    {
        Quaternion closedRotation = initialRotation;
        Quaternion targetRotation = open
            ? closedRotation * Quaternion.Euler(0f, 0f, openAngle)
            : closedRotation;

        door.transform.localRotation = Quaternion.RotateTowards(
            door.transform.localRotation,
            targetRotation,
            rotationSpeed * Time.deltaTime);

        Vector3 scaledHingeOffset = Vector3.Scale(hingeOffset, door.transform.localScale);
        door.transform.localPosition = hingePosition - door.transform.localRotation * scaledHingeOffset;
    }

    public void setOpen(bool open)
    {
        this.open = open;
    }

    public bool getOpen()
    {
        return open;
    }

    public void interact()
    {
        setOpen(!open);
    }
}
