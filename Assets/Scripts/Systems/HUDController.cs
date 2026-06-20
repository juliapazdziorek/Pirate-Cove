using UnityEngine;
using TMPro;
using UnityEngine.UI;
using EventSystems;
using System;
using System.Collections;

public class HUDController : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text moneyText;
    public TMP_Text healthPotionText;
    public TMP_Text jumpPotionText;
    public TMP_Text strengthPotionText;
    public Slider healthSlider;
    public Slider potionsJumpSlider;
    public Slider potionsStrengthSlier;
    private Slider potionsSlider;
    private float potionsBar;
    private Coroutine potionBarCoroutine;
    public Image jumpBar;
    public Image strengthBar;
    private Image lastBar;
    private bool finished;

    private void OnEnable()
    {
        GameEventSystem.OnCoinCollected += UpdateMoneyUI;
        GameEventSystem.OnNuggetCollected += UpdateMoneyUI;
        GameEventSystem.OnHealthPotionCollected += UpdatePotionsUI;
        GameEventSystem.OnJumpPotionCollected += UpdatePotionsUI;
        GameEventSystem.OnStrengthPotionCollected += UpdatePotionsUI;
        GameEventSystem.OnStrengthPotionUsed += UpdatePotionsUI;
        GameEventSystem.OnJumpPotionUsed += UpdatePotionsUI;
        GameEventSystem.OnHealthPotionUsed += UpdatePotionsUI;
        GameEventSystem.OnBuyThing += UpdateMoneyUI;
        GameEventSystem.OnUpdateHealth += UpdateHealth;
        GameEventSystem.OnJumpPotionUsed += jumpPotion;
        GameEventSystem.OnStrengthPotionUsed += strengthPotion;
        UpdateHealth(1);
    }


    private void OnDisable()
    {
        GameEventSystem.OnCoinCollected -= UpdateMoneyUI;
        GameEventSystem.OnNuggetCollected -= UpdateMoneyUI;
        GameEventSystem.OnHealthPotionCollected -= UpdatePotionsUI;
        GameEventSystem.OnJumpPotionCollected -= UpdatePotionsUI;
        GameEventSystem.OnStrengthPotionCollected -= UpdatePotionsUI;
        GameEventSystem.OnBuyThing -= UpdateMoneyUI;
        GameEventSystem.OnUpdateHealth -= UpdateHealth;
        GameEventSystem.OnStrengthPotionUsed -= UpdatePotionsUI;
        GameEventSystem.OnJumpPotionUsed -= UpdatePotionsUI;
        GameEventSystem.OnHealthPotionUsed -= UpdatePotionsUI;
        GameEventSystem.OnJumpPotionUsed -= jumpPotion;
        GameEventSystem.OnStrengthPotionUsed -= strengthPotion;
        if (potionsSlider != null)
            UIController.Instance.potionsBar = potionsSlider.value;
    }
    private void FixedUpdate()
    {
        RefreshAll();
    }
    private void UpdateHealth(float hp)
    {
        Debug.Log("hud heal");
        healthSlider.value = hp;
    }

    private void RefreshAll()
    {
        UpdateMoneyUI();
        UpdatePotionsUI();
        if (potionsSlider != null)
        {
            potionsSlider.value = UIController.Instance.potionsBar;
            if (!UIController.Instance.potionFinished)
            {
                StartCoroutine(DrainPotionBarCoroutine());
            }
        }
    }

    private void UpdateMoneyUI(string id)
    {
        if (moneyText != null)
            moneyText.text = $"{GameController.Instance.Money:0.0}";
    }
    private void UpdateMoneyUI(float price)
    {
        if (moneyText != null)
            moneyText.text = $"{GameController.Instance.Money:0.0}";
    }

    private void UpdateMoneyUI()
    {
        if (moneyText != null)
            moneyText.text = $"{GameController.Instance.Money:0.0}";
    }


    private void UpdatePotionsUI()
    {
        var gc = GameController.Instance;
        if (healthPotionText != null) healthPotionText.text = $"x{gc.HealthPotions}";
        if (jumpPotionText != null) jumpPotionText.text = $"x{gc.JumpPotions}";
        if (strengthPotionText != null) strengthPotionText.text = $"x{gc.StrengthPotions}";
    }
    private IEnumerator DrainPotionBarCoroutine()
    {
        float elapsed = (1f - potionsBar) * 10f;
        potionsSlider.value = potionsBar;

        while (potionsSlider.value > 0f)
        {
            elapsed += Time.deltaTime;

            potionsBar = Mathf.Clamp01(1f - elapsed / 10);
            potionsSlider.value = potionsBar;

            yield return null;
        }
        lastBar.gameObject.SetActive(false);
        UIController.Instance.potionsBar = 1f;
        potionsSlider.value = 1f;
        potionBarCoroutine = null;
        UIController.Instance.potionFinished = true;
    }
    private void strengthPotion()
    {
        StartPotionBarDrain(0);
    }
    private void jumpPotion()
    {
        StartPotionBarDrain(1);
    }
    public void StartPotionBarDrain(int mode)
    {
        UIController.Instance.potionFinished = false;
        if (potionBarCoroutine != null)
            return;
        switch (mode)
        {
            case 0:
                strengthBar.gameObject.SetActive(true);
                potionsSlider = potionsStrengthSlier;
                lastBar = strengthBar;
                break;

            case 1:
                jumpBar.gameObject.SetActive(true);
                potionsSlider = potionsJumpSlider;
                lastBar = jumpBar;
                break;
        }
        potionsBar = UIController.Instance.potionsBar;
        potionsSlider.gameObject.SetActive(true);
        potionBarCoroutine = StartCoroutine(DrainPotionBarCoroutine());
    }
}