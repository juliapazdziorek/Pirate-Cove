using EventSystems;
using UnityEngine;
using System.IO;
using UnityEngine.UI;

public class PlayMenuController : MonoBehaviour
{

    [Header("Button Image References")]
    public Image button1;
    public Image button2;
    public Image button3;
    public Image saveButton1;
    public Image saveButton2;
    public Image savebutton3;
    [Header("Sprites")]
    public Sprite buttonON;
    public Sprite buttonOFF;
    [Header("Save Names References")]
    public Sprite save1;
    public Sprite save2;
    public Sprite save3;
    public Sprite newGame;
    public bool saved1;
    public bool saved2;
    public bool saved3;
    void OnEnable()
    {
        GameEventSystem.OnUIRefresh += Refresh;
        GameEventSystem.OnNewGame += NewGame;
        GameEventSystem.OnSavedGameSelected += SavedGameSelected;
        GameEventSystem.OnDeleteGame += DeleteGame;
        GameEventSystem.OnDeleteSave += DeletedSave;
        Refresh();
    }
    void OnDisable()
    {
        GameEventSystem.OnUIRefresh -= Refresh;
        GameEventSystem.OnNewGame -= NewGame;
        GameEventSystem.OnSavedGameSelected -= SavedGameSelected;
    }

    private void DeleteGame(int index)
    {
        switch (index)
        {
            case 1:
                if (saved1 == true)
                {
                    UIController.Instance.ShowYouSure(1);
                }
                break;
            case 2:
                if (saved2 == true)
                {
                    UIController.Instance.ShowYouSure(2);
                }
                break;
            case 3:
                if (saved3 == true)
                {
                    UIController.Instance.ShowYouSure(3);
                }
                break;
        }
    }

    private void SavedGameSelected(int index)
    {
        switch (index)
        {
            case 1:
                GameController.Instance.fileName = "save1";
                if (saved1)
                {
                    UIController.Instance.LoadGame(1);
                }
                else
                {
                    UIController.Instance.NewGame(1);
                }
                break;
            case 2:
                GameController.Instance.fileName = "save2";
                if (saved2)
                {
                    UIController.Instance.LoadGame(2);
                }
                else
                {
                    UIController.Instance.NewGame(2);
                }
                break;
            case 3:
                GameController.Instance.fileName = "save3";
                if (saved3)
                {
                    UIController.Instance.LoadGame(3);
                }
                else
                {
                    UIController.Instance.NewGame(3);
                }
                break;
        }
    }

    private void NewGame(int index)
    {
        UIController.Instance.NewGame(index);
    }
    private void DeletedSave(int index)
    {
        switch (index)
        {

            case 1:
                if (File.Exists("save1.xml"))
                {
                    File.Delete("save1.xml");
                }
                break;
            case 2:
                if (File.Exists("save2.xml"))
                {
                    File.Delete("save2.xml");
                }
                break;
            case 3:
                if (File.Exists("save3.xml"))
                {
                    File.Delete("save3.xml");
                }
                break;
        }
        Refresh();
    }
    private void Refresh()
    {
        if (File.Exists("save1.xml"))
        {
            saved1 = true;
            button1.sprite = buttonON;
            saveButton1.sprite = save1;
        }
        else
        {
            saved1 = false;
            button1.sprite = buttonOFF;
            saveButton1.sprite = newGame;
        }
        if (File.Exists("save2.xml"))
        {
            saved2 = true;
            button2.sprite = buttonON;
            saveButton2.sprite = save2;
        }
        else
        {
            saved2 = false;
            button2.sprite = buttonOFF;
            saveButton2.sprite = newGame;
        }
        if (File.Exists("save3.xml"))
        {
            saved3 = true;
            button3.sprite = buttonON;
            savebutton3.sprite = save3;
        }
        else
        {
            saved3 = false;
            button3.sprite = buttonOFF;
            savebutton3.sprite = newGame;
        }
    }
}
