using System;
using System.Collections;
using EventSystems;
using PlayerConfigNamespace;
using UnityEngine;

public class EndShip : MonoBehaviour
{
    public bool inArea;
    public ShipAnimatorController ship;
    public GameObject frab;
    public GameObject player;
    private bool started;

    void Start()
    {
        if (frab != null)
            frab.SetActive(false);
    }
    void Update()
    {
        if (Input.GetButtonDown("Interact"))
        {
            if (inArea && !started)
            {
                StartCoroutine(startSailing());
                started = true;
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
        float duration = 6.5f;
        float speed = 3f;
        float elapsed = 0f;
        player.GetComponent<BasicPlayerMovement>().StopMovement();


        while (elapsed < duration)
        {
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
        UIController.Instance.EndGame();
        yield return new WaitForSeconds(1.5f);
        Camera cam = Camera.main;
        if (cam != null && frab != null && ship != null)
        {
            frab.SetActive(true);
            Vector3 frabPos = new Vector3(
                ship.transform.position.x,
                cam.transform.position.y + cam.orthographicSize + 10f,
                ship.transform.position.z);
            frab.transform.position = frabPos;
            Vector3 targetPos = new Vector3(
                player.transform.position.x,
                player.transform.position.y,
                player.transform.position.z
            );
            while (Vector3.Distance(frab.transform.position, targetPos) > 0.1f)
            {
                frab.transform.position = Vector3.MoveTowards(
                    frab.transform.position,
                    targetPos,
                    8f * Time.deltaTime);
                yield return null;
            }
            frab.GetComponent<Animator>().SetTrigger("Stand");
            GameEventSystem.ShowMessage(16);
            yield return new WaitForSeconds(0.5f);
        }
    }
}
