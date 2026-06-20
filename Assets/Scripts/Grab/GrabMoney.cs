using UnityEngine;
using System.Collections;
public class GrabMoney : MonoBehaviour
{
    public GameObject coinPrefab;
    public void Extort()
    {
        StartCoroutine(ExtortCoinSequence());
    }
    private IEnumerator ExtortCoinSequence()
    {
        int money = (int)System.Math.Round(GameController.Instance.Money);
        Collider2D[] triggers = new Collider2D[money];
        GameObject[] coins = new GameObject[money];
        for (int i = 0; i < money; i++)
        {
            var xForce = Random.Range(1, 10);
            var yForce = Random.Range(3, 18);
            GameObject coin = Instantiate(coinPrefab, transform.position, Quaternion.Euler(0, 0, 0));
            Rigidbody2D rb = coin.GetComponent<Rigidbody2D>();
            // Collider2D trigger = new Collider2D();
            // Collider2D normal = new Collider2D();
            // Collider2D[] colliders = rb.GetComponents<CircleCollider2D>();
            // foreach (Collider2D col in colliders)
            // {
            //     if (!col.isTrigger)
            //     {
            //         normal = col;
            //     }
            //     else
            //     {
            //         trigger = col;
            //     }
            // }
            if (rb != null)
            {
                // trigger.enabled = false;
                rb.bodyType = RigidbodyType2D.Dynamic;
                var multi = i % 2 == 0 ? 1 : -1;
                rb.AddForce(new Vector2(multi * xForce * 200, yForce * 45));
                yield return new WaitForSeconds(0.05f);
                rb.bodyType = RigidbodyType2D.Static;
                // normal.enabled = false;
                // triggers[i] = trigger;
                coins[i] = coin;
            }
        }
        // foreach (Collider2D trigger in triggers)
        // {
        //     trigger.enabled = true;
        // }
        foreach (GameObject coin in coins)
        {
            coin.layer = LayerMask.NameToLayer("Default");
        }
    }
}



