using UnityEngine;

public class CornerArtificialGravityController : ArtificialGravityFieldController
{
    protected override void updateGravityOverride(Collider2D trigger)
    {
        Vector2 location = trigger.transform.position;
        Vector2 newDirection = direction;

        if (Mathf.Abs(location.y - fieldCollider.bounds.min.y) >Mathf.Abs(location.x - fieldCollider.bounds.min.x))
        {
            newDirection = new Vector2(direction.y, -direction.x);
        }

        trigger.gameObject.GetComponent<ObjectController>().setGravityOverride(fieldStrength * (Vector2)(transform.rotation * newDirection));
    }
}
