using UnityEngine;

[RequireComponent(typeof(EnemyHealth))]
public class DropLootOnDeath : MonoBehaviour
{
    public GameObject lootPrefab;
    public Transform spawnPoint;
    public Vector2 offset = new Vector2(0f, 0.2f);
    public float spread = 0.1f;

    [Tooltip("Jeśli true – drop nastąpi dopiero z Animation Eventu w klipie śmierci.")]
    public bool dropOnAnimationEvent = false;

    bool waitingForAnim;
    bool dropped;

    EnemyHealth health;

    void Awake()
    {
        health = GetComponent<EnemyHealth>();
    }

    

    // 🔴 TĘ metodę wywołuje Animation Event z klipu śmierci
    public void AnimationEvent_DropLoot()
    { 
        DropNow();
    }

    void DropNow()
    {
        if (dropped || lootPrefab == null) return;
        dropped = true;

        Vector3 basePos = (spawnPoint ? spawnPoint.position : transform.position) + (Vector3)offset;
        Vector3 pos = basePos + (Vector3)(Random.insideUnitCircle * spread);
        Instantiate(lootPrefab, pos, Quaternion.identity);
   
    }
}