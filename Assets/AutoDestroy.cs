using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class AutoDestroy : MonoBehaviour
{
    public float lifetime = 0.5f; // dopasuj do długości klipu
    void Start() => Destroy(gameObject, lifetime);
}
