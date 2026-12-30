using UnityEngine;

public class GravityDoorController : MonoBehaviour, IEvent
{
    [SerializeField] bool open = false;
    [SerializeField] private GameObject door;
    [SerializeField] private GameObject lines;
    [SerializeField] private GameObject particles;
    [SerializeField] private Material red;
    [SerializeField] private Material green;
    public bool interactable { get; set; } = false;

    void Start()
    {
        applyState();
    }

    void OnValidate()
    {
        applyState();
    }

    private void applyState()
    {
        particles.SetActive(!open);
        lines.SetActive(!open);

        Material doorMaterial = open ? green : red;
        door.GetComponent<SpriteRenderer>().material = doorMaterial;

        Collider2D doorCollider = door.GetComponent<Collider2D>();
        if (doorCollider != null)
            doorCollider.enabled = !open;
    }

    public void setOpen(bool open)
    {
        this.open = open;
        applyState();
    }

    public void interact()
    {
        setOpen(!open);
    }
}
