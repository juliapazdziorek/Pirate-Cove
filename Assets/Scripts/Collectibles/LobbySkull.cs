using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LobbySkull : MonoBehaviour
{

    public int levelId;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        if (GameController.Instance.SavedSkulls[levelId] == 1)
        {
            spriteRenderer.enabled = true;
        }
        else
        {
            spriteRenderer.enabled = false;
        }
    }
}

