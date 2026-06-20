using System;
using System.Collections;
using DefaultNamespace;
using EnemyConfigNamespace;
using UnityEngine;

public class EnemyPatrolling : MonoBehaviour
{
    public EnemyConfig settings;
    public Rigidbody2D _rb;
    public Collider2D PlayerCollider;
    public Transform PointA;
    public Transform PointB;
    public Transform _currentPoint; // used for patrol
    private Transform _player;
    public Vector3 _targetPosition; // used for random movement
    public float AttackDuration;
    public bool IsAttacking = false;
    public bool WindUp = false;
    public bool waiting = false;
    public bool damaged = false;
    public bool dead = false;
    public bool playerInArea;
    public bool moveRandomly;
    public bool movingRight;
    public bool charging;
    public bool attacking;
    [SerializeField] private int damage;
    [SerializeField] private float speed;
    [SerializeField] private float attackRange;
    [SerializeField] private string detectionTag;
    void Start()
    {
        movingRight = true;
        speed = settings.speed;
        attackRange = settings.attackRange;
        AttackDuration = settings.attackDuration;
        damage = settings.damage;
        detectionTag = settings.detectionTag;
        moveRandomly = settings.moveRandomly;
        _rb = GetComponent<Rigidbody2D>();
        if (PointA == null || PointB == null)
        {
            Debug.LogError("EnemyPatrolling: PointA or PointB not assigned!");
            enabled = false;
            return;
        }
        if (moveRandomly)
        {
            SetRandomTarget();
        }
        else
        {
            _currentPoint = PointB;
        }
    }
    void Update()
    {
        if (GetComponent<EnemyHealth>().dead == true)
        {
            dead = true;
        }
        if (PlayerCollider != null)
        {
            PlayerCombat playerCombat = PlayerCollider.gameObject.GetComponent<PlayerCombat>();
            if (playerCombat.Hidden)
            {
                StopAllCoroutines();
                ResetState();
                if (moveRandomly)
                {
                    SetRandomTarget();
                }
                else
                {
                    _currentPoint = (_currentPoint == PointA) ? PointB : PointA;
                }
            }

        }
    }
    void FixedUpdate()
    {
        // checks to ensure no movement occurs during death and attacking
        if (dead) return;
        if (IsAttacking) return;
        Vector3 moveTarget;
        float step = speed * Time.fixedDeltaTime;
        if (playerInArea)
        {
            _currentPoint = _player.transform;
            moveTarget = new Vector3(_currentPoint.position.x, transform.position.y, transform.position.z);
            if (PlayerCollider == null)
            {
                return;
            }
            if (Math.Abs(PlayerCollider.transform.position.x - transform.position.x) < attackRange && Math.Abs(PlayerCollider.transform.position.y - transform.position.y) < 1)
            {
                float dif = PlayerCollider.transform.position.x - transform.position.x;
                HandleAttack(dif);
                movingRight = dif < 0 ? true : false;

            }
            transform.position = Vector3.MoveTowards(transform.position, moveTarget, step);
        }
        else
        {
            if (waiting) return;
            if (moveRandomly)
            {
                moveTarget = new Vector3(_targetPosition.x, transform.position.y, transform.position.z);
                movingRight = _targetPosition.x - transform.position.x < 0 ? true : false;
            }
            else
                moveTarget = new Vector3(_currentPoint.position.x, transform.position.y, transform.position.z);


            transform.position = Vector3.MoveTowards(transform.position, moveTarget, step);
            // Check if reached target
            if (Mathf.Abs(transform.position.x - moveTarget.x) < 0.5f)
            {
                if (moveRandomly)
                    StartCoroutine(WaitAndMoveRandom());
                else
                {
                    _currentPoint = _currentPoint == PointB ? PointA : PointB;
                    if (_currentPoint == PointB)
                    {
                        movingRight = true;
                    }
                    else
                    {
                        movingRight = false;
                    }
                }
            }
        }
    }
    public void LateUpdate()
    {
        FlipSprite();

    }
    public virtual void FlipSprite()
    {
        if (movingRight)
        {
            transform.localScale = new Vector3(Math.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        else
        {
            transform.localScale = new Vector3(-Math.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
    }

    public void SetRandomTarget()
    {
        float randomX = UnityEngine.Random.Range(PointA.position.x, PointB.position.x);
        _targetPosition = new Vector3(randomX, transform.position.y, transform.position.z);
        if (randomX < transform.position.x)
        {
            movingRight = false;
        }
        else
        {
            movingRight = true;
        }
    }

    private IEnumerator WaitAndMoveRandom()
    {
        if (dead) yield break;
        waiting = true;
        yield return new WaitForSeconds(1f); // wait at target
        if (!dead) SetRandomTarget();
        waiting = false;
    }

    private void OnDrawGizmos()
    {
        if (PointA != null && PointB != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(PointA.position, 0.5f);
            Gizmos.DrawWireSphere(PointB.position, 0.5f);
            Gizmos.DrawLine(PointA.position, PointB.position);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            if (!dead)
            {
                Health targetHealth = collision.gameObject.GetComponent<Health>();
                if (targetHealth != null)
                {
                    targetHealth.TakeDamage(damage);
                }
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(detectionTag))
        {
            PlayerCombat playerCombat = collision.gameObject.GetComponent<PlayerCombat>();
            if (playerCombat != null && !playerCombat.Hidden)
            {
                PlayerCollider = collision;
                playerInArea = true;
                _player = collision.gameObject.transform;
            }
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag(detectionTag))
        {
            playerInArea = false;
            _player = null;
        }

    }
    protected virtual void StartAttacking(float direction) { }
    protected virtual IEnumerator AttackCooldown(float direction) { yield return new WaitForSeconds(0); }
    protected virtual IEnumerator StartCharging() { yield return new WaitForSeconds(0); }
    protected virtual void HandleAttack(float dif) { }
    protected virtual void ResetState()
    {
        StopAllCoroutines();
        IsAttacking = false;
        waiting = false;
        charging = false;
        PlayerCollider = null;
        playerInArea = false;
        _player = null;
        _currentPoint = null;
        Animator animator = GetComponent<Animator>();
        animator.SetTrigger("Lost Vision");
    }
}