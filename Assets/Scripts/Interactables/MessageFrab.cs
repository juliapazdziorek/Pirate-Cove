
using UnityEngine;
using TMPro;
using EventSystems;

public class MessageFrab : MonoBehaviour
{
    private string message;
    public TextMeshProUGUI messageText;
    public GameObject messageCanvas;

    private void Awake()
    {
        messageCanvas.SetActive(false);
    }

    private void OnEnable()
    {
        GameEventSystem.OnShowMessage += ShowFrabMessage;
        GameEventSystem.OnHideMessage += HideFrabMessage;
    }

    private void OnDisable()
    {
        GameEventSystem.OnShowMessage -= ShowFrabMessage;
        GameEventSystem.OnHideMessage -= HideFrabMessage;
    }
    public void ChooseMessage(int messageNumber)
    {
        switch (messageNumber)
        {
            case 1:
                message = "Ahoy, matey! Welcome to Pirate’s Island! Adventure awaits!";
                break;
            case 2:
                message = "Press A to move left, D to move right, and Space or W to jump!";
                break;
            case 3:
                message = "Watch yer step! The waters be full o’ sharks!";
                break;
            case 4:
                message = "That flag be yer checkpoint, lad!";
                break;
            case 5:
                message = "High ledge ahead! Try a double jump!";
                break;
            case 6:
                message = "Spot that chest? Use the key to claim yer loot!";
                break;
            case 7:
                message = "A sword, press arrows to use it!";
                GameController.Instance.hasSword = true;
                break;
            case 8:
                message = "Collect three coins to start yer adventure!";
                break;
            case 9:
                message = "Keep yer blade ready, starfishes be near!";
                break;
            case 10:
                message = "Too many foes! Hide in the bushes quick!";
                break;
            case 11:
                message = "Red brew heals ye fast, bottoms up!";
                break;
            case 12:
                message = "Blue potion makes ye jump like a fish!";
                break;
            case 13:
                message = "Green elixir boosts yer strength, sailor!";
                break;
            case 14:
                message = "Not yet, sailor! Open the door first!";
                break;
            case 15:
                message = "Welcome to your pirate ship! Arr";
                break;
            case 16:
                message = "Har har! Ye fool! I used ye to find me treasure, now it’s mine alone! ";
                break;
        }
    }

    // ReSharper disable Unity.PerformanceAnalysis
    private void ShowFrabMessage(int messageNumber)
    {
        ChooseMessage(messageNumber);
        messageText.text = message;
        messageCanvas.SetActive(true);
    }

    private void HideFrabMessage()
    {
        messageCanvas.SetActive(false);
    }
}
