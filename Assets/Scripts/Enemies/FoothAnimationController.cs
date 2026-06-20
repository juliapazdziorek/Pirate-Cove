using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FoothAnimationController : MonoBehaviour
{
    public Animator animator;
    public FoothEnemy footh;
    // Start is called before the first frame update
    void Awake()
    {
        animator = GetComponent<Animator>();
        footh = GetComponent<FoothEnemy>();
    }

    // Update is called once per frame
    void Update()
    {
        animator.SetBool("Charging", footh.charging);
        animator.SetBool("Waiting", footh.waiting);
        animator.SetBool("Attacking", footh.attacking);
        animator.SetBool("Dead", footh.dead);
    }
}
