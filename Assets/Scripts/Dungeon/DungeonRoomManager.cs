using System;
using System.Collections.Generic;
using UnityEngine;

namespace EternalEchoes.Dungeon
{
    /// <summary>
    /// Coordinates room-by-room dungeon progression and encounter activation.
    /// </summary>
    public class DungeonRoomManager : MonoBehaviour
    {
        [SerializeField] private EnemyPool _enemyPool;
        [SerializeField] private RoomEncounterController _encounterController;

        private readonly List<RoomNode> _rooms = new List<RoomNode>();
        private int _currentIndex = -1;

        public IReadOnlyList<RoomNode> Rooms => _rooms;
        public int CurrentRoomIndex => _currentIndex;
        public bool HasNextRoom => _currentIndex + 1 < _rooms.Count;
        public RoomNode CurrentRoom => (_currentIndex >= 0 && _currentIndex < _rooms.Count) ? _rooms[_currentIndex] : default;

        public event Action<RoomNode> OnRoomEntered;
        public event Action OnDungeonCompleted;

        public void Configure(EnemyPool enemyPool, RoomEncounterController encounterController)
        {
            _enemyPool = enemyPool;
            _encounterController = encounterController;
        }

        public void StartRun(DungeonLayoutConfigSO layout, int seed)
        {
            if (_enemyPool != null) _enemyPool.ReturnAll();
            _rooms.Clear();
            _rooms.AddRange(DungeonRunGenerator.Generate(layout, seed));
            _currentIndex = -1;

            if (_rooms.Count > 0)
            {
                AdvanceToNextRoom();
            }
        }

        public bool AdvanceToNextRoom()
        {
            if (!HasNextRoom)
            {
                OnDungeonCompleted?.Invoke();
                return false;
            }

            if (_enemyPool != null) _enemyPool.ReturnAll();

            _currentIndex++;
            RoomNode room = _rooms[_currentIndex];
            OnRoomEntered?.Invoke(room);

            if (_encounterController != null)
            {
                _encounterController.StartEncounter(room.Encounter, Vector2.zero);
            }

            return true;
        }
    }
}
