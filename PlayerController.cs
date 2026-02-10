using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;


[RequireComponent(typeof(Rigidbody2D),typeof(TouchingDirection),typeof(Damageable))]
public class PlayerController : MonoBehaviour
{
    public float walkSpeed = 5f; 
    
    public float  jumpImpulse =10f;
    public float  airWalkSpeed= 3f;
    Damageable damageable;
    ProjectileLauncher projectileLauncher;

    TouchingDirection touchingDirection;
    [SerializeField] float runMultiplier = 1.8f;
    [Tooltip("Seconds into the bow animation when the arrow fires. Tune to match the release frame.")]
    [SerializeField] float arrowFireDelaySeconds = 0.4f;
    Vector2 moveInput;
    [SerializeField] private bool _isMoving = false;
    public bool IsMoving
    {
        get => _isMoving;
        private set
        {
            _isMoving = value;
            if (animator != null) animator.SetBool(AnimationString.isMoving, value);
        }
    }

    [SerializeField] private bool _isRunning = false;
    public bool IsRunning
    {
        get => _isRunning;
        private set
        {
            _isRunning = value;
            if (animator != null) animator.SetBool(AnimationString.isRunning, value);
        }
    }
    public bool _isFacingRight = true;
    public bool IsFacingRight
    {
        get
        {
            return _isFacingRight;
        } private set
        {
            if (_isFacingRight != value)
            {
                // Flip by negating X scale, preserving Y and Z
                Vector3 scale = transform.localScale;
                scale.x *= -1;
                transform.localScale = scale;
            }
            _isFacingRight = value;
        }
    }
    Rigidbody2D rb;
    Animator animator;
    PlayerInput playerInput;
    InputAction moveAction;
    InputAction runAction;
    
    private void Awake()
    {
       rb = GetComponent<Rigidbody2D>();
       playerInput = GetComponent<PlayerInput>();
       animator =GetComponent<Animator>();
       touchingDirection = GetComponent<TouchingDirection>();
       damageable = GetComponent<Damageable>();
       projectileLauncher = GetComponent<ProjectileLauncher>();
    }
    
    void Start()
    {
        // Initialize facing direction based on current scale
        _isFacingRight = transform.localScale.x > 0;
        
        // Ensure Rigidbody2D is set to Dynamic
        if (rb.bodyType != RigidbodyType2D.Dynamic)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
        }
        
        // Ensure no constraints on X movement (only freeze rotation)
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        
        // Wake up the Rigidbody2D to ensure it responds to movement
        if (rb.IsSleeping())
        {
            rb.WakeUp();
        }
        
        // Get the Move and Run actions directly
        if (playerInput != null && playerInput.actions != null)
        {
            // Enable the entire actions asset first
            if (!playerInput.actions.enabled)
            {
                playerInput.actions.Enable();
            }
            
            // Ensure the Player action map is enabled
            var playerActionMap = playerInput.actions.FindActionMap("Player");
            if (playerActionMap != null && !playerActionMap.enabled)
            {
                playerActionMap.Enable();
            }
            
            if (playerInput.currentActionMap == null || playerInput.currentActionMap.name != "Player")
            {
                playerInput.SwitchCurrentActionMap("Player");
            }
            
            moveAction = playerInput.actions["Player/Move"];
            if (moveAction != null)
            {
                moveAction.Enable();
            }

            runAction = playerInput.actions["Player/Run"];
            if (runAction != null)
            {
                runAction.Enable();
            }
        }
        else
        {
            // Input Actions asset not assigned - will use fallback input in Update()
            Debug.LogWarning("PlayerController: Input Actions asset not assigned. Using fallback keyboard input (A/D or Arrow keys).");
        }
    }

    void Update()
    {
        // Read input directly from the action
        if (moveAction != null && moveAction.enabled)
        {
            moveInput = moveAction.ReadValue<Vector2>();
        }
        else
        {
            // Fallback: Try reading from keyboard directly if InputAction fails
            float horizontalInput = 0f;
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            {
                horizontalInput = -1f;
            }
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            {
                horizontalInput = 1f;
            }
            moveInput = new Vector2(horizontalInput, 0f);
        }

        // Check run button (LeftShift) state each frame
        if (runAction != null)
        {
            IsRunning = runAction.IsPressed();
        }
        else
        {
            IsRunning = Input.GetKey(KeyCode.LeftShift);
        }

        // Update IsMoving based on horizontal movement only
        IsMoving = Mathf.Abs(moveInput.x) > 0.1f;
        
        // Update facing direction only if player is alive
        if (IsAlive)
        {
            SetFacingDirection(moveInput);
        }
    }
    public bool canMove
    {
        get
        {
            return animator.GetBool(AnimationString.canMove);
        }
        
    }
    public bool IsAlive
    {
        get
        {
            return animator.GetBool(AnimationString.isAlive);
        }
    }
