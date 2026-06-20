using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D), typeof(Animator), typeof(Rigidbody2D))]
public class FlagCheckpoint : MonoBehaviour
{
    public string playerTag = "Player";
    public string raiseTrigger = "Raise";

    bool activated;
    Animator anim;

    void Awake()
    {
        anim = GetComponent<Animator>();
        var rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (activated) return;
        if (!other.CompareTag(playerTag)) return;

        anim.SetBool(raiseTrigger, true);
        activated = true;

         }
}