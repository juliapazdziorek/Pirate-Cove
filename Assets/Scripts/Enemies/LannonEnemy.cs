

using System.Collections;
using UnityEngine;
using EnemyConfigNamespace;
using UnityEngine.Serialization;

public class LannonEnemy : MonoBehaviour
{
    public EnemyConfig settings;
    public Transform barrel;
    public Transform leg;
    public Transform shootPoint;
    public GameObject projectilePrefab;
    
    private ProjectileLannon projectileLannon;
    private Animator barrelAnimator;
    private Animator legAnimator;
    private float cooldown;
    private string detectionTag;
    private Coroutine spawnCoroutine;
    private float lastShotTime;
    private SpriteRenderer spriteRenderer;
    private Collider2D lannonCollider;

    void Awake()
    {
        cooldown = settings._cooldown;
        detectionTag = settings.detectionTag;
        barrelAnimator = barrel.GetComponent<Animator>();
        legAnimator = leg.GetComponent<Animator>();
        spriteRenderer = barrel.GetComponent<SpriteRenderer>();
        barrel.GetComponent<SpriteRenderer>().sortingOrder = 2;
        leg.GetComponent<SpriteRenderer>().sortingOrder = 1;
    }

    //Function responsible for starting shooting coroutine.
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(detectionTag))
        {
            PlayerCombat playerCombat = collision.GetComponent<PlayerCombat>();
            if (playerCombat != null && !playerCombat.Hidden)
            {
                if (spawnCoroutine == null)
                {
                    spawnCoroutine = StartCoroutine(SpawnCoroutine(collision));
                }
            }
        }
    }

    //Function responsible for stoping shooting coroutine
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag(detectionTag)) 
            return;
        
        if (collision.CompareTag(detectionTag))
        {
            if (spawnCoroutine != null)
            {
                StopCoroutine(spawnCoroutine);
                spawnCoroutine = null;
            }
        } 
    }

    //Function responsible for shooting projectiles if player is not hiding.
    private IEnumerator SpawnCoroutine(Collider2D collision)
    {
        while (true)
        {
            if (collision == null)
            {
                spawnCoroutine = null;
                break;
            }
            
            RotateBarrel(collision);
            
            if (collision.GetComponent<PlayerCombat>() != null && !collision.GetComponent<PlayerCombat>().Hidden)
            {
                if (Time.time - lastShotTime >= cooldown)
                {
                    GameObject projectileMove = Instantiate(projectilePrefab, shootPoint.position, shootPoint.rotation);
                    projectileLannon = projectileMove.GetComponent<ProjectileLannon>();
                    
                    
                    Collider2D projectileCollider = projectileMove.GetComponent<Collider2D>();
                    if (lannonCollider != null && projectileCollider != null)
                    {
                        Physics2D.IgnoreCollision(projectileCollider, lannonCollider);
                    }
                    
                    if (projectileLannon != null)
                    {
                        CustomInitialize(collision);
                    }
                    
                    BarrelAnimation();
                    LegAnimation();
                    
                    lastShotTime = Time.time;
                    continue;
                }
            }
            
            yield return null;
        }
    }
    
    protected void CustomInitialize(Collider2D collision)
    {
        if (projectileLannon != null)
        {
            projectileLannon.Initialize(shootPoint, collision.transform.position);
        }
    }

    private void BarrelAnimation()
    {
        if (barrelAnimator != null)
        {
            barrelAnimator.SetTrigger("Shooting");
        }
    }

    private void LegAnimation()
    {
        if (leg != null)
        {
            legAnimator.SetTrigger("Shooting");
        }
    }

    //Function that rotates Lannon's barrel to face the player.
    protected void RotateBarrel(Collider2D collision)
    {
        if (barrel == null || collision == null) return;
        Vector3 direction = collision.transform.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        if (!barrel.GetComponent<SpriteRenderer>().flipX)
        {
            angle += 180f;
        }
        barrel.rotation = Quaternion.Euler(0, 0, angle);
    }
}
