using System;
using System.Collections.Generic;
using UnityEngine;

namespace PlayerConfigNamespace
{
    [CreateAssetMenu(menuName = "scriptable Objects/Player Config", fileName = "Player config")]
    public class PlayerConfig : ScriptableObject
    {
        [Header("Movement")]
        public float speed = 10f;
        public float maxSpeed = 10f;
        public float decceleration = 0.3f;

        [Header("Jump")]
        public float jumpForce = 8f;
        public float jumpCooldown = 0.02f;
        public bool allowDoubleJump = true;
        public float coyoteTimeDuration = 0.08f;

        [Header("Ground Detection")]
        public Vector2 boxSize = new Vector2(0.5f, 0.1f);
        public float castDistance = 0.57f;
        public LayerMask groundLayer;

        [Header("Health")]
        public int maxHealth = 100;
        public float damageCooldown = 0.3f;

        [Header("Collectibles")]
        public float money = 0f;
        public int skullCounter = 0;
        public Dictionary<String, bool> keys = new Dictionary<string, bool>();
        public Dictionary<String, bool> chests = new Dictionary<string, bool>();
        public int healthPotions = 0;
        public int strengthPotions = 0;
        public int jumpPotions = 0;
        public int maps = 0;

        [Header("Combat")]
        public float attackRange = 0.8f;
        public int attackDamage = 20;
        public float attackCooldown = 0.5f;

    }
}