using System.Collections;
using System.Collections.Generic;
using CoinConfigNamespace;
using UnityEngine;

[RequireComponent(typeof(Animator), typeof(Collider2D))]
public class SuperChest : MonoBehaviour
{
    public string playerTag = "Player";
    public string openTrigger = "Open";

    private bool opened = false;
    private Animator anim;

    void Awake()
    {
        anim = GetComponent<Animator>();
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (opened) return;
        if (!other.CompareTag(playerTag)) return;

        opened = true;
        anim.SetTrigger(openTrigger);
        StartCoroutine(OpenChestSecret());

    }
    public GameObject coinPrefab;
    public CoinConfig config;
    private IEnumerator OpenChestSecret()
    {
        Collider2D[] triggers = new Collider2D[30];
        GameObject[] coins = new GameObject[30];
        for (int i = 0; i < 30; i++)
        {

            var xForce = Random.Range(1, 10);
            var yForce = Random.Range(3, 18);
            GameObject coin = Instantiate(coinPrefab, transform.position, Quaternion.Euler(0, 0, 0));
            Rigidbody2D rb = coin.GetComponent<Rigidbody2D>();
            Collider2D trigger = new Collider2D();
            Collider2D normal = new Collider2D();
            Collider2D[] colliders = rb.GetComponents<CircleCollider2D>();
            foreach (Collider2D col in colliders)
            {
                if (!col.isTrigger)
                {
                    normal = col;
                }
                else
                {
                    trigger = col;
                }
            }
            trigger.enabled = false;
            rb.bodyType = RigidbodyType2D.Dynamic;
            var multi = i % 2 == 0 ? 1 : -1;
            rb.AddForce(new Vector2(multi * xForce * 200, yForce * 50));
            yield return new WaitForSeconds(0.1f);
            rb.bodyType = RigidbodyType2D.Static;
            normal.enabled = false;
            triggers[i] = trigger;
            yield return new WaitForSeconds(0.1f);
            coins[i] = coin;
        }
        foreach (Collider2D trigger in triggers)
        {
            trigger.enabled = true;
        }
        foreach (GameObject coin in coins)
        {
            coin.layer = LayerMask.NameToLayer("Default");
        }
    }
}