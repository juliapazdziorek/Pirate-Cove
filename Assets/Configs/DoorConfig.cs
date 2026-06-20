using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DoorConfigNamespace
{
    [CreateAssetMenu(menuName = "scriptable Objects/Door Config", fileName = "Door Config")]
    public class DoorConfig : ScriptableObject
    {
        public string level;
        public float price;
    }
}