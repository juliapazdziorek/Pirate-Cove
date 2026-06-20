using UnityEngine;

public class DatrickAnimatorController : MonoBehaviour
{
    public Animator animator;
    public DatrickEnemy datrick;
    void Awake()
    {
        animator = GetComponent<Animator>();
        datrick = GetComponent<DatrickEnemy>();
    }

    // Update is called once per frame
    void Update()
    {
        animator.SetBool("Charging", datrick.charging);
        animator.SetBool("Attacking", datrick.attacking);
        animator.SetBool("Dead", datrick.dead);
    }
}
