using System;
using System.Collections;
using DefaultNamespace;
using EventSystems;
using PlayerConfigNamespace;
using UnityEngine;
public class PlayerHealth : Health
{
    [SerializeField] public PlayerConfig settings;
    private BasicPlayerMovement movement;

    Vector3 SpawnPoint;
    public Vector2 knockbackForce = new Vector2(6f, 10f);
    private Rigidbody2D _rb;
    public bool canBeDamaged = true;
    public float knockbackTime = 0.2f;
    public bool TookDamage = false;
    private Coroutine damageCooldown;
    public void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        movement = GetComponent<BasicPlayerMovement>();
    }
    public void OnEnable()
    {
        GameEventSystem.OnSaveGame += SaveGame;
        GameEventSystem.OnLoadGame += LoadGame;
        GameEventSystem.OnHealthPotionUsed += HealthPotionUsed;
    }
    public void OnDisable()
    {
        GameEventSystem.OnHealthPotionUsed -= HealthPotionUsed;
    }
    private void HealthPotionUsed()
    {
        StartCoroutine(Heal());
    }

    private void LoadGame(SaveData data)
    {
        currentHealth = data.health;
        GameEventSystem.UpdateHealth((float)currentHealth / (float)maxHealth);
    }

    private void SaveGame(SaveData data)
    {
        data.health = currentHealth;
    }

    private void Start()
    {
        maxHealth = settings.maxHealth;
        currentHealth = maxHealth;
        GameEventSystem.UpdateHealth(currentHealth / maxHealth);
    }

    protected override void Die()
    {
        Respawn();
    }

    public override void TakeDamage(int damage)
    {
        if (damageCooldown != null) return;
        currentHealth -= damage;
        GameEventSystem.UpdateHealth((float)currentHealth / (float)maxHealth);
        if (currentHealth <= 0)
        {
            if (!dead)
            {
                _rb.bodyType = RigidbodyType2D.Static;
                dead = true;
                animator.SetTrigger("PlayerDeath");

            }
        }
        else
        {
            if (!dead)
            {
                GetComponent<Animator>().SetTrigger("TookDamage");
                canBeDamaged = false;
                damageCooldown = StartCoroutine(DamageCooldownCoroutine());
            }
        }
    }
    public void AnimationEvent_FinishDeath()
    {
        Respawn();
    }
    private void WaterDeath()
    {
        _rb.bodyType = RigidbodyType2D.Static;
        dead = true;
    }
    public void Respawn()
    {
        this.transform.position = SpawnPoint;
        currentHealth = maxHealth;
        _rb.bodyType = RigidbodyType2D.Dynamic;
        this.GetComponent<Rigidbody2D>().velocity = new Vector2(0, 0);
        movement.IsKnockedback = false;
        dead = false;
        GameEventSystem.UpdateHealth((float)currentHealth / (float)maxHealth);
        animator.ResetTrigger("TookDamage");
        animator.ResetTrigger("PlayerDeath");
        animator.ResetTrigger("TookDamage");
        animator.Play("Player idle sword", 0);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "CheckPoint")
        {
            SpawnPoint = collision.gameObject.transform.position;
        }
        else if (collision.tag == "Death")
        {
            WaterDeath();
            animator.SetTrigger("WaterDeath");
        }
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            TakeKnockback(collision.collider, knockbackForce);
        }
    }

    private IEnumerator DamageCooldownCoroutine()
    {
        Debug.Log("Iframe");
        yield return new WaitForSeconds(settings.damageCooldown);
        canBeDamaged = true;
        Debug.Log("No Iframe");
    }

    public void TakeKnockback(Collider2D damageDealer, Vector2 knockbackForce)
    {
        _rb.velocity = new Vector2(0, 0);
        Vector3 direction = -(damageDealer.transform.position - this.transform.position).normalized;
        StartCoroutine(KnockbackCoroutine(direction));
    }

    IEnumerator KnockbackCoroutine(Vector3 direction)
    {
        movement.CurrentSpeed = 0f;
        movement.IsKnockedback = true;
        Vector3 force = direction * knockbackForce;
        _rb.AddForce(force, ForceMode2D.Impulse);

        yield return new WaitForSeconds(knockbackTime);
        movement.IsKnockedback = false;
        damageCooldown = null;
    }
    IEnumerator Heal()
    {
        yield return new WaitForSeconds(0.01f);
        Debug.Log("healed");
        GameEventSystem.UpdateHealth((float)currentHealth / (float)maxHealth);
    }
}
