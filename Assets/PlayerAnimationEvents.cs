using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimationEvents : MonoBehaviour
{
    [Header("Referencja do instancji DustParticles w scenie")]
    public DustParticlesController dust;
    public Transform dustAnchor;

    // Jeśli w Animation Event podasz parametr string (np. "Dust Run")
    public void Ev_PlayDust(string stateName)
    {

        if (dust != null)
        {
            if (dustAnchor) dust.transform.position = dustAnchor.position;
            dust.PlayDust(stateName);
        }
    }
}
