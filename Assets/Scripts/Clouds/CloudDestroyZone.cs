using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class CloudDestroyZone : MonoBehaviour
{
    [Header("Czy usuwać całkowicie (Destroy), czy tylko wyłączać (SetActive=false)?")]
    public bool destroyCompletely = false;

    private void Awake()
    {
        // upewniamy się, że collider jest ustawiony jako trigger
        var col = GetComponent<BoxCollider2D>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // sprawdzamy, czy obiekt to chmura (ma CloudMover
        if (other.tag == "Cloud")
        {
            if (destroyCompletely)
                Destroy(other.gameObject);
            else
            {
                //Debug.Log("nie ma taga popraw");
                other.gameObject.SetActive(false);
            }

        }
        else
        {
            //Debug.Log(" wtf");
        }
    }

    // dla lepszej widoczności w edytorze
    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(1f, 0.4f, 0.4f, 0.4f);
        var col = GetComponent<BoxCollider2D>();
        if (col != null)
            Gizmos.DrawCube(transform.position + (Vector3)col.offset, col.size);
    }
}