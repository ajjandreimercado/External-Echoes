using UnityEngine;
using EternalEchoes.Combat;

namespace EternalEchoes.Enemies
{
    /// <summary>
    /// Linear projectile fired by ranged enemies against IDamageable targets.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class EnemyProjectile : MonoBehaviour
    {
        private Vector2 _velocity;
        private float _damage;
        private float _remainingLifetime;
        private GameObject _owner;

        public bool IsActive => gameObject.activeSelf && _remainingLifetime > 0f;

        private void Awake()
        {
            var col = GetComponent<Collider2D>();
            if (col != null) col.isTrigger = true;
        }

        private void Update()
        {
            StepProjectile(Time.deltaTime);
        }

        public void Launch(Vector2 origin, Vector2 direction, float speed, float damage, float lifetime, GameObject owner)
        {
            transform.position = origin;
            _velocity = (direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.down) * speed;
            _damage = damage;
            _remainingLifetime = lifetime;
            _owner = owner;
            gameObject.SetActive(true);
        }

        public void StepProjectile(float deltaTime)
        {
            if (_remainingLifetime <= 0f) return;

            transform.position += (Vector3)(_velocity * deltaTime);
            _remainingLifetime -= deltaTime;
            if (_remainingLifetime <= 0f)
            {
                gameObject.SetActive(false);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other == null || other.gameObject == _owner) return;
            var damageable = other.GetComponentInParent<IDamageable>();
            if (damageable == null || !damageable.IsAlive) return;

            damageable.TakeDamage(new DamageInfo(_damage, _velocity.normalized * 2f, transform.position));
            _remainingLifetime = 0f;
            gameObject.SetActive(false);
        }
    }
}
