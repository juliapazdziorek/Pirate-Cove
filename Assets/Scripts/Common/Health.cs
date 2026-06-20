using EventSystems;
using UnityEngine;

namespace DefaultNamespace
{
    public abstract class Health : MonoBehaviour
    {
        public int maxHealth;
        public int currentHealth;
        public Animator animator;
        public bool dead;
        public virtual void TakeDamage(int damage)
        {
            currentHealth -= damage;
            Debug.Log(currentHealth);
            if (currentHealth <= 0)
            {
                dead = true;
                Die();
            }
            if (animator != null && currentHealth > 0)
            {
                animator.SetTrigger("Damaged");
            }
        }

        protected abstract void Die();
    }
}