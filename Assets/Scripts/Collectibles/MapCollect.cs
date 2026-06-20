using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapCollect : MonoBehaviour
{
    public void MapDisappear()
    {
        StartCoroutine(WaitFor());
    }
    public void MapDestroy()
    {
        Destroy(gameObject);

    }
    private IEnumerator WaitFor()
    {
        yield return new WaitForSeconds(0.8f);

        GetComponent<Animator>().SetTrigger("Disappear");
    }

}
