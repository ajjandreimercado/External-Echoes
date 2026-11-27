using System.Collections.Generic;
using UnityEngine;

namespace EternalEchoes.Enemies
{
    /// <summary>
    /// EnemyAI variant that holds at attack range and fires an EnemyProjectile after windup.
    /// Projectiles are pooled per caster and reused once they deactivate.
    /// </summary>
    public class RangedEnemyAI : EnemyAI
    {
        [SerializeField] private EnemyProjectile _projectilePrefab;
        [Header("Projectile [PLACEHOLDER]")]
        [Min(0.1f)] [SerializeField] private float _projectileSpeed = 7f;
        [Min(0.1f)] [SerializeField] private float _projectileLifetime = 2.5f;

        private readonly List<EnemyProjectile> _pool = new List<EnemyProjectile>();

        protected override bool HoldsRange => true;

        public void ConfigureProjectile(EnemyProjectile prefab, float speed, float lifetime)
        {
            _projectilePrefab = prefab;
            _projectileSpeed = speed;
            _projectileLifetime = lifetime;
        }

        protected override void ExecuteAttack(Transform target, float dist, Vector2 toTarget)
        {
            if (_projectilePrefab == null) return;
            Vector2 dir = dist > 0.001f ? toTarget / dist : Vector2.down;
            GetProjectile().Launch(transform.position, dir, _projectileSpeed, Stats.AttackDamage, _projectileLifetime, gameObject);
        }

        private EnemyProjectile GetProjectile()
        {
            foreach (var p in _pool)
            {
                if (p != null && !p.gameObject.activeSelf) return p;
            }

            var created = Instantiate(_projectilePrefab);
            _pool.Add(created);
            return created;
        }
    }
}
