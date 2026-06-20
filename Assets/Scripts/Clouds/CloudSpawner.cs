using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

public class CloudSpawner : MonoBehaviour
{
    [System.Serializable]
    public struct HeightBand
    {
        public string name;
        public float yMin;
        public float yMax;
        public float xStart;
        public float speedMin;
        public float speedMax;
        public Vector2 direction;
        public int sortingOrder;
        public float spawnEverySeconds;
    }

    [Header("Prefaby chmur (losowane)")]
    public List<GameObject> cloudPrefabs;

    [Header("Pasy wysokości")]
    public List<HeightBand> bands = new List<HeightBand>();

    [Header("Pooling")]
    public int poolSizePerBand = 50;

    public bool spawning = true;

    Camera cam;
    public Dictionary<string, float> nextSpawn = new Dictionary<string, float>();
    public Dictionary<string, List<GameObject>> pools = new Dictionary<string, List<GameObject>>();


    void Start()
    {
        cam = Camera.main;

        // przygotuj pule i timery
        foreach (var band in bands)
        {
            nextSpawn[band.name] = 0f;
            pools[band.name] = new List<GameObject>(poolSizePerBand);

            for (int i = 0; i < poolSizePerBand; i++)
            {
                var prefab = cloudPrefabs[Random.Range(0, cloudPrefabs.Count)];
                var obj = Instantiate(prefab, transform);
                obj.SetActive(false);
                pools[band.name].Add(obj);
            }
        }
    }

    void Update()
    {
        foreach (var band in bands)
        {
            if (Time.time >= nextSpawn[band.name])
            {
                SpawnInBand(band);
                nextSpawn[band.name] = Time.time + Mathf.Max(0.05f, band.spawnEverySeconds);
            }
        }
    }

    void SpawnInBand(HeightBand band)
    {
        // znajdź nieaktywnego w puli
        var pool = pools[band.name];
        GameObject obj = null;
        for (int i = 0; i < pool.Count; i++)
        {
            if (!pool[i].activeSelf) { obj = pool[i]; break; }
        }
        if (obj == null) return;

        float y = Random.Range(band.yMin, band.yMax);

        obj.transform.position = new Vector3(band.xStart, y, 0f);

        var sr = obj.GetComponent<SpriteRenderer>();
        if (sr) sr.sortingOrder = band.sortingOrder;

        var mover = obj.GetComponent<CloudMover>();
        if (mover == null) mover = obj.AddComponent<CloudMover>();
        mover.speed = Random.Range(band.speedMin, band.speedMax);
        mover.dir = band.direction;

        obj.SetActive(true);
    }
}