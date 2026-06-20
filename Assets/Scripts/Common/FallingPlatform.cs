using System.Collections;
using System.Linq;
using FallingPlatforms;
using UnityEngine;
public class FallingPlatform : MonoBehaviour
{
    public FallingPlatformConfig settings;
    public Animator animator;
    [SerializeField] private float waitTime;
    [SerializeField] private float vanishingTime;
    [SerializeField] private float missingTime;
    [SerializeField] private float reappearingTime;
    [SerializeField] private bool cycling;
    private void Awake()
    {
        waitTime = settings.waitTime;
        vanishingTime = settings.vanishingTime;
        missingTime = settings.missingTime;
        reappearingTime = settings.reappearingTime;
        cycling = false;
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (!cycling) StartCoroutine(cyclePlatform());
        }
    }
    private IEnumerator cyclePlatform()
    {
        Collider2D col = GetComponents<Collider2D>().First(c => !c.isTrigger);
        Collider2D colTrigger = GetComponents<Collider2D>().First(c => c.isTrigger);
        cycling = true;
        yield return new WaitForSeconds(waitTime);
        animator.SetTrigger("Disappearing");
        yield return new WaitForSeconds(vanishingTime);
        animator.SetTrigger("Faded");
        col.enabled = false;
        colTrigger.enabled = false;
        yield return new WaitForSeconds(missingTime);
        animator.SetTrigger("Appearing");
        yield return new WaitForSeconds(reappearingTime);
        animator.SetTrigger("Idle");
        col.enabled = true;
        colTrigger.enabled = true;
        cycling = false;
    }
}
