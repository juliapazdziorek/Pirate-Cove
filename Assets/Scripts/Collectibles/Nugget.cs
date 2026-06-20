
using UnityEngine;
using EventSystems;
using UnityEngine.SceneManagement;

public class Nugget : MonoBehaviour
{
    public GameObject collectEffectPrefab;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GameEventSystem.NuggetCollected();
            if (collectEffectPrefab != null)
            {
                Instantiate(
                    collectEffectPrefab,
                    transform.position,
                    Quaternion.identity
                );
            }
            Destroy(gameObject);
        }
    }
}