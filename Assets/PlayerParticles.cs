using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerParticles : MonoBehaviour
{
    [Header("Referencja do instancji DustParticles w scenie")]
    public DustParticlesController dust;
    public Transform dustAnchor;
    [SerializeField] private Animator dustAnimator;
    
    public void Ev_PlayDust(string stateName)
    {
        Debug.Log("[Dust] Event: " + stateName);
        if (dust != null)
        {
            if (dustAnchor) dust.transform.position = dustAnchor.position;
            dust.PlayDust(stateName);
        }
    }
    public void PlayDust(string stateName)
    {
        if (!dustAnimator) dustAnimator = GetComponent<Animator>();
        dustAnimator.Play(stateName, 0, 0f); // start od początku
        // ewentualnie: dustAnimator.CrossFade(stateName, 0.05f, 0, 0f);
    }
}
