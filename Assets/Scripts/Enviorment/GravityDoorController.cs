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

    private bool openLatch = false;

    void Start()
    {
        openLatch = open;
    }

    void FixedUpdate()
    {
        if (openLatch != open)
        {
            particles.SetActive(!open);
            lines.SetActive(!open);
            Material doorMaterial = open ? green : red;
            door.GetComponent<SpriteRenderer>().material = doorMaterial;
            door.GetComponent<Collider2D>().enabled = !open;
        }
        openLatch = open;
    }
    public void setOpen(bool open)
    {
        this.open = open;
    }

    public void interact()
    {
        setOpen(!open);
    }

}
