using UnityEngine;
namespace KeyConfigNamespace
{
    [CreateAssetMenu(menuName = "scriptable Objects/Level Key Config", fileName = "Key Config")]
    public class KeyConfig : ScriptableObject
    {
        public string level;
    }
}

