using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Animator), typeof(SpriteRenderer))]
public class DustParticlesController : MonoBehaviour
{
    [SerializeField] private Animator dustAnimator;
    
    public void PlayDust(string stateName)
    {
        if (!dustAnimator) dustAnimator = GetComponent<Animator>();
        dustAnimator.Play(stateName, 0, 0f); // start od początku
        // ewentualnie: dustAnimator.CrossFade(stateName, 0.05f, 0, 0f);
    }
}
