using UnityEngine;

public class CornerArtificialGravityController : ArtificialGravityFieldController
{
    [SerializeField] private float transitionThreshold = 0.25f;

    private bool aboveTransition = false;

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
            aboveTransition = false;
        }
    }

    protected override void updateGravityOverride(Collider2D trigger)
    {
        Vector2 location = trigger.transform.position;

        float transitionDifference =(location.y - fieldCollider.bounds.min.y) - (location.x - fieldCollider.bounds.min.x);

        if (!aboveTransition && transitionDifference > transitionThreshold)
        {
            aboveTransition = true;
            direction = new Vector2(direction.y, -direction.x);
        }
        else if (aboveTransition && transitionDifference < -transitionThreshold)
        {
            aboveTransition = false;
            direction = new Vector2(direction.y, -direction.x);
        }

        trigger.gameObject.GetComponent<ObjectController>().setGravityOverride(fieldStrength * (Vector2)(transform.rotation * direction));
    }

}