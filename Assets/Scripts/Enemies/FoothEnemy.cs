using System;
using System.Collections;
using UnityEngine;
public class FoothEnemy : EnemyPatrolling
{
    [SerializeField] private float horizontalForce;
    [SerializeField] private float verticalForce;
    /*
    Footh attacks by charing and then throwing himself at the player
    Footh does a small vertical jump during attack
    Footh looks like a starfish with a mash
    */
    public void Awake()
    {
        horizontalForce = settings.horizontalForce;
        verticalForce = settings.verticalForce;
    }

    // Update is called once per framez
    protected override void StartAttacking(float direction)
    {
        attacking = true;
        if (_rb == null) return;
        _rb.velocity = Vector2.zero;
        _rb.AddForce(new Vector2(direction * horizontalForce, verticalForce), ForceMode2D.Impulse);
    }

    protected override IEnumerator AttackCooldown(float direction)
    {
        if (IsAttacking) yield break;
        IsAttacking = true;
        yield return new WaitForSeconds(AttackDuration);
        attacking = false;
        if (_rb != null)
        {
            _rb.velocity = Vector2.zero;
        }

        IsAttacking = false;
        yield return new WaitForSeconds(1f);
        if (!playerInArea)
        {
            if (moveRandomly)
            {
                SetRandomTarget();
            }
            else
            {
                // Switch to the next patrol point
                _currentPoint = (_currentPoint == PointA) ? PointB : PointA;
            }
        }
    }

    protected override void HandleAttack(float dif)
    {
        if (IsAttacking || charging || attacking) return; // prevent chaining
        StartCoroutine(AttackSequence(dif > 0 ? 1 : -1));
    }

    private IEnumerator AttackSequence(float direction)
    {
        yield return StartCoroutine(StartSequence(direction));
        yield return StartCoroutine(AttackCooldown(direction));
    }
    private IEnumerator StartSequence(float direction)
    {
        IsAttacking = true;
        charging = true;
        yield return new WaitForSeconds(0.5f); // charge time
        charging = false;

        // Attack
        attacking = true;
        if (_rb != null)
        {
            _rb.velocity = Vector2.zero;
            _rb.AddForce(new Vector2(direction * horizontalForce, verticalForce), ForceMode2D.Impulse);
        }

        yield return new WaitForSeconds(AttackDuration);

        // Cooldown
        if (_rb != null)
            _rb.velocity = Vector2.zero;

        attacking = false;
        IsAttacking = false;

        yield return new WaitForSeconds(1f); // optional delay before next attack
    }
    protected override void ResetState()
    {
        base.ResetState();
        charging = false;
        attacking = false;
    }
}
