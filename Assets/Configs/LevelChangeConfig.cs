using UnityEngine;
namespace LevelChanging
{
    [CreateAssetMenu(menuName = "scriptable Objects/Level Changing Config", fileName = "Level Changing Config")]
    public class LevelChangeConfig : ScriptableObject
    {
        public float cost;
        public string nextSceneName;
    }
}