using UnityEngine;
namespace EnemyConfigNamespace
{
    [CreateAssetMenu(menuName = "scriptable Objects/Enemy Config", fileName = "Enemy Config")]
    public class EnemyConfig : ScriptableObject
    {
        [Header("Health")]
        public int maxHealth;
        [Header("CombatVariables")]
        public int damage;
        public float horizontalForce;
        public float verticalForce;
        public float _cooldown;
        public float speed;
        public float attackDuration;
        public float attackRange;
        public float chargeTime;
        public string detectionTag;
        public bool moveRandomly;
    }
}