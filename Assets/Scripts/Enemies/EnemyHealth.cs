using DefaultNamespace;
using EnemyConfigNamespace;
using UnityEngine;
public class EnemyHealth : Health
{
    public EnemyConfig settings;
    public event System.Action OnDied;
    private bool isDead;
    void Start()
    {
        currentHealth = settings.maxHealth;
    }
    protected override void Die()
    {
        if (isDead) return;
        isDead = true;
        OnDied?.Invoke();

        if (animator != null)
        {
            animator.SetBool("Dead", true);
        }
    }
}
