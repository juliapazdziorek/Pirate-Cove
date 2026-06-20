using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MapConfigNamespace
{
    [CreateAssetMenu(menuName = "scriptable Objects/Map Config", fileName = "Map Config")]
    public class MapConfig : ScriptableObject
    {
        public string level;
    }
}

