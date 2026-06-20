using System.Collections;
using UnityEngine;
public class ProjectileLannon : Projectile
{
    //Function to determine the direction, speed, and rotation angle of the projectile for Lannon enemy.
    public void Initialize(Transform shootpoint, Vector3 targetPosition)
    {
        Vector3 direction = (targetPosition - shootpoint.position).normalized;
        projectileSettings(direction);
    }

    //Function to add explossion animation after projectile hit the target.
    protected override void AddAnimator(float slowingTime)
    {
        if (IsExploding) return;
        IsExploding = true;
        if (_animator != null)
        {
            _animator.SetTrigger("Explode");
        }

        StartCoroutine(StopProjectileMovement(slowingTime));
    }

    //Function to stop projectile from moving after hitting target.
    private IEnumerator StopProjectileMovement(float slowingTime)
    {
        yield return new WaitForSeconds(slowingTime);
        Rb.velocity = Vector3.zero;
    }

    //Animator event to start destroying animation after explossion animation is finished.
    public void OnExplosionEnd()
    {
        if (_animator != null)
        {
            _animator.SetTrigger("Destroyed");
        }
    }

    //Animation event to destroy the projectile after animation is finished.
    public void OnDestroyedEnd()
    {
        Destroy(gameObject);
    }
}
