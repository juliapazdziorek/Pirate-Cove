using System.Collections;
using UnityEngine;

public class PlayerInteractables : MonoBehaviour
{
    private string bushTag = "Bush";
    PlayerCombat playerCombat;
    PlayerHealth playerHealth;
    public void Awake()
    {
        playerCombat = GetComponent<PlayerCombat>();
        playerHealth = GetComponent<PlayerHealth>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(bushTag))
        {
            playerCombat.Hidden = true;
            playerHealth.canBeDamaged = false;
            gameObject.layer = LayerMask.NameToLayer("Hidden");
            StartCoroutine(checkForBush());
        }
    }
    private IEnumerator checkForBush()
    {
        Collider2D[] results = new Collider2D[10];
        while (true)
        {
            ContactFilter2D filter = new ContactFilter2D();
            filter.useTriggers = true;
            filter.NoFilter();
            bool inBush = false;
            int count = Physics2D.OverlapCollider(gameObject.GetComponent<Collider2D>(), filter, results);

            for (int i = 0; i < count; i++)
            {
                Collider2D col = results[i];
                if (col.CompareTag(bushTag))
                {
                    inBush = true;
                }
            }
            if (!inBush)
            {
                playerCombat.Hidden = false;
                playerHealth.canBeDamaged = true;
                gameObject.layer = LayerMask.NameToLayer("Player");
            }

            yield return new WaitForSeconds(0.2f); // check 5x per second
        }
    }
}
