
using UnityEngine;
using EventSystems;
using CoinConfigNamespace;

public class Coin : MonoBehaviour
{
    private string id;
    private string level;
    public CoinConfig settings;
    public GameObject collectEffectPrefab;
    bool collected;
    void Awake()
    {
        level = settings.level;
        id = $"{level}_{name.Replace(" ", "_")}";
        if (GameController.Instance.SavedCoins.Contains(id))
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log(id);
            GameEventSystem.CoinCollected(id);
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

