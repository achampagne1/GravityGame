using UnityEngine;

public class GravityMonitorController : ObjectController
{
    [SerializeField] GameObject Arrow;
    private Vector2 gravityLatch = Vector2.zero;
    public override void Start()
    {
        base.Start();
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        if (gravityLatch != gravityDirection)
        {
            gravityLatch = gravityDirection;
            Arrow.transform.rotation = Quaternion.FromToRotation(Vector2.down, gravityDirection);
        }
    }
}
