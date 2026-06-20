using System;
using System.Collections.Generic;
using UnityEngine;
using EventSystems;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    private static GameController _instance;
    public static GameController Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject controllerObject = new GameObject("GameController");
                _instance = controllerObject.AddComponent<GameController>();
                DontDestroyOnLoad(controllerObject);
            }
            return _instance;
        }
    }
    public SaveData CurrentSave { get; private set; }
    public float Money { get; private set; }
    public Dictionary<String, bool> Keys { get; private set; }
    public Dictionary<String, bool> Chests { get; private set; }
    public int SkullCounter { get; private set; }
    public int Maps { get; private set; }
    public int HealthPotions { get; private set; }
    public int StrengthPotions { get; private set; }
    public int JumpPotions { get; private set; }
    public string fileName { get; set; }
    public bool hasSword;

    public List<string> SavedCoins;
    public int[] SavedSkulls;
    public int[] SavedMaps;
    public int[] SavedKeys;
    public int[] SavedPotions;
    public int[] SavedDoors;
    public int[] FinishedLevels;
    public bool LobbyFrab;
    public bool Level1Frab;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);

        InitializeData();

    }
    public void InitializeData()
    {
        LobbyFrab = false;
        Level1Frab = false;
        if (fileName == null)
        {
            fileName = "save1";
        }
        SavedCoins = new List<string>();
        SavedSkulls = new int[3];
        SavedMaps = new int[4];
        SavedKeys = new int[4];
        SavedPotions = new int[3];
        SavedDoors = new int[4];
        FinishedLevels = new int[5];
        Money = 0;
        SkullCounter = 0;
        Maps = 0;
        HealthPotions = 0;
        StrengthPotions = 0;
        JumpPotions = 0;
        hasSword = false;

        Keys = new Dictionary<string, bool>
        {
            { "Level4", false },
            { "Level1", false },
            { "Level2", false },
            { "Level3", false }
        };
        Chests = new Dictionary<string, bool>
        {
            { "Level4", false },
            { "Level1", false },
            { "Level2", false },
            { "Level3", false }
        };
    }

    void Start()
    {
        if (!SceneManager.GetSceneByName("UI").isLoaded)
        {
            SceneManager.LoadSceneAsync("UI", LoadSceneMode.Additive);
        }
    }

    private void OnEnable()
    {
        GameEventSystem.OnCoinCollected += AddCoinValue;
        GameEventSystem.OnNuggetCollected += AddNuggetValue;
        GameEventSystem.OnKeyCollected += AddKey;
        GameEventSystem.OnMapCollected += AddMap;
        GameEventSystem.OnSkullCollected += AddSkull;
        GameEventSystem.OnHealthPotionCollected += AddHealthPotions;
        GameEventSystem.OnJumpPotionCollected += AddJumpPotions;
        GameEventSystem.OnStrengthPotionCollected += AddStrengthPotions;
        GameEventSystem.OnHealthPotionUsed += RemoveHealthPotions;
        GameEventSystem.OnJumpPotionUsed += RemoveJumpPotions;
        GameEventSystem.OnStrengthPotionUsed += RemoveStrengthPotions;
        GameEventSystem.OnSaveGame += SaveGame;
        GameEventSystem.OnLoadGame += LoadGame;
        GameEventSystem.OnBuyThing += Buy;
        GameEventSystem.OnFinishedLevel += AddFinishedLevel;
        GameEventSystem.OnGetSword += UpdateSword;
    }


    private void OnDisable()
    {
        GameEventSystem.OnCoinCollected -= AddCoinValue;
        GameEventSystem.OnNuggetCollected -= AddNuggetValue;
        GameEventSystem.OnKeyCollected -= AddKey;
        GameEventSystem.OnMapCollected -= AddMap;
        GameEventSystem.OnSkullCollected -= AddSkull;
        GameEventSystem.OnHealthPotionCollected -= AddHealthPotions;
        GameEventSystem.OnJumpPotionCollected -= AddJumpPotions;
        GameEventSystem.OnStrengthPotionCollected -= AddStrengthPotions;
        GameEventSystem.OnHealthPotionUsed -= RemoveHealthPotions;
        GameEventSystem.OnJumpPotionUsed -= RemoveJumpPotions;
        GameEventSystem.OnStrengthPotionUsed -= RemoveStrengthPotions;
        GameEventSystem.OnSaveGame -= SaveGame;
        GameEventSystem.OnLoadGame -= LoadGame;
        GameEventSystem.OnBuyThing -= Buy;
        GameEventSystem.OnFinishedLevel -= AddFinishedLevel;
        GameEventSystem.OnGetSword -= UpdateSword;
    }
    private void UpdateSword()
    {
        hasSword = true;
    }
    private void SaveGame(SaveData data)
    {
        data.money = (float)Math.Round(Money, 1);
        data.coins = SavedCoins;
        data.skulls = SavedSkulls;
        data.maps = SavedMaps;
        data.keys = SavedKeys;
        data.potions = SavedPotions;
        data.doors = SavedDoors;
        data.finishedLevels = FinishedLevels;
        data.lobbyFrab = LobbyFrab;
        data.hasSword = hasSword;
    }
    private void LoadGame(SaveData data)
    {
        Money = (float)Math.Round(data.money, 1);
        SavedCoins = data.coins;
        SavedSkulls = data.skulls;
        SavedMaps = data.maps;
        SavedKeys = data.keys;
        SavedPotions = data.potions;
        SavedDoors = data.doors;
        FinishedLevels = data.finishedLevels;
        HealthPotions = SavedPotions[0];
        JumpPotions = SavedPotions[1];
        StrengthPotions = SavedPotions[2];
        LobbyFrab = data.lobbyFrab;
        hasSword = data.hasSword;
    }
    public void Buy(float price)
    {
        Money -= price;
        Money = (float)Math.Round(Money, 1);
    }
    private void AddCoinValue(string id)
    {
        Money += 1;
        SavedCoins.Add(id);
        //Debug.Log("Money: " + Money);
    }
    private void AddNuggetValue()
    {
        Money += 0.1f;
        Money = (float)Math.Round(Money, 1);
        //Debug.Log("Money: " + Money);
    }
    private void AddKey(string level)
    {
        Keys[level] = true;
        //Debug.Log("Key: " + level);
        switch (level)
        {
            case "Level4": SavedKeys[0] = 1; break;
            case "Level1": SavedKeys[1] = 1; break;
            case "Level2": SavedKeys[2] = 1; break;
            case "Level3": SavedKeys[3] = 1; break;
        }
    }
    private void AddMap(string level)
    {
        if (!Chests[level] && Keys[level])
        {
            Keys[level] = false;
            Maps++;
            //Debug.Log("Map: " + Maps);
            switch (level)
            {
                case "Level1": SavedMaps[1] = 1; break;
                case "Level2": SavedMaps[2] = 1; break;
                case "Level3": SavedMaps[3] = 1; break;
                case "Level4": SavedMaps[0] = 1; break;
            }
        }
    }
    private void AddSkull(string level)
    {
        SkullCounter++;
        //Debug.Log("Skull Counter: " + SkullCounter);
        switch (level)
        {
            case "Level1Scene": SavedSkulls[0] = 1; break;
            case "Level2Scene": SavedSkulls[1] = 1; break;
            case "Level3Scene": SavedSkulls[2] = 1; break;
        }
    }
    private void AddHealthPotions()
    {
        HealthPotions++;
        SavedPotions[0]++;
        //Debug.Log("Health Potions: " + HealthPotions);
    }
    private void AddJumpPotions()
    {
        JumpPotions++;
        SavedPotions[1]++;
        //Debug.Log("Jump Potions: " + JumpPotions);
    }
    private void AddStrengthPotions()
    {
        StrengthPotions++;
        SavedPotions[2]++;
        //Debug.Log("Strength Potions: " + StrengthPotions);
    }
    private void RemoveHealthPotions()
    {
        HealthPotions--;
        SavedPotions[0]--;
        //Debug.Log("Health Potions: " + HealthPotions);
    }
    private void RemoveJumpPotions()
    {
        JumpPotions--;
        SavedPotions[1]--;
        //Debug.Log("Jump Potions: " + JumpPotions);
    }
    private void RemoveStrengthPotions()
    {
        StrengthPotions--;
        SavedPotions[2]--;
        //Debug.Log("Strength Potions: " + StrengthPotions);
    }
    private void AddFinishedLevel(string level)
    {
        switch (level)
        {
            case "LevelTutorialScene": FinishedLevels[0] = 1; break;
            case "Level1Scene": FinishedLevels[1] = 1; break;
            case "Level2Scene": FinishedLevels[2] = 1; break;
            case "Level3Scene": FinishedLevels[3] = 1; break;
            case "LevelSecretScene": FinishedLevels[4] = 1; break;
        }
    }
}