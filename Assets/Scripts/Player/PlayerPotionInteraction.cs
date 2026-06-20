
using System.Collections;
using UnityEngine;
using PlayerConfigNamespace;
using EventSystems;

public class PlayerPotionInteraction : MonoBehaviour
{
    public int healthBoost = 50;
    public float jumpBoost = 1.5f;
    public int strengthBoost = 80;
    public float jumpTime = 10f;
    public float strengthTime = 10f;


    PlayerHealth playerHealth;
    BasicPlayerMovement playerMovement;
    PlayerCombat playerCombat;

    private Coroutine jumpCoroutine;
    private Coroutine strengthCoroutine;
    private Coroutine healthCoroutine;




    void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();
        playerMovement = GetComponent<BasicPlayerMovement>();
        playerCombat = GetComponent<PlayerCombat>();
    }


    void Update()
    {
        if (Input.GetButtonDown("HealthPotion"))
        {
            if (GameController.Instance.HealthPotions > 0)
            {
                if (healthCoroutine == null && playerHealth.currentHealth != playerHealth.maxHealth)
                {

                    GameEventSystem.HealthPotionUsed();
                    if (playerHealth.currentHealth + healthBoost >= playerHealth.maxHealth)
                    {
                        playerHealth.currentHealth = playerHealth.maxHealth;
                    }
                    else
                    {
                        playerHealth.currentHealth += healthBoost;
                    }
                    healthCoroutine = StartCoroutine(HealthBoostCoroutine());
                }
            }
        }
        else if (Input.GetButtonDown("JumpPotion"))
        {
            if (GameController.Instance.JumpPotions > 0)
            {
                if (jumpCoroutine == null && strengthCoroutine == null)
                {
                    GameEventSystem.JumpPotionUsed();
                    jumpCoroutine = StartCoroutine(JumpBoostCoroutine());
                }
            }
        }
        else if (Input.GetButtonDown("StrengthPotion"))
        {
            if (GameController.Instance.StrengthPotions > 0)
            {
                if (jumpCoroutine == null && strengthCoroutine == null)
                {
                    GameEventSystem.StrengthPotionUsed();
                    strengthCoroutine = StartCoroutine(StrengthBoostCoroutine());
                }
            }
        }
    }


    private IEnumerator JumpBoostCoroutine()
    {
        float jumpPrevForce = playerMovement.jumpForce;
        playerMovement.jumpForce *= jumpBoost;
        yield return new WaitForSeconds(jumpTime);
        playerMovement.jumpForce = jumpPrevForce;
        jumpCoroutine = null;
    }


    private IEnumerator StrengthBoostCoroutine()
    {
        playerCombat.attackDamage += strengthBoost;
        yield return new WaitForSeconds(strengthTime);
        playerCombat.attackDamage -= strengthBoost;
        strengthCoroutine = null;
    }
    private IEnumerator HealthBoostCoroutine()
    {
        yield return new WaitForSeconds(1f);
        healthCoroutine = null;
    }
}

