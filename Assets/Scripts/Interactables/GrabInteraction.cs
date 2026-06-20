using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrabInteraction : MonoBehaviour
{
     [SerializeField] private float squashDuration = 0.5f;  // czas zgniatania
    [SerializeField] private float vanishDelay = 0.3f;     // po jakim czasie znika
    //[SerializeField] private GameObject frab;              // referencja do fraba
    [SerializeField] private float squashDepth = 0.3f;     // jak mocno ma wcisnąć gracza w dół
    private bool triggered = false;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (triggered) return;
        if (collision.CompareTag("Player"))
        {
            triggered = true;
            Debug.Log("Player crushed by the grab!");
            
                StartCoroutine(SlowDownFrab());

            StartCoroutine(SquashAndVanish(collision.gameObject));
        }
    }

    private IEnumerator SlowDownFrab()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            float elapsed = 0f;
            float duration = 0.3f;
            Vector2 startVel = rb.velocity;
            Vector2 endVel = Vector2.zero;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                rb.velocity = Vector2.Lerp(startVel, endVel, elapsed / duration);
                yield return null;
            }

            rb.velocity = Vector2.zero;
        }
    }

    private IEnumerator SquashAndVanish(GameObject player)
    {
        Vector3 originalScale = player.transform.localScale;
        Vector3 squashedScale = new Vector3(originalScale.x * 1.4f, originalScale.y * 0.1f, originalScale.z);

        Vector3 originalPos = player.transform.position;
        Vector3 squashedPos = new Vector3(
            originalPos.x,
            originalPos.y - squashDepth, 
            originalPos.z
        );

        float elapsed = 0f;
    
        while (elapsed < squashDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / squashDuration;
            player.transform.localScale = Vector3.Lerp(originalScale, squashedScale, t);
            player.transform.position = Vector3.Lerp(originalPos, squashedPos, t);
            yield return null;
        }
        GetComponent<GrabMoney>().Extort();
        yield return new WaitForSeconds(vanishDelay);
        //player.SetActive(false);
    }
}
