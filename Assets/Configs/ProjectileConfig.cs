using UnityEngine;
namespace ProjectileConfigNamespace
{
    [CreateAssetMenu(menuName = "scriptable Objects/Projectile Config", fileName = "Projectile Config")]
    public class ProjectileConfig : ScriptableObject
    {
        [Header("CombatVariables")]
        public int damage;
        public float speed;

        [Header("Ground Detection")]
        public Vector2 boxSize = new Vector2(0.5f, 0.1f);
        public float castDistance = 0.57f;
    }
}