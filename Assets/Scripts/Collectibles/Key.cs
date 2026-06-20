
using UnityEngine;
using KeyConfigNamespace;
using EventSystems;
using System.Data.Common;
using UnityEngine.SceneManagement;

public class Key : MonoBehaviour
{
    public KeyConfig settings;
    public string level;
    public GameObject collectEffectPrefab;
    void Awake()
    {
        level = settings.level;
        int lvl = 0;
        switch (level)
        {
            case "Level1": lvl = 1; break;
            case "Level2": lvl = 2; break;
            case "Level3": lvl = 3; break;
            case "Level4": lvl = 0; break;
        }
        if (GameController.Instance.SavedKeys[lvl] == 1)
        {
            Destroy(gameObject);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GameEventSystem.KeyCollected(level);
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
