using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloudMover : MonoBehaviour
{
    public float speed = 1f;
    public Vector2 dir = Vector2.left;
    public float scaleMin = 0.8f, scaleMax = 1.3f;
    public float alpha = 0.9f;
    public float margin = 1.5f;

    void Awake()
    {
        float s = Random.Range(scaleMin, scaleMax);
        transform.localScale = new Vector3(s, s, 1f);
        var sr = GetComponent<SpriteRenderer>();
        if (sr) { var c = sr.color; c.a = alpha; sr.color = c; }
    }

    void Update()
    {
        transform.Translate(dir.normalized * speed * Time.deltaTime, Space.World);
    }
}
