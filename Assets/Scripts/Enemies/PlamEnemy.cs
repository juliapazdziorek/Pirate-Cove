using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class PlamEnemy : SpawnPoint
{
    //Function to initialize Plam enemy projectile trajectory.
    protected override void CustomInitialize(Collider2D collision)
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        ProjectilePlam projectilePlam = projectile as ProjectilePlam;
        projectilePlam.Initialize(sr.flipX);
        GetComponent<Animator>().SetTrigger("Shooting");
    }
}
