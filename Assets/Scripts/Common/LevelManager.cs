using System;
using System.Collections;
using EventSystems;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    private static LevelManager _instance;
    public static LevelManager Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject controllerObject = new GameObject("LevelManager");
                _instance = controllerObject.AddComponent<LevelManager>();
                DontDestroyOnLoad(controllerObject);
            }
            return _instance;
        }
    }
    public string currentLevel;
    private string lastPlayableLevel = "LevelTutorialScene";
    // Start is called before the first frame update
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        GameEventSystem.OnLevelChange += ChangeLevel;
        GameEventSystem.OnSaveGame += SaveGame;
        GameEventSystem.OnLoadGame += LoadGame;
        GameEventSystem.OnNewGame += NewGame;
        currentLevel = SceneManager.GetActiveScene().name;
    }

    private void NewGame(int obj)
    {
        lastPlayableLevel = "LevelTutorialScene";
        currentLevel = "LevelTutorialScene";
    }

    private void OnDisable()
    {
        GameEventSystem.OnLevelChange -= ChangeLevel;
        GameEventSystem.OnSaveGame -= SaveGame;
        GameEventSystem.OnLoadGame -= LoadGame;
        GameEventSystem.OnNewGame -= NewGame;
    }

    private void LoadGame(SaveData data)
    {
        switchScene(data.currentLevel);
    }

    private void SaveGame(SaveData data)
    {
        Debug.Log("current: " + currentLevel);
        data.currentLevel = lastPlayableLevel;
    }

    public void ChangeLevel(string levelName)
    {
        switchScene(levelName);
    }
    private void switchScene(string levelName)
    {
        StartCoroutine(LoadLevelAdditive(levelName));
    }
    private IEnumerator LoadLevelAdditive(string levelName)
    {
        // check for scene to ensure no duplicate loading
        if (SceneManager.GetSceneByName(levelName).isLoaded)
        {
            yield break;
        }
        // check so no Loading Screen occurs between level and menu
        if (!(levelName == "MenuBackground"))
        {
            UIController.Instance.LoadingTime();
        }
        AsyncOperation loadOp = SceneManager.LoadSceneAsync(levelName, LoadSceneMode.Additive);
        while (!loadOp.isDone)
            yield return null;
        // check because otherwise scenes didnt load properly sometimes
        while (!SceneManager.GetSceneByName(levelName).isLoaded)
        {
            yield return null;
        }
        SceneManager.UnloadSceneAsync(currentLevel);
        SceneManager.SetActiveScene(SceneManager.GetSceneByName(levelName));
        //unity for some reason decided that sometimes it will save the scene player came from and sometimes menu so to avoid that we add last playable level
        if (levelName != "MenuBackground")
        {
            lastPlayableLevel = levelName;
        }
        currentLevel = levelName;
        yield return null;
    }

    public int GetSceneId(string sceneName)
    {
        switch (sceneName)
        {
            case "LevelTutorialScene":
                return 0;
            case "Level1Scene":
                return 1;
            case "Level2Scene":
                return 2;
            case "Level3Scene":
                return 3;
            default:
                return -1;
        }
    }
}
