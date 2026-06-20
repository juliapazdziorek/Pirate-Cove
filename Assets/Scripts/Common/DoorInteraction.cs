using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DoorConfigNamespace;
using EventSystems;

public class DoorInteraction : MonoBehaviour
{
    private bool isOpened;
    private bool isBuyable;
    private bool inArea;
    public DoorConfig settings;
    private string level;
    private float price;
    private int lvl;
    public Animator animator;
    public void Awake()
    {
        level = settings.level;
        price = settings.price;

        isOpened = false;
        switch (level)
        {
            case "Level1Scene": lvl = 0; break;
            case "Level2Scene": lvl = 1; break;
            case "Level3Scene": lvl = 2; break;
            case "LevelSecretScene": lvl = 3; break;
        }
        if (GameController.Instance.SavedDoors[lvl] == 1)
        {
            isOpened = true;
            animator.SetBool("isOpened", true);
        }
    }
    void Update()
    {
        if (Input.GetButtonDown("Interact"))
        {
            if (inArea)
            {
                if (isOpened)
                {
                    LevelManager.Instance.ChangeLevel(level);
                }
                else if (isBuyable)
                {
                    //anim do otwierania drzwi
                    Debug.Log("Door is buyed");
                    GameEventSystem.BuyThing(price);
                    GameController.Instance.SavedDoors[lvl] = 1;
                    isOpened = true;
                    animator.SetBool("isOpened", true);
                    animator.SetTrigger("Opening");
                }
            }
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            inArea = true;
            CanBuyDoor();
        }
    }
    void CanBuyDoor()
    {
        if (GameController.Instance.Money >= price)
        {

            if (lvl == 0)
            {
                isBuyable = true;
            }
            else if (lvl == 1)
            {
                if (GameController.Instance.SavedDoors[0] == 1)
                {
                    isBuyable = true;
                }
            }
            else if (lvl == 2)
            {
                if (GameController.Instance.SavedDoors[1] == 1)
                {
                    isBuyable = true;
                }
            }
            if (lvl == 3 && GameController.Instance.Maps == 4)
            {
                isBuyable = true;
            }
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            inArea = false;
        }
    }
}
