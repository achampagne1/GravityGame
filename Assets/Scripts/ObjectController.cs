using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using UnityEngine;

public class ObjectController : MonoBehaviour, ILeft
{

    //object creation
    protected Rigidbody2D rb;
    protected Transform planetCenter;
    protected StopWatch groundStopWatch;
    protected SpriteRenderer spriteRenderer;
    private GravityPoint closestField;
    private Collider2D collider;
    GravityPoint selfPoint = new GravityPoint();


    //public game variables
    public float terminalVelocity = 30f;
    public bool facingLeft { get; set; } = false;
    public int facingLeftInt { get; set; } = 1;

    //when an object is created, you need to set these flags
    [SerializeField] protected bool gravityAffected = true;
    [SerializeField] protected bool orientToGravity = true;
    [SerializeField] protected bool updateGravityField = false;
    [SerializeField] protected bool calculateIsGrounded = false;
    [SerializeField] protected bool simulated = false;

    //game variables
    static protected int layerMaskPlatforms = 0;
    protected bool up = false;
    [SerializeField] protected bool isGrounded = false;
    protected float heightObject = 0;
    private float groundAngle = 0f;
    private float steepestGrade = 135f;


    //vectors
    protected Vector2 gravityDirection = new Vector2(0, 0);
    protected Vector2 gravityForce = new Vector2(0, 0);
    protected Vector2 forceLocal = new Vector2(0, 0);
    private Vector2 gravityOverride = new Vector2(0, 0);

    public virtual void Start()
    {
        groundStopWatch = new StopWatch();
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        if(layerMaskPlatforms == 0)
            layerMaskPlatforms = LayerMask.GetMask("platform", "planet");
        heightObject = getHeight();

        StartCoroutine(findClosestField());
    }

    public virtual void FixedUpdate()
    {
        if (simulated)
        {
            if (calculateIsGrounded)
                isGrounded = IsGrounded();

            calculateGravity();

            up = Vector2.Dot(rb.linearVelocity, gravityDirection) < 0;

            if (gravityAffected)
            {
                //if (groundAngle < steepestGrade)  //figure out steepest grade later
                //this ternary causes the object to "stick" when it is grounded
                Vector2 totalGravityForce = isGrounded ? gravityForce * 3 : gravityForce;
                rb.AddForce(totalGravityForce);

                //rb.velocity = Vector2.ClampMagnitude(rb.velocity, terminalVelocity); //terminal velocity
            }

            if (orientToGravity)
                calculateRotation();

            rb.AddForce(forceLocal, ForceMode2D.Impulse);
            forceLocal = Vector2.zero;
        }
    }

    public virtual void triggerLogic(Collider2D trigger) { /*currently no base logic for triggers*/}

    protected virtual void calculateGravity() 
    {
        if (gravityOverride != Vector2.zero)
        {
            gravityDirection = gravityOverride.normalized;
            gravityForce = gravityOverride;
        }
        else
        {
            //Calculate gravitational force towards the planet
            gravityDirection.x = closestField.x - transform.position.x;
            gravityDirection.y = closestField.y - transform.position.y;
            gravityDirection = gravityDirection.normalized;
            gravityForce = gravityDirection.normalized * closestField.fieldStrength;
        }
    }

    private IEnumerator findClosestField() 
    {
        do 
        {
            selfPoint.x = transform.position.x;
            selfPoint.y = transform.position.y;
            selfPoint.fieldSize = 0;

            closestField = GravityPointVectorAssistant.calulateClosestField(ref selfPoint);

            if (rb == null)
                break;

            yield return new WaitForSeconds(0.1f);
            //the below yield needs to be updated for sitatuions when a new gravity objected is added during gameplay
            //yield return new WaitUntil(() => rb.velocity != Vector2.zero); //commented out temporarly for gravity grenade testing
        }
        while (true);

    }

    protected virtual void calculateRotation()
    {
            float rotationSmoothTime = 0.05f; // Adjust for more/less smoothness
            float rotationVelocity = 0f;
            float targetAngle = Mathf.Atan2(gravityDirection.y, gravityDirection.x) * Mathf.Rad2Deg + 90f;
            float smoothedAngle = Mathf.SmoothDampAngle(transform.eulerAngles.z, targetAngle, ref rotationVelocity, rotationSmoothTime);

            transform.rotation = Quaternion.Euler(0f, 0f, smoothedAngle); //this should be done in update if you want to be consistant with all the other update
            //the rotation transform must be modified here directly since the class is virtual. bullet overrides this for its own

    }

    private bool IsGrounded()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, gravityDirection, heightObject/2+.5f, layerMaskPlatforms);//the .5 is to allow for a bit of wiggle room
        bool ground = hit.collider != null;
        if (!ground)
        {
            groundAngle = 0f;
            groundStopWatch.start(); //groundstop watch checks if the timer is already running
        }

        else
        {
            groundStopWatch.reset();
            Vector2 groundNormal = hit.normal;
            groundAngle = Vector2.Angle(gravityDirection, groundNormal);
        }
        return ground;
    }


    private float getHeight()
    {
        collider = GetComponent<Collider2D>();

        if (collider is CircleCollider2D circle)
        {
            return collider.bounds.extents.y; // Diameter = 2 * radius
        }
        else if (collider is BoxCollider2D box)
        {
            return box.size.y * Mathf.Abs(box.transform.lossyScale.y); // Adjust for scale
        }
        else if (collider is PolygonCollider2D poly)
        {
            float minY = float.MaxValue;
            float maxY = float.MinValue;

            foreach (Vector2 point in poly.points)
            {
                float worldY = poly.transform.TransformPoint(point).y;
                minY = Mathf.Min(minY, worldY);
                maxY = Mathf.Max(maxY, worldY);
            }

            return maxY - minY;
        }

        UnityEngine.Debug.LogError("No attached collider");
        return 0f;
    }


    public void setGravityOverride(Vector2 newGravity)
    {
        gravityOverride = newGravity;
    }

    public Collider2D getCollider()
    {
        return collider;
    }

    public Rigidbody2D getRigidbody()
    {
        return rb;
    }

    public Vector2 getravityDirection()
    {
        return gravityDirection;
    }

}
