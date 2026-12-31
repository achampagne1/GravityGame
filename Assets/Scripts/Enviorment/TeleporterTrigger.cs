using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TeleporterTrigger : MonoBehaviour
{
    private TeleporterController teleporterController;

    void Start()
    {
        teleporterController = transform.parent.GetComponent<TeleporterController>();
    }

    // Update is called once per frame
    void Update()
    {
    }

    private void OnTriggerEnter2D(Collider2D trigger)
    {
        if (trigger.gameObject.tag == "Player")
            teleporterController.setPlayerOnPad(true);
    }

    private void OnTriggerExit2D(Collider2D trigger)
    {
        if (trigger.gameObject.tag == "Player")
            teleporterController.setPlayerOnPad(false);
    }
}
