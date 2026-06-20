using UnityEngine;
using UnityEngine.Serialization;

namespace PotionsConfigNamespace
{
    [CreateAssetMenu(menuName = "scriptable Objects/Potions Config", fileName = "Potions Config")]
    public class PotionsConfig : ScriptableObject
    {
        public string type;
        public float price;
    }
}


