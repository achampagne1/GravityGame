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
        Vector2 localPosition = transform.InverseTransformPoint(trigger.transform.position);

        BoxCollider2D box = fieldCollider as BoxCollider2D;
        Vector2 localMin = box.offset - box.size * 0.5f;
        Vector2 localMax = box.offset + box.size * 0.5f;

        aboveTransition = Mathf.Abs(localPosition.y - localMin.y) > Mathf.Abs(localPosition.x - localMin.x);

        if (lockedOut && Time.time - lockoutTimer >= lockoutTime)
        {
            lockedOut = false;
        }

        if (!lockedOut && aboveTransition != aboveTransitionLatch)
        {
            if (aboveTransition && !aboveTransitionLatch)
                direction = counterclockwise(direction);
            else
                direction = clockwise(direction);

            lockedOut = true;
            lockoutTimer = Time.time;

            aboveTransitionLatch = aboveTransition;
        }

        Vector2 worldDirection = transform.TransformDirection(direction).normalized;

        trigger.gameObject.GetComponent<ObjectController>().setGravityOverride(fieldStrength * worldDirection);
    }

    private Vector2 clockwise(Vector2 direction)
    {
        return new Vector2(-direction.y, direction.x);
    }

    private Vector2 counterclockwise(Vector2 direction) { 
        return new Vector2(direction.y, -direction.x);
    }
}
