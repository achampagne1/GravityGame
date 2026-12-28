using UnityEngine;

public class GravityMonitorController : ObjectController
{
    [SerializeField] GameObject arrows;
    [SerializeField] float spinRate = .5f;
    public override void Start()
    {
        base.Start();
        foreach (Transform arrow in arrows.transform)
        {
            arrow.rotation = Quaternion.FromToRotation(Vector2.down, gravityDirection);
        }

    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        Quaternion targetRotation = Quaternion.FromToRotation(Vector2.down,gravityDirection);

        foreach (Transform arrow in arrows.transform)
        {
            arrow.rotation = Quaternion.RotateTowards(arrow.rotation,targetRotation,spinRate * Time.deltaTime);
        }
    }
}
