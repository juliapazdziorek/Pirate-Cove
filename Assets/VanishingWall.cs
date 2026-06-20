using EventSystems;
using UnityEngine;

public class VanishingWall : MonoBehaviour
{
    // Start is called before the first frame update
    void Awake()
    {
        GameEventSystem.OnMapCollected += Vanish;
    }
    void OnDisable()
    {
        GameEventSystem.OnMapCollected -= Vanish;
    }

    private void Vanish(string obj)
    {
        Destroy(gameObject);
    }
}
