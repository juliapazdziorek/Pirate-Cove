using System;
using EventSystems;
using PlayerConfigNamespace;
using UnityEngine;

public enum PlayerState
{
    hasSword,
    noSword,
}
[RequireComponent(typeof(Animator))]
public class PlayerAnimatorController : MonoBehaviour
{
    public Animator animator;
    public BasicPlayerMovement movement;
    public PlayerCombat combat;
    public int speedParam = Animator.StringToHash("Speed");
    public int IsGroundedParam = Animator.StringToHash("IsGrounded");
    public int IsAttackingParam = Animator.StringToHash("IsAttacking");
    public int VerticalVelocityParam = Animator.StringToHash("VerticalVelocity");
    public int TookDamageTrigger = Animator.StringToHash("TookDamage");

    public RuntimeAnimatorController hasSwordController;
    public RuntimeAnimatorController noSwordController;
    public PlayerState playerState = PlayerState.noSword;
    private PlayerState _lastState;
    // Start is called before the first frame update
    void Awake()
    {
        playerState = PlayerState.noSword;
        animator = GetComponent<Animator>();
        movement = GetComponent<BasicPlayerMovement>();
        combat = GetComponent<PlayerCombat>();
        UpdateController();
        UpdateSword();
    }

    private void UpdateSword()
    {
        if (GameController.Instance.hasSword)
        {
            playerState = PlayerState.hasSword;
        }
        else
        {
            playerState = PlayerState.noSword;
        }
    }

    // Update is called once per frame
    void Update()
    {
        UpdateSword();
        if (_lastState != playerState)
        {
            UpdateController();
        }
        if (animator == null || movement == null || combat == null) return;
        float speed = Mathf.Abs(movement.CurrentSpeed);
        bool grounded = !movement.InAir;
        float VerticalVelocity = movement.GetComponent<Rigidbody2D>().velocity.y;
        animator.SetFloat("Speed", speed);
        animator.SetBool("IsGrounded", grounded);
        animator.SetFloat("VerticalVelocity", VerticalVelocity);
        if (playerState == PlayerState.hasSword)
        {
            animator.SetBool("IsAttacking", combat.IsAttacking);
        }
    }
    void LateUpdate()
    {
        if (combat == null) return;


        if (combat.isFacingRight)
            transform.localScale = new Vector3(1, 1, 1);
        else if (movement.CurrentSpeed < -0.1f)
            transform.localScale = new Vector3(-1, 1, 1);
    }
    void UpdateController()
    {
        switch (playerState)
        {
            case PlayerState.hasSword:
                animator.runtimeAnimatorController = hasSwordController;
                break;
            case PlayerState.noSword:
                animator.runtimeAnimatorController = noSwordController;
                break;
        }
        _lastState = playerState;
    }
}
