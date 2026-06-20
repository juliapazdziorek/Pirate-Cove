using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SkullConfigNamespace
{
    [CreateAssetMenu(menuName = "scriptable Objects/Skull Config", fileName = "Skull Config")]
    public class SkullConfig : ScriptableObject
    {
        public string level;
    }
}
