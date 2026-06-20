
using System;
using UnityEngine;
using EventSystems;
using PotionsConfigNamespace;

public class ShopInteraction : MonoBehaviour
{
    public PotionsConfig settings;
    private string potionName;
    private float price;
    private bool inArea;

    public void Awake()
    {
        potionName = settings.type;
        price = (float)Math.Round(settings.price, 1);
    }

    public void Update()
    {
        if (inArea)
        {
            if (Input.GetButtonDown("Interact"))
            {
                if (CanBuyPotion())
                {
                    if (GameController.Instance.Money >= price)
                    {
                        switch (potionName)
                        {
                            case "Health":
                                GameEventSystem.HealthPotionCollected();
                                break;
                            case "Jump":
                                GameEventSystem.JumpPotionCollected();
                                break;
                            case "Strength":
                                GameEventSystem.StrengthPotionCollected();
                                break;
                        }
                        GameEventSystem.BuyThing(price);
                    }
                }
                else
                {
                    GameEventSystem.ShowMessage(14);
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            inArea = true;
            switch (potionName)
            {
                case "Health":
                    GameEventSystem.ShowMessage(11);
                    break;
                case "Jump":
                    GameEventSystem.ShowMessage(12);
                    break;
                case "Strength":
                    GameEventSystem.ShowMessage(13);
                    break;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            inArea = false;
            GameEventSystem.HideMessage();
        }
    }

    private bool CanBuyPotion()
    {
        if (GameController.Instance.SavedDoors[0] == 0)
        {
            return false;
        }
        else if (GameController.Instance.SavedDoors[1] == 0 && GameController.Instance.FinishedLevels[1] == 1)
        {
            return false;
        }
        else if (GameController.Instance.SavedDoors[2] == 0 && GameController.Instance.FinishedLevels[2] == 1)
        {
            return false;
        }
        return true;
    }


}
