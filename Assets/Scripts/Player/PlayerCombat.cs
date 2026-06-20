using System.Collections;
using DefaultNamespace;
using PlayerConfigNamespace;
using UnityEngine;

enum direction
{
    left, right, top, down
}

public class PlayerCombat : MonoBehaviour
{
    [SerializeField] private float attackRange = 0.8f;
    [SerializeField] public int attackDamage = 20;
    [SerializeField] private LayerMask attackableLayer;

    public bool isFacingRight = true;

    [SerializeField] private int yDirection;
    [SerializeField] private float attackCooldown;

    public PlayerConfig settings;
    public bool Hidden = false;

    private bool coolingDown = false;
    public bool IsAttacking;

    private Vector2 lastAttackDir = Vector2.right;
    private direction attackDirection;
    private Rigidbody2D _rb;

    [Header("Attack Effect")]
    [SerializeField] private GameObject attackEffectPrefab;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        attackRange = settings.attackRange;
        attackDamage = settings.attackDamage;
        attackCooldown = settings.attackCooldown;
    }

    void Update()
    {
        isFacingRight = Input.GetAxisRaw("Horizontal") > 0;

        if (GameController.Instance.hasSword)
        {
            if (Input.GetButtonDown("Attack") && !coolingDown)
            {
                Vector2 attackDir = GetAttackDirection();
                if (attackDir == Vector2.zero)
                    return;

                if (attackDir == Vector2.right) isFacingRight = true;
                else if (attackDir == Vector2.left) isFacingRight = false;

                IsAttacking = true;
                lastAttackDir = attackDir;

                Attack(attackDir);
                StartCoroutine(AttackAnimationReset());
            }
        }
    }

    void Attack(Vector2 attackDir)
    {
        Vector2 attackPos = (Vector2)transform.position + attackDir * attackRange;
        Vector3 spawnPos = new Vector3(0, 0, 0);
        Quaternion rotation = Quaternion.identity;
        float variable = _rb.transform.localScale.x > 0 ? 1 : -1;

        if (attackEffectPrefab != null)
        {
            switch (attackDirection)
            {
                case direction.top:
                    spawnPos += new Vector3(_rb.position.x, _rb.position.y + attackRange, 0);
                    rotation = variable > 0 ? Quaternion.Euler(0, 0, 90) : Quaternion.Euler(0, 0, -90);
                    break;

                case direction.left:
                    spawnPos += new Vector3((_rb.position.x - attackRange), _rb.position.y, 0);
                    rotation = variable > 0 ? Quaternion.Euler(0, 180, 0) : Quaternion.Euler(0, 0, 0);
                    break;

                case direction.right:
                    spawnPos += new Vector3((_rb.position.x + attackRange), _rb.position.y, 0);
                    rotation = variable > 0 ? Quaternion.Euler(0, 0, 0) : Quaternion.Euler(0, 180, 0);
                    break;

                case direction.down:
                    spawnPos += new Vector3(_rb.position.x, _rb.position.y - attackRange, 0);
                    rotation = variable > 0 ? Quaternion.Euler(0, 0, -90) : Quaternion.Euler(0, 0, 90);
                    break;
            }

            GameObject effect = Instantiate(attackEffectPrefab, spawnPos, rotation, transform);
        }
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPos, attackRange, attackableLayer);
        foreach (Collider2D hit in hits)
        {
            if (hit.isTrigger) continue;

            Health hp = hit.GetComponent<Health>();
            if (hp != null)
                hp.TakeDamage(attackDamage);
        }

        StartCoroutine(HandleAttackCooldown());
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Vector2 attackOriginPos = (Vector2)transform.position + lastAttackDir * attackRange;
        Gizmos.DrawWireSphere(attackOriginPos, attackRange);
    }

    private IEnumerator HandleAttackCooldown()
    {
        coolingDown = true;
        yield return new WaitForSeconds(attackCooldown);
        coolingDown = false;
    }

    private IEnumerator AttackAnimationReset()
    {
        yield return new WaitForSeconds(0.4f);
        IsAttacking = false;
    }

    Vector2 GetAttackDirection()
    {
        Vector2 dir = Vector2.zero;

        if (Input.GetKey(KeyCode.UpArrow))
        {
            attackDirection = direction.top;
            dir += Vector2.up;
        }
        else if (Input.GetKey(KeyCode.DownArrow))
        {
            if (!gameObject.GetComponent<BasicPlayerMovement>().isGrounded)
            {
                dir += Vector2.down;
                attackDirection = direction.down;
            }
        }
        else if (Input.GetKey(KeyCode.LeftArrow))
        {
            dir += Vector2.left;
            attackDirection = direction.left;
        }
        else if (Input.GetKey(KeyCode.RightArrow))
        {
            dir += Vector2.right;
            attackDirection = direction.right;
        }
        lastAttackDir = dir;
        return dir.normalized;
    }
}