public bool LockVelocity
    {
        get
        {
           return animator.GetBool(AnimationString.lockVelocity);
        }
        set
        {
            animator.SetBool(AnimationString.lockVelocity,value);
        }
       
    }
   private void FixedUpdate()
{
    if (rb == null)
        return;

    // Stop horizontal movement when movement is disabled
    if (!canMove)
    {
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        return; // <-- early exit, no movement code below runs
    }

    // Stop horizontal movement when velocity is locked
    if (damageable != null && damageable.LockVelocity)
    {
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        return; // <-- early exit, no movement code below runs
    }

    float speed = walkSpeed * (IsRunning ? runMultiplier : 1f);
    Vector2 currentVelocity = rb.linearVelocity;
    Vector2 targetVelocity = new Vector2(moveInput.x * speed, currentVelocity.y);

    if (touchingDirection != null && touchingDirection.IsOnWall)
    {
        targetVelocity.x = 0f;
    }

    rb.linearVelocity = targetVelocity;

    if (animator != null)
    {
        animator.SetFloat(AnimationString.yVelocity, rb.linearVelocity.y);
    }
}
   
    public void OnMove(InputAction.CallbackContext context)
    {
     
        // Keep this for Unity Events compatibility, but also read directly in Update
        if (context.performed || context.started)
        {
            moveInput = context.ReadValue<Vector2>();
           
        }
        else if (IsAlive)
        {
             moveInput = Vector2.zero;
             SetFacingDirection(moveInput);
        }
        else
        {
            IsMoving =false;
        }
        
    }
    
    private void SetFacingDirection(Vector2 moveInput)
    {
        // Don't change direction if player is dead
        if (!IsAlive)
        {
            return;
        }
        
        if (moveInput.x > 0 && !IsFacingRight)
        {
            IsFacingRight =true;
        }
        else if(moveInput.x < 0 && IsFacingRight)
        {
            IsFacingRight =false;
        }
    }
    private void OnDisable()
    {
        if (moveAction != null)
        {
            moveAction.Disable();
        }

        if (runAction != null)
        {
            runAction.Disable();
        }
    }


    public void OnRun(InputAction.CallbackContext context)
    {
        // Fallback if using Unity Events
        if (context.performed || context.started)
        {
            IsRunning = true;
        }
        else if (context.canceled)
        {
            IsRunning = false;
        }
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if(context.started && touchingDirection.IsGrounded && canMove)
        {
            animator.SetTrigger(AnimationString.jump);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x,jumpImpulse);
        }
    }
    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.started)
        {
         
            animator.SetTrigger(AnimationString.attack);
        }
    }
    public void OnRangedAttack(InputAction.CallbackContext context)
    {
        if (context.started && IsAlive)
        {
            animator.SetTrigger(AnimationString.rangedAttack);
            if (projectileLauncher != null)
                StartCoroutine(FireArrowAfterDelay());
        }
    }

    IEnumerator FireArrowAfterDelay()
    {
        yield return new WaitForSeconds(arrowFireDelaySeconds);
        if (projectileLauncher != null && IsAlive)
            projectileLauncher.FireProjectile();
    }
    public void OnHit(int damage,Vector2 knockback)
    {
        rb.linearVelocity = new Vector2(knockback.x ,rb.linearVelocity.y + knockback.y);

    }
}
