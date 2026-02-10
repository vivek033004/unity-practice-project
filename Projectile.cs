using UnityEngine;

public class Projectile : MonoBehaviour
{
    public int damage = 10;
    public Vector2 moveSpeed = new Vector2(3f,0);
    public Vector2 knocback = new Vector2(0,0);
    Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
       void Start()
    {
        rb.linearVelocity = new Vector2(moveSpeed.x *transform.localScale.x,moveSpeed.y); 
    }

   private void OnTriggerEnter2D(Collider2D collision )
    {
         Damageable damageable = collision.GetComponent<Damageable>();
        if (damageable!=null)
        {
            Vector2 deliveredKnocback =transform.localScale.x > 0 ? knocback :new Vector2(-knocback.x,knocback.y);
            bool gotHit = damageable.Hit(damage,deliveredKnocback);

            if(gotHit)
            
            Debug.Log(collision.name+"hit for"+damage);
            Destroy(gameObject);
        }
    }
    
}
