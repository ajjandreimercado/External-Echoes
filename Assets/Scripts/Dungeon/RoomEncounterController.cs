using System;
using System.Collections.Generic;
using UnityEngine;
using EternalEchoes.Combat;
using EternalEchoes.Core;

namespace EternalEchoes.Dungeon
{
    /// <summary>
    /// Spawns an EncounterConfigSO wave from EnemyPool and signals when cleared.
    /// </summary>
    public class RoomEncounterController : MonoBehaviour
    {
        [SerializeField] private EnemyPool _enemyPool;
        [SerializeField] private GameEvent _onRoomClearedEvent;

        private readonly List<HealthComponent> _trackedEnemies = new List<HealthComponent>();
        private int _remainingEnemies;
        private bool _roomCleared;

        public int RemainingEnemies => _remainingEnemies;
        public bool IsRoomCleared => _roomCleared;

        public event Action OnRoomCleared;

        public void Configure(EnemyPool pool, GameEvent onRoomClearedEvent)
        {
            _enemyPool = pool;
            _onRoomClearedEvent = onRoomClearedEvent;
        }

        public void StartEncounter(EncounterConfigSO encounter, Vector2 roomOrigin)
        {
            ClearTracking();
            _roomCleared = false;

            if (encounter == null || encounter.Spawns.Count == 0 || _enemyPool == null)
            {
                MarkCleared();
                return;
            }

            foreach (var entry in encounter.Spawns)
            {
                if (entry.Prefab == null) continue;
                Vector3 pos = new Vector3(roomOrigin.x + entry.Offset.x, roomOrigin.y + entry.Offset.y, 0f);
                GameObject enemy = _enemyPool.Spawn(entry.Prefab, pos);
                if (enemy == null) continue;

                var health = enemy.GetComponent<HealthComponent>();
                if (health != null)
                {
                    health.OnDied += HandleEnemyDied;
                    _trackedEnemies.Add(health);
                    _remainingEnemies++;
                }
            }

            if (_remainingEnemies == 0)
            {
                MarkCleared();
            }
        }

        private void HandleEnemyDied()
        {
            if (_roomCleared) return;
            _remainingEnemies = Mathf.Max(0, _remainingEnemies - 1);
            if (_remainingEnemies == 0)
            {
                MarkCleared();
            }
        }

        private void MarkCleared()
        {
            if (_roomCleared) return;
            _roomCleared = true;
            ClearTracking();
            OnRoomCleared?.Invoke();
            if (_onRoomClearedEvent != null) _onRoomClearedEvent.Raise();
        }

        private void ClearTracking()
        {
            for (int i = 0; i < _trackedEnemies.Count; i++)
            {
                if (_trackedEnemies[i] != null)
                {
                    _trackedEnemies[i].OnDied -= HandleEnemyDied;
                }
            }
            _trackedEnemies.Clear();
            _remainingEnemies = 0;
        }

        private void OnDisable()
        {
            ClearTracking();
        }
    }
}
