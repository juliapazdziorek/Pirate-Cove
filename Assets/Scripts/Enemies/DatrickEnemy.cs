using System.Collections;
using UnityEngine;
public class DatrickEnemy : EnemyPatrolling
{
    [SerializeField] private float horizontalForce;
    [SerializeField] private float verticalForce;
    [SerializeField] private float chargeTime;
    /*
    Datrick attacks by rolling at player
    Datrick has short charging state before launching himself
    Looks like a pink starfish
    */
    public void Awake()
    {
        horizontalForce = settings.horizontalForce;
        verticalForce = settings.verticalForce;
        WindUp = true;
        chargeTime = settings.chargeTime;
    }

    protected override void StartAttacking(float direction)
    {
        if (_rb == null) return;
        _rb.velocity = Vector2.zero;
        _rb.AddForce(new Vector2(direction * horizontalForce, verticalForce), ForceMode2D.Impulse);

    }
    protected override IEnumerator AttackCooldown(float direction)
    {
        if (IsAttacking || dead) yield break;
        IsAttacking = true;

        if (WindUp)
            yield return StartCoroutine(StartCharging());
        attacking = true;
        StartAttacking(direction);
        yield return new WaitForSeconds(AttackDuration);
        if (_rb != null)
            _rb.velocity = Vector2.zero;

        IsAttacking = false;
        attacking = false;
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
    protected override IEnumerator StartCharging()
    {
        charging = true;
        yield return new WaitForSeconds(chargeTime);
        charging = false;
    }
    protected override void HandleAttack(float dif)
    {
        if (dead) return;
        StartCoroutine(AttackCooldown(dif > 0 ? 1 : -1));
    }
    protected override void ResetState()
    {
        base.ResetState();
        charging = false;
        attacking = false;
    }
}
