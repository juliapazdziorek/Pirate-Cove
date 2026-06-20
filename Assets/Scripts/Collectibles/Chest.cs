using UnityEngine;
using ChestConfigNamespace;
using EventSystems;
using System.Collections;
using System;
public class Chest : MonoBehaviour
{
    public static event Action<string> OnChestInteraction;

    public ChestConfig settings;
    private string level;

    public GameObject mapObject;
    public float mapFlySpeed = 2f;
    public float mapFlyHeight = 2f;
    private bool isClosed;
    Animator mapAnimator;
    Animator chestAnimator;
    private int lvl;
    private bool inArea;
    public NewChestTooltip tooltip;
    void Awake()
    {
        inArea = false;
        mapAnimator = mapObject.GetComponent<Animator>();
        chestAnimator = GetComponent<Animator>();
        isClosed = true;
        level = settings.level;
        lvl = 0;
        switch (level)
        {
            case "Level1": lvl = 1; break;
            case "Level2": lvl = 2; break;
            case "Level3": lvl = 3; break;
            case "Level4": lvl = 0; break;
        }
        if (GameController.Instance.SavedMaps[lvl] == 1)
        {
            isClosed = false;
            chestAnimator.SetTrigger("Opened");
        }
        if (mapObject != null)
        {
            mapObject.SetActive(false);
        }
    }
    void Update()
    {
        if (Input.GetButtonDown("Interact"))
        {
            if (inArea)
            {
                if (GameController.Instance.Keys[level])
                {
                    OnChestInteraction?.Invoke(level);

                    isClosed = false;
                    chestAnimator.SetTrigger("Unlocking");
                    GameEventSystem.MapCollected(level);
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && isClosed)
        {
            inArea = true;
            tooltip.ShowTooltip();
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && isClosed)
        {
            inArea = false;
            tooltip.HideTooltip();
        }
    }
    public void ChestIsUnlocking()
    {
        tooltip.HideTooltip();
        chestAnimator.SetTrigger("Opened");
        StartCoroutine(MapAppear());
    }
    private IEnumerator MapAppear()
    {
        mapObject.SetActive(true);
        if (lvl == 1)
        {
            mapAnimator.SetTrigger("OutLevel1");
        }
        else if (lvl == 2)
        {
            mapAnimator.SetTrigger("OutLevel2");
        }
        else if (lvl == 3)
        {
            mapAnimator.SetTrigger("OutLevel3");
        }
        else
        {
            mapAnimator.SetTrigger("OutTutorial");
        }

        Vector3 startPos = mapObject.transform.position;
        Vector3 finishPos = startPos + Vector3.up * mapFlyHeight;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * mapFlySpeed;
            mapObject.transform.position = Vector3.Lerp(startPos, finishPos, t);
            yield return null;
        }
    }

}
