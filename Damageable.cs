using UnityEngine;
using UnityEngine.Events;

public class Damageable : MonoBehaviour
{
    public UnityEvent<int, Vector2>DamageableHit;
    public UnityEvent damgeableDeath;
    public UnityEvent<int,int> healthChanged;  
     Animator animator;
   [SerializeField]
   private int _maxHealth = 100;
   public int MaxHealth
    {
        get
        {
            return _maxHealth;
        }
        set
        {
            _maxHealth =value;
        }
    }
    [SerializeField]
    private int _health =100;
    public int Health
    {
        get
        {
            return _health;
        }
        set
        {
            _health =value;
            healthChanged?.Invoke(_health,MaxHealth);
            if (_health<=0)
            {
                IsAlive =false;
            }
        }
    }
    [SerializeField]
    private bool _isAlive =true;
    [SerializeField]
    private bool isInvincible =false;
   
    private float timeSinceHit=0;
    public float invincibilityTimer=0.25f;

    public bool IsAlive
    {
        get
        {
            return _isAlive;
        }
        private set
        {
            _isAlive =value;
            animator.SetBool(AnimationString.isAlive,value);
            Debug.Log("IsAlive set" +value);
            if (value == false)
            {
                damgeableDeath.Invoke();
            }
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
    private void Awake()
    {
        animator= GetComponent<Animator>();

    }
    public void Update()
    {
        if (isInvincible)
        {
            if (timeSinceHit > invincibilityTimer)
            {
                isInvincible = false;
                timeSinceHit=0;
            }
            timeSinceHit += Time.deltaTime;
        }
       
    }
    public bool Hit(int damage,Vector2 knockback)
    {
        if (IsAlive && !isInvincible)
        {
            Health -=damage;
            isInvincible =true;
            animator.SetTrigger(AnimationString.hitTrigger);
            LockVelocity =true;
            DamageableHit?.Invoke(damage ,knockback);
            CharacterEvents.characterDamaged.Invoke(gameObject , damage);
            return true;

        }
        return false;
    }
    public bool Heal(int healthRestore)
    {
        if (IsAlive && Health < MaxHealth)
        {
            int maxHeal = Mathf.Max(MaxHealth - Health ,0);
            int actualHeal =Mathf.Min(maxHeal ,healthRestore);
            Health += actualHeal;
            CharacterEvents.characterHealed(gameObject, actualHeal);
            return true;
        }
        return false;
    }
}
