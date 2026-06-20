using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectilePlam : Projectile
{
    //Function to determine the direction, speed, and rotation angle of the projectile for Plam enemy.
    public void Initialize(bool isMovingRight)
    {
        
        if (isMovingRight)
        {
            Vector3 direction = Vector3.right;
            projectileSettings(direction);
        }
        else
        {
            Vector3 direction = Vector3.left;
            projectileSettings(direction);
        }

    }
    
    //Function to add animation to projectile.
    protected override void AddAnimator(float slowingTime)
    {
        if (_animator != null)
        {
            _animator.SetTrigger("Destroyed");
            StartCoroutine(StopProjectileMovement(slowingTime));
        }
    }
    
    //Function to stop projectile from moving after hitting target.
    private IEnumerator StopProjectileMovement(float slowingTime)
    {
        yield return new WaitForSeconds(slowingTime);
        Rb.velocity = Vector3.zero;
    }
    
    //Animation event to destroy the projectile after animation is finished.
    public void OnDestroyedEnd()
    {
        Destroy(gameObject);
    }
}
