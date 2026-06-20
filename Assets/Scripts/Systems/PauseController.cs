using EventSystems;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseController : MonoBehaviour
{
    [Header("Image References")]
    public Image keyImage;
    public Image skullImage;
    public Image mapImage;
    public Image lobbyButton;

    [Header("Sprites")]
    public Sprite keyWhenFalse;
    public Sprite keyWhenTrue;
    public Sprite skullWhenFalse;
    public Sprite skullWhenTrue;
    public Sprite mapWhenFalse;
    public Sprite mapWhenTrue;
    public Sprite OnLobby;
    public Sprite OffLobby;
    [Header("Potion References")]
    public TMP_Text moneyText;
    public TMP_Text healthPotionText;
    public TMP_Text jumpPotionText;
    public TMP_Text strengthPotionText;

    private void OnEnable()
    {
        GameEventSystem.OnLevelChange += RefreshPause;
        GameEventSystem.OnKeyCollected += RefreshPause;
        GameEventSystem.OnMapCollected += RefreshPause;
        GameEventSystem.OnSkullCollected += RefreshPause;
        RefreshPause(SceneManager.GetActiveScene().name);
    }

    private void OnDisable()
    {
        GameEventSystem.OnLevelChange -= RefreshPause;

    }
    private void RefreshPause(string levelName)
    {
        if (levelName == "LevelTutorialScene")
        {
            lobbyButton.sprite = OffLobby;
            UIController.Instance.canGoToLobby = false;
        }
        else
        {
            lobbyButton.sprite = OnLobby;
            UIController.Instance.canGoToLobby = true;

        }
        switch (LevelManager.Instance.currentLevel)
        {
            case "LevelTutorialScene":
                keyImage.enabled = true;
                mapImage.enabled = true;
                skullImage.enabled = false;
                break;
            case "LevelSecretScene":
                keyImage.enabled = false;
                mapImage.enabled = false;
                skullImage.enabled = false;
                break;
            case "Lobby":
                keyImage.enabled = false;
                mapImage.enabled = false;
                skullImage.enabled = false;
                break;
            default:
                keyImage.enabled = true;
                mapImage.enabled = true;
                skullImage.enabled = true;
                break;

        }
        int id = LevelManager.Instance.GetSceneId(levelName);
        if (id == -1) return;
        if (GameController.Instance.SavedMaps[id] == 1)
        {
            mapImage.sprite = mapWhenTrue;
        }
        else
        {
            mapImage.sprite = mapWhenFalse;
        }
        if (GameController.Instance.SavedKeys[id] == 1)
        {
            keyImage.sprite = keyWhenTrue;
        }
        else
        {
            keyImage.sprite = keyWhenFalse;
        }
        if (id == 0) return;
        if (GameController.Instance.SavedSkulls[id - 1] == 1)
        {
            skullImage.sprite = skullWhenTrue;
        }
        else
        {
            skullImage.sprite = skullWhenFalse;
        }
        var gc = GameController.Instance;
        if (healthPotionText != null) healthPotionText.text = $"x{gc.HealthPotions}";
        if (jumpPotionText != null) jumpPotionText.text = $"x{gc.JumpPotions}";
        if (strengthPotionText != null) strengthPotionText.text = $"x{gc.StrengthPotions}";
    }
}
