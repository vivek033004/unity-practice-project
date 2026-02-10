using UnityEngine;
using System.Collections.Generic;


public class flyingEye : MonoBehaviour
{
    public float flightSpeed = 2f;
    public DetectionZone biteDetectionZone;
    public float waypointReachedDistance =0.1f;
    public Collider2D  deathCollider;
    public List<Transform> waypoints; 
    Animator animator;
    Damageable damageable;
    Rigidbody2D rb;
    Transform nextWaypoint;
    int waypointNum = 0;
       public bool _hasTarget = false;

    public bool HasTarget
    {
        get
        {
           return _hasTarget; 
        }
        private set
        {
            _hasTarget =value;
            animator.SetBool(AnimationString.hasTarget,value);
        }
    }
     public bool CanMove{

        get{
            return animator.GetBool(AnimationString.canMove);
        }
    }
    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        damageable =GetComponent<Damageable>();
    }

    private void Start()
    {
        nextWaypoint = waypoints[waypointNum];
    }
      private void OnEnable()
    {
        damageable.damgeableDeath.AddListener(OnDeath);
    }
       void Update()
    {
        HasTarget = biteDetectionZone.detectedColliders.Count >0;
    }
    private void FixedUpdate()
    {
        if (damageable.IsAlive)
        {
            if (CanMove)
            {
                Flight();
            }
            else
            {
                rb.linearVelocity = Vector3.zero;
            }
            
        }
       
    }
    private void Flight()
    {
        Vector2 directionToWaypoint =(nextWaypoint.position - transform.position).normalized;
        float distance = Vector2.Distance(nextWaypoint.position,transform.position);
        rb.linearVelocity = directionToWaypoint * flightSpeed;
        UpdateDirection();
         
         if (distance <= waypointReachedDistance)
         {
            waypointNum++;
            if (waypointNum >= waypoints.Count)
            {
                waypointNum=0;
            }
            nextWaypoint = waypoints[waypointNum];
         }
    }
    private void UpdateDirection()
    {
        Vector3 locScale = transform.localScale;
        if (transform.localScale.x > 0)
        {
            if (rb.linearVelocity.x <0)
            {
                transform.localScale =new Vector3(-1 * locScale.x,locScale.y,locScale.z);
            }
        }
        else
        {
            if (rb.linearVelocity.x >0)
            {
                transform.localScale =new Vector3(-1 * locScale.x,locScale.y,locScale.z);
            }
        }
    }
   public void OnDeath()
    {
         rb.gravityScale =2f;
            rb.linearVelocity = new Vector2(0,rb.linearVelocity.y);
            deathCollider.enabled =true;
    }
}
