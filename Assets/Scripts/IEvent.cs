using UnityEngine;

public interface IEvent
{
    public bool interactable { get; set; }

    public void interact();
}
