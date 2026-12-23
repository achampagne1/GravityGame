using UnityEngine;

public class CornerArtificialGravityController : ArtificialGravityFieldController
{
    [SerializeField] private float lockoutTime = .5f;
    private float lockoutTimer = 0f;
    private bool lockedOut = false;
    private bool aboveTransition = false;
    private bool aboveTransitionLatch = false;

    protected override void OnTriggerEnter2D(Collider2D trigger)
    {
        if (!trigger.isTrigger)
        {
            updateGravityOverride(trigger);
        }
    }

    protected override void OnTriggerStay2D(Collider2D trigger)
    {
        if (!trigger.isTrigger)
        {
            updateGravityOverride(trigger);
        }
    }

    protected override void OnTriggerExit2D(Collider2D trigger)
    {
        if (!trigger.isTrigger)
        {
            trigger.gameObject.GetComponent<ObjectController>().setGravityOverride(Vector2.zero);
            lockedOut = false;
        }
    }

    protected override void updateGravityOverride(Collider2D trigger)
    {
        Vector2 location = trigger.transform.position;

        aboveTransition = Mathf.Abs(location.y - fieldCollider.bounds.min.y) > Mathf.Abs(location.x - fieldCollider.bounds.min.x);

        if (lockedOut && Time.time - lockoutTimer >= lockoutTime)
        {
            lockedOut = false;
        }

        if (!lockedOut && aboveTransition != aboveTransitionLatch)
        {
            if(aboveTransition && !aboveTransitionLatch)
                direction = new Vector2(direction.y, -direction.x);
            else
                direction = new Vector2(-direction.y, direction.x);

            lockedOut = true;
            lockoutTimer = Time.time;

            aboveTransitionLatch = aboveTransition;
        }

        trigger.gameObject.GetComponent<ObjectController>().setGravityOverride(fieldStrength * (Vector2)(transform.rotation * direction));
    }
}
