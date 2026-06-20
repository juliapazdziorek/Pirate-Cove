using UnityEngine;
namespace FallingPlatforms
{
    [CreateAssetMenu(menuName = "scriptable Objects/Falling Platform Config", fileName = "Falling Platform Config")]
    public class FallingPlatformConfig : ScriptableObject
    {
        public float waitTime;
        public float vanishingTime;
        public float missingTime;
        public float reappearingTime;
    }
}

