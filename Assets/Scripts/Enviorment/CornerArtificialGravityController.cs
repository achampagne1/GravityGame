using UnityEngine;

public class CornerArtificialGravityController : ArtificialGravityFieldController
{
    [SerializeField] private float transitionTime = .1f;
    private float transitionStart = 0f;
    private bool transitioned = false;

    protected override void OnTriggerEnter2D(Collider2D trigger)
    {
        if (!trigger.isTrigger)
        {
            transitionStart = Time.time;
            updateGravityOverride(trigger);
        }
    }

    protected override void OnTriggerStay2D(Collider2D trigger)
    {
        if (!trigger.isTrigger)
        {
            if(!transitioned && Time.time - transitionStart >= transitionTime)
            {
                direction = new Vector2(direction.y, -direction.x);
                transitioned = true;
            }
            updateGravityOverride(trigger);
        }
    }

    protected override void OnTriggerExit2D(Collider2D trigger)
    {
        if (!trigger.isTrigger)
        {
            direction = new Vector2(-direction.y, -direction.x);
            transitioned = false;
            trigger.gameObject.GetComponent<ObjectController>().setGravityOverride(Vector2.zero);
        }
    }
}
