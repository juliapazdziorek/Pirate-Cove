using UnityEngine;
using ProjectileConfigNamespace;
using UnityEngine.Serialization;

public class Projectile : MonoBehaviour
{
    public ProjectileConfig settings;
    protected float Speed;
    protected int Damage;
    protected Rigidbody2D Rb;
    bool isTargeting;
    public LayerMask groundLayer;
    protected Animator _animator;
    private Vector2 boxSize;
    private float castDistance;
    protected bool IsExploding = false;

    private void Awake()
    {
        Rb = GetComponent<Rigidbody2D>();
        Speed = settings.speed;
        Damage = settings.damage;
        groundLayer = LayerMask.GetMask("Ground");
        _animator = GetComponent<Animator>();
        castDistance = settings.castDistance;
        boxSize = settings.boxSize;
    }

    public void Update()
    {
        checkGrounded();
    }

    //Function to detect if projectile hit a ground.
    public void checkGrounded()
    {
        Collider2D hit = Physics2D.OverlapBox(transform.position, boxSize, 0f, groundLayer);
        if (hit != null)
        {
            if (hit.isTrigger) return;
            AddAnimator(0f);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube((Vector2)transform.position + Vector2.down * castDistance / 2, boxSize);
    }

    //function to set projectile rotation, direction.
    public void projectileSettings(Vector3 direction)
    {
        Rb.velocity = direction * Speed;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
    }


    //Function to check if projectile hit the player.
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (IsExploding) return;
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth targetHealth = collision.gameObject.GetComponent<PlayerHealth>();
            if (targetHealth != null)
            {
                if (targetHealth.canBeDamaged)
                {
                    targetHealth.TakeDamage(Damage);
                    targetHealth.TakeKnockback(GetComponent<Collider2D>(), new Vector2(6, 10));
                    // Debug.Log("dostal projectilem: " + _damage);
                }
                AddAnimator(0.03f);
            }
        }
    }

    //Function to destroy projectile if it's not visible.
    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }

    //Function to add animations to projectile.
    protected virtual void AddAnimator(float slowingTime) { }
}
