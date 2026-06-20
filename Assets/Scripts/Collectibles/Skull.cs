
using UnityEngine;
using EventSystems;
using UnityEngine.SceneManagement;
using SkullConfigNamespace;

public class Skull : MonoBehaviour
{
    public string level;
    public GameObject collectEffectPrefab;
    public SkullConfig settings;
    public void Awake()
    {
        level = settings.level;
        Debug.Log(level);
        int lvl = 0;
        switch (level)
        {
            case "Level1Scene": lvl = 0; break;
            case "Level2Scene": lvl = 1; break;
            case "Level3Scene": lvl = 2; break;
        }
        if (GameController.Instance.SavedSkulls[lvl] == 1)
        {
            Destroy(gameObject);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GameEventSystem.SkullCollected(level);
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
