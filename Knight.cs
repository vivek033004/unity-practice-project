using UnityEngine;
[RequireComponent(typeof(Rigidbody2D),typeof(TouchingDirection),typeof(Damageable))]

public class Knight : MonoBehaviour
{
    public float walkAcceleration = 3f;
    public float maxSpeed = 3f;
    public float walkStopRate=0.05f;
    public DetectionZone attackZone;
    public DetectionZone cliffDetectionZone;

    Damageable damageable;
    Rigidbody2D rb;
    TouchingDirection touchingDirection;
    Animator animator;

    public enum WalkablDirection{ Right ,Left}
    private WalkablDirection _walkDirection;
    private Vector2 walkDirectionVector =Vector2.right;
    public WalkablDirection WalkDirection
    {
        get{return _walkDirection;}
        set{
            if (_walkDirection!= value)
            {
               gameObject.transform.localScale = new Vector2(gameObject.transform.localScale.x *-1,gameObject.transform.localScale.y) ;
               if (value == WalkablDirection.Right)
               {
                walkDirectionVector = Vector2.right;
               }
               else if (value ==WalkablDirection.Left)
                {
                    walkDirectionVector = Vector2.left;
                }
            }
            
            _walkDirection = value;} 
    }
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
     public float AttackCooldown
    {
        get
        {
           return animator.GetFloat(AnimationString.attackCooldown);
        }
        private set
        {
           
            animator.SetFloat(AnimationString.attackCooldown,Mathf.Max(value,0));
        }
    }
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        touchingDirection = GetComponent<TouchingDirection>();
        animator = GetComponent<Animator>();
        damageable =GetComponent<Damageable>();
    }
        private void FixedUpdate()
    {
        if(touchingDirection.IsGrounded && touchingDirection.IsOnWall )
        {
            FlipDirection();
        }
        if (!damageable.LockVelocity)
        {
            if (CanMove && touchingDirection.IsGrounded)
            {
                rb.linearVelocity = new Vector2(
                    Mathf.Clamp(rb.linearVelocity.x + (walkAcceleration * walkDirectionVector.x * Time.fixedDeltaTime), -maxSpeed, maxSpeed),
                    rb.linearVelocity.y);
            }
            else
            {
                rb.linearVelocity = new Vector2(Mathf.Lerp(rb.linearVelocity.x, 0, walkStopRate), rb.linearVelocity.y);
            }
        }
        
    }
      void Update()
    {
        // Check for valid colliders in the attack zone
        // DetectionZone.Update() handles null cleanup, so we can safely check count
        if (attackZone != null && attackZone.detectedColliders != null)
        {
            HasTarget = attackZone.detectedColliders.Count > 0;
        }
        else
        {
            HasTarget = false;
        }
        
        if(AttackCooldown > 0){
            AttackCooldown -= Time.deltaTime;
        }
    }


    private void FlipDirection()
    {
        if (WalkDirection == WalkablDirection.Right)
        {
            WalkDirection = WalkablDirection.Left;
        }
        else if (WalkDirection ==WalkablDirection.Left)
        {
            WalkDirection = WalkablDirection.Right;
        }
        else
        {
            Debug.LogError("Current walkabl direction is not set to legal values of right or left");
        }
    }
   public void OnHit(int damage,Vector2 knockback)
    {
       
        rb.linearVelocity = new Vector2(knockback.x ,rb.linearVelocity.y + knockback.y);

    }
public void OnCliffDetected()
    {
        if (touchingDirection.IsGrounded)
        {
            FlipDirection();
        }
    }
         
}
