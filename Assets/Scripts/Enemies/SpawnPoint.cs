using System.Collections;
using UnityEngine;
using EnemyConfigNamespace;

public class SpawnPoint : MonoBehaviour
{
    [SerializeField] private GameObject _projectilePrefab;
    [SerializeField] private float _cooldown;
    [SerializeField] protected Transform _shootPoint;
    public EnemyConfig settings;
    private string detectionTag = "Player";
    private Coroutine spawnCoroutine;
    public Projectile projectile;
    private float lastShotTime;
    public bool dead = false;

    void Awake()
    {
        _cooldown = settings._cooldown;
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
        yield return new WaitForSeconds(0.4f);
        while (true)
        {
            if (collision == null)
            {
                spawnCoroutine = null;
                break;
            }
            if (dead)
            {
                spawnCoroutine = null;
                break;
            }
            RotateBarrel(collision);
            if (collision.GetComponent<PlayerCombat>() != null && !collision.GetComponent<PlayerCombat>().Hidden)
            {
                if (Time.time - lastShotTime >= _cooldown)
                {
                    GameObject projectileMove = Instantiate(_projectilePrefab, _shootPoint.position, _shootPoint.rotation);
                    projectile = projectileMove.GetComponent<Projectile>();
                    if (projectile != null)
                    {
                        CustomInitialize(collision);
                    }
                    lastShotTime = Time.time;


                    continue;
                }
            }
            yield return null;
        }
    }

    //Function for calculating the projectile trajectory.
    protected virtual void CustomInitialize(Collider2D collision) { }

    //Function to rotate barrel towards a player.
    protected virtual void RotateBarrel(Collider2D collision) { }


}