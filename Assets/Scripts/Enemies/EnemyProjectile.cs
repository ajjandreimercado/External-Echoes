using UnityEngine;
using EternalEchoes.Combat;

namespace EternalEchoes.Enemies
{
    /// <summary>
    /// Straight-line enemy projectile. Damages the first non-enemy IDamageable it touches,
    /// then deactivates (also on lifetime expiry) so its owner can reuse it.
    /// </summary>
    public class EnemyProjectile : MonoBehaviour
    {
        [SerializeField] private float _knockback = 3f;

        private float _speed;
        private float _damage;
        private float _lifeRemaining;
        private GameObject _owner;

        public Vector2 Direction { get; private set; }

        public void Launch(Vector2 origin, Vector2 direction, float speed, float damage, float lifetime, GameObject owner)
        {
            transform.position = origin;
            Direction = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.down;
            _speed = speed;
            _damage = damage;
            _lifeRemaining = lifetime;
            _owner = owner;
            gameObject.SetActive(true);
        }

        private void Update() => StepProjectile(Time.deltaTime);

        public void StepProjectile(float deltaTime)
        {
            transform.position += (Vector3)(Direction * (_speed * deltaTime));
            _lifeRemaining -= deltaTime;
            if (_lifeRemaining <= 0f) gameObject.SetActive(false);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other == null) return;
            if (TryHit(other.gameObject)) return;
            // Solid environment geometry (walls, pillars) blocks projectiles; triggers (portals, pickups) do not.
            if (!other.isTrigger && other.gameObject != _owner && other.GetComponentInParent<EnemyAI>() == null)
            {
                gameObject.SetActive(false);
            }
        }

        /// <summary>Returns true if the target took damage (projectile is then spent).</summary>
        public bool TryHit(GameObject target)
        {
            if (!gameObject.activeSelf || target == _owner) return false;
            if (target.GetComponentInParent<EnemyAI>() != null) return false;

            var damageable = target.GetComponentInParent<IDamageable>();
            if (damageable == null || !damageable.IsAlive) return false;

            damageable.TakeDamage(new DamageInfo(_damage, Direction * _knockback, transform.position));
            gameObject.SetActive(false);
            return true;
        }
    }
}
