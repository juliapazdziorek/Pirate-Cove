using System.Collections;
using EventSystems;
using SaveSystem;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIController : MonoBehaviour
{
    private static UIController _instance;
    public static UIController Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject controllerObject = new GameObject("UIController");
                _instance = controllerObject.AddComponent<UIController>();
                DontDestroyOnLoad(controllerObject);
            }
            return _instance;
        }
    }

    [Header("Panels")]
    public GameObject MainMenuPanel;
    public GameObject CreditsPanel;
    public GameObject PausePanel;
    public GameObject ControlsPanel;
    public GameObject YouSurePanel;
    public GameObject LoadingPanel;
    public GameObject HUDPanel;
    public GameObject PlayPanel;
    public GameObject StartGamePanel;
    private GameObject _LastPanel;
    public GameObject endPanel;
    private bool inStartGame;
    private bool browsingMenu;
    private int _mode;
    public float potionsBar;
    public bool canGoToLobby = true;
    public bool strengthLast;
    public bool potionFinished;
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        potionsBar = 1f;
        _instance = this;
        DontDestroyOnLoad(gameObject);
        LevelManager.Instance.enabled = true;
    }
    private void Start()
    {
        if (SceneManager.GetActiveScene().name == "MenuBackground")
        {
            StartGame();
        }
        else
        {
            ShowHUD();
        }

    }
    public void Update()
    {
        if (inStartGame)
        {
            if (Input.anyKeyDown)
            {
                BackMenu();
                inStartGame = false;
            }
        }
        else if (browsingMenu)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                SetActivePanel(_LastPanel);
                browsingMenu = false;
            }
        }
    }
    public void LoadingTime()
    {
        StartCoroutine(StartLoading());
    }
    private void StartGame()
    {
        inStartGame = true;
        SetActivePanel(StartGamePanel);
    }
    private IEnumerator StartLoading()
    {
        SetActivePanel(LoadingPanel);
        yield return new WaitForSeconds(0.75f);
        SetActivePanel(HUDPanel);
    }
    public void ShowHUD()
    {
        if (SceneManager.GetActiveScene().name != "MenuBackground")
        {
            SetActivePanel(HUDPanel);
        }
    }

    public void ShowPause()
    {
        SetActivePanel(PausePanel);
        Time.timeScale = 0f;
    }
    public void HidePause()
    {
        SetActivePanel(HUDPanel);
        Time.timeScale = 1f;
    }
    public void ShowMenu()
    {
        SetActivePanel(MainMenuPanel);
        SimpleSaveSystem.SaveXML();
        browsingMenu = false;
    }
    public void BackMenu()
    {
        SetActivePanel(MainMenuPanel);
        browsingMenu = false;
    }
    public void ShowControls()
    {
        browsingMenu = true;
        SetActivePanel(ControlsPanel);
        _LastPanel = PausePanel;
    }
    public void BackControls()
    {
        StartCoroutine(BackFromControls());
    }
    public void ShowCredits()
    {
        browsingMenu = true;
        SetActivePanel(CreditsPanel);
        _LastPanel = MainMenuPanel;
    }
    public void ShowLoading()
    {
        SetActivePanel(LoadingPanel);
    }
    public void ShowPlayGame()
    {
        browsingMenu = true;
        SetActivePanel(PlayPanel);
        GameEventSystem.UIRefresh();
    }
    public void DeleteSave(int index)
    {
        GameEventSystem.DeleteGame(index);
    }
    public void PlayGame(int index)
    {
        GameEventSystem.SavedGameSelected(index);
    }
    public void NewGame(int index)
    {
        switch (index)
        {
            case 1:
                GameController.Instance.fileName = "save1";
                break;
            case 2:
                GameController.Instance.fileName = "save2";
                break;
            case 3:
                GameController.Instance.fileName = "save3";
                break;
        }
        browsingMenu = false;
        GameController.Instance.InitializeData();
        SimpleSaveSystem.SaveXML();
        LevelManager.Instance.ChangeLevel("LevelTutorialScene");
        SetActivePanel(HUDPanel);
        Time.timeScale = 1f;
    }
    private void GoToLobby()
    {
        if (LevelManager.Instance != null)
        {
            if (canGoToLobby)
            {
                LevelManager.Instance.ChangeLevel("Lobby");
                SetActivePanel(HUDPanel);
                Time.timeScale = 1f;
            }
        }
    }
    public void LoadGame(int index)
    {
        browsingMenu = false;
        switch (index)
        {
            case 1:
                GameController.Instance.fileName = "save1";
                break;
            case 2:
                GameController.Instance.fileName = "save2";
                break;
            case 3:
                GameController.Instance.fileName = "save3";
                break;
        }
        SimpleSaveSystem.LoadXML();
        Time.timeScale = 1f;
        SetActivePanel(HUDPanel);
    }
    public void ShowYouSure(int index)
    {
        _mode = index;
        switch (index)
        {
            case 0:
                _LastPanel = PausePanel;
                break;
            case 4:
                _LastPanel = MainMenuPanel;
                break;
            case 5:
                _LastPanel = PausePanel;
                break;
            default:
                _LastPanel = PlayPanel;
                break;
        }
        SetActivePanel(YouSurePanel);
    }
    public void YouSure()
    {
        switch (_mode)
        {
            case 0: // go to menu
                SimpleSaveSystem.SaveXML();
                LevelManager.Instance.ChangeLevel("MenuBackground");
                SetActivePanel(MainMenuPanel);
                Time.timeScale = 1f;
                break;
            case 1: // delete save 1
                _LastPanel = MainMenuPanel;
                GameController.Instance.fileName = "save1";
                GameEventSystem.DeleteSave(1);
                SetActivePanel(PlayPanel);
                break;
            case 2: // delete save 2
                _LastPanel = MainMenuPanel;
                GameController.Instance.fileName = "save2";
                GameEventSystem.DeleteSave(2);
                SetActivePanel(PlayPanel);
                break;
            case 3: // delete save 3
                _LastPanel = MainMenuPanel;
                GameController.Instance.fileName = "save3";
                GameEventSystem.DeleteSave(3);
                SetActivePanel(PlayPanel);
                break;
            case 4: // wyjscie z gry
                Application.Quit();
                break;
            case 5:
                GoToLobby();
                break;
        }
    }
    public void NotSure()
    {
        SetActivePanel(_LastPanel);
    }
    public void EndGame()
    {
        SetActivePanel(endPanel);
    }
    private void SetActivePanel(GameObject activePanel)
    {
        HUDPanel.SetActive(activePanel == HUDPanel);
        PausePanel.SetActive(activePanel == PausePanel);
        MainMenuPanel.SetActive(activePanel == MainMenuPanel);
        CreditsPanel.SetActive(activePanel == CreditsPanel);
        ControlsPanel.SetActive(activePanel == ControlsPanel);
        YouSurePanel.SetActive(activePanel == YouSurePanel);
        LoadingPanel.SetActive(activePanel == LoadingPanel);
        PlayPanel.SetActive(activePanel == PlayPanel);
        StartGamePanel.SetActive(activePanel == StartGamePanel);
        endPanel.SetActive(activePanel == endPanel);
    }
    private IEnumerator BackFromControls()
    {
        yield return new WaitForSecondsRealtime(0.05f);
        SetActivePanel(PausePanel);
    }
}
