using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class WaterSplashZone : MonoBehaviour
{
    public GameObject splashPrefab;
    public string playerTag = "Player";
    public float minVerticalSpeed = 0.5f;  // filtr: tylko przy realnym „wbiciu” w wodę
    public float cooldownPerObject = 0.15f;

    // prosta pamięć cooldownu per obiekt
    private readonly System.Collections.Generic.Dictionary<Transform,float> lastTime = new();

    void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag)) return;

        var rb = other.attachedRigidbody;
        if (rb && Mathf.Abs(rb.velocity.y) < minVerticalSpeed) return;

        // cooldown dla tego konkretnego obiektu (żeby nie spamować na granicy)
        if (lastTime.TryGetValue(other.transform, out var t) && Time.time - t < cooldownPerObject) return;
        lastTime[other.transform] = Time.time;

        // gdzie postawić splash: x gracza, y linii wody
        var waterY = GetComponent<Collider2D>().bounds.max.y; // górna krawędź collidera (tafla)
        var x = other.bounds.center.x;

        SpawnSplash(new Vector2(x, waterY), rb ? rb.velocity : Vector2.zero);
    }

    void SpawnSplash(Vector2 pos, Vector2 vel)
    {
        if (!splashPrefab) return;
        var go = Instantiate(splashPrefab, pos, Quaternion.identity);

        // (opcjonalnie) skaluj intensywność po prędkości pionowej:
        float scale = Mathf.Clamp01(Mathf.Abs(vel.y) / 10f); // dopasuj 10f do swojej gry
        go.transform.localScale = Vector3.one * Mathf.Lerp(0.8f, 1.4f, scale);
    }
}