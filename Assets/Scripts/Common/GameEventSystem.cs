using System;
using UnityEditor;

namespace EventSystems
{
    public class GameEventSystem
    {
        public static event Action<SaveData> OnSaveGame;
        public static event Action<SaveData> OnLoadGame;
        public static void SaveGame(SaveData data)
        {
            OnSaveGame?.Invoke(data);
        }
        public static void LoadGame(SaveData data)
        {
            OnLoadGame?.Invoke(data);
        }

        //COLLECTIBLES
        public static event Action<string> OnCoinCollected;
        public static event Action OnNuggetCollected;
        public static event Action<string> OnKeyCollected;
        public static event Action<string> OnMapCollected;
        public static event Action<string> OnSkullCollected;

        //POTIONS
        public static event Action OnHealthPotionCollected;
        public static event Action OnJumpPotionCollected;
        public static event Action OnStrengthPotionCollected;
        public static event Action OnHealthPotionUsed;
        public static event Action OnJumpPotionUsed;
        public static event Action OnStrengthPotionUsed;

        //FRAB
        public static event Action OnCutScene;
        public static event Action OnFinishCutScene;
        public static event Action<int> OnShowMessage;
        public static event Action OnHideMessage;


        //COMMON
        public static event Action<string> OnLevelChange;
        public static event Action<float> OnBuyThing;
        public static event Action OnUIRefresh;
        public static event Action<int> OnNewGame;
        public static event Action<int> OnSavedGameSelected;
        public static event Action<int> OnDeleteGame;
        public static event Action<int> OnDeleteSave;
        public static event Action<float> OnUpdateHealth;
        public static event Action<string> OnFinishedLevel;
        public static event Action OnGetSword;

        //FUNCTIONS
        public static void GetSword()
        {
            OnGetSword?.Invoke();
        }
        public static void UpdateHealth(float hp)
        {
            OnUpdateHealth?.Invoke(hp);
        }
        public static void DeleteSave(int id)
        {
            OnDeleteSave?.Invoke(id);
        }
        public static void DeleteGame(int id)
        {
            OnDeleteGame?.Invoke(id);
        }
        public static void NewGame(int id)
        {
            OnNewGame?.Invoke(id);
        }
        public static void SavedGameSelected(int id)
        {
            OnSavedGameSelected?.Invoke(id);
        }
        public static void CoinCollected(string id)
        {
            OnCoinCollected?.Invoke(id);
        }
        public static void NuggetCollected()
        {
            OnNuggetCollected?.Invoke();
        }
        public static void KeyCollected(string level)
        {
            OnKeyCollected?.Invoke(level);
        }
        public static void MapCollected(string level)
        {
            OnMapCollected?.Invoke(level);
        }
        public static void SkullCollected(string level)
        {
            OnSkullCollected?.Invoke(level);
        }
        public static void HealthPotionCollected()
        {
            OnHealthPotionCollected?.Invoke();
        }
        public static void JumpPotionCollected()
        {
            OnJumpPotionCollected?.Invoke();
        }
        public static void StrengthPotionCollected()
        {
            OnStrengthPotionCollected?.Invoke();
        }
        public static void HealthPotionUsed()
        {
            OnHealthPotionUsed?.Invoke();
        }
        public static void JumpPotionUsed()
        {
            OnJumpPotionUsed?.Invoke();
        }
        public static void StrengthPotionUsed()
        {
            OnStrengthPotionUsed?.Invoke();
        }
        public static void LevelChange(string levelName)
        {
            OnLevelChange?.Invoke(levelName);
        }
        public static void BuyThing(float price)
        {
            OnBuyThing?.Invoke(price);
        }
        public static void UIRefresh()
        {
            OnUIRefresh?.Invoke();
        }
        public static void CutScene()
        {
            OnCutScene?.Invoke();
        }
        public static void FinishCutScene()
        {
            OnFinishCutScene?.Invoke();
        }

        public static void ShowMessage(int message)
        {
            OnShowMessage?.Invoke(message);
        }

        public static void HideMessage()
        {
            OnHideMessage?.Invoke();
        }

        public static void FinishedLevel(string level)
        {
            OnFinishedLevel?.Invoke(level);
        }

    }
}
