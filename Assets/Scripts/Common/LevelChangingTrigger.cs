using UnityEngine;
using UnityEngine.SceneManagement;
using LevelChanging;
using EventSystems;
using System.Collections;
using PlayerConfigNamespace;
using System;
public class LevelChangingTrigger : MonoBehaviour
{
    [SerializeField] private string nextSceneName;
    [SerializeField] private float cost;
    public ShipAnimatorController ship;
    public LevelChangeConfig settings;
    private string currentLevel;
    private bool inArea;
    public GameObject player;
    private bool sailed;
    void Awake()
    {
        cost = settings.cost;
        nextSceneName = settings.nextSceneName;
    }
    void Update()
    {
        if (Input.GetButtonDown("Interact"))
        {
            if (inArea && !sailed)
            {
                currentLevel = SceneManager.GetActiveScene().name;
                if (currentLevel == "LevelTutorialScene")
                {
                    if (GameController.Instance.Money >= 3)
                    {
                        sailed = true;
                        StartCoroutine(startSailing());
                    }
                }
                else
                {
                    sailed = true;
                    StartCoroutine(startSailing());
                }
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            inArea = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            inArea = false;
        }
    }
    private IEnumerator startSailing()
    {
        ship.sail.SetTrigger("Sail");
        float duration = 5f;
        float speed = 3f;
        float elapsed = 0f;
        bool triggered = false;
        GameEventSystem.CutScene();
        while (elapsed < duration)
        {
            if (!triggered)
            {
                triggered = true;
            }
            elapsed += Time.deltaTime;

            if (player != null)
            {
                player.transform.position += Vector3.right * speed * Time.deltaTime;
            }
            if (ship != null)
            {
                ship.transform.position += Vector3.right * speed * Time.deltaTime;
            }
            yield return null;
        }
        GameEventSystem.FinishCutScene();
        GameEventSystem.FinishedLevel(currentLevel);
        LevelManager.Instance.ChangeLevel(nextSceneName);
    }
}
