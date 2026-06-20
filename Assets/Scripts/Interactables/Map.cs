using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using EventSystems;
using MapConfigNamespace;

public class Map : MonoBehaviour
{
    public MapConfig settings;
    private string level;
    void Awake()
    {
        level = settings.level;
        if (GameController.Instance.SavedMaps[0] == 1 && level == "Level4")
        {
            gameObject.SetActive(true);
        }
        else if (GameController.Instance.SavedMaps[1] == 1 && level == "Level1")
        {
            gameObject.SetActive(true);
        }
        else if (GameController.Instance.SavedMaps[2] == 1 && level == "Level2")
        {
            gameObject.SetActive(true);
        }
        else if (GameController.Instance.SavedMaps[3] == 1 && level == "Level3")
        {
            gameObject.SetActive(true);
        }
        else
        {
            gameObject.SetActive(false);
        }

    }

}
