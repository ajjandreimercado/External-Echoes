using System;
using UnityEngine;
using EternalEchoes.Core;
using EternalEchoes.Dungeon;

namespace EternalEchoes.Roguelite
{
    public enum ExpeditionState
    {
        Inactive,
        Active,
        Victory,
        Defeat
    }

    /// <summary>
    /// Coordinates expedition start, room rewards, and clean run state reset on death/victory.
    /// </summary>
    public class ExpeditionManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private DungeonRoomManager _roomManager;
        [SerializeField] private RoomEncounterController _encounterController;
        [SerializeField] private EnemyPool _enemyPool;
        [SerializeField] private RunUpgradeTracker _upgradeTracker;
        [SerializeField] private FloatVariable _runCurrency;

        [Header("Rewards [PLACEHOLDER]")]
        [SerializeField] private float _combatClearReward = 15f;
        [SerializeField] private float _bossClearReward = 35f;

        public ExpeditionState State { get; private set; } = ExpeditionState.Inactive;
        public float CurrentRunCurrency => _runCurrency != null ? _runCurrency.Value : 0f;

        public event Action<bool> OnExpeditionEnded;

        public void Configure(
            DungeonRoomManager roomManager,
            RoomEncounterController encounterController,
            EnemyPool enemyPool,
            RunUpgradeTracker upgradeTracker,
            FloatVariable runCurrency)
        {
            Unsubscribe();
            _roomManager = roomManager;
            _encounterController = encounterController;
            _enemyPool = enemyPool;
            _upgradeTracker = upgradeTracker;
            _runCurrency = runCurrency;
            Subscribe();
        }

        private void OnEnable() => Subscribe();
        private void OnDisable() => Unsubscribe();

        public void StartExpedition(DungeonLayoutConfigSO layout, int seed)
        {
            ResetRunState();
            State = ExpeditionState.Active;
            if (_roomManager != null) _roomManager.StartRun(layout, seed);
        }

        public void HandleRoomCleared()
        {
            if (State != ExpeditionState.Active || _roomManager == null) return;

            RoomNode room = _roomManager.CurrentRoom;
            float reward = room.Type == RoomType.MiniBoss ? _bossClearReward :
                           room.Type == RoomType.Combat ? _combatClearReward : 0f;
            if (reward > 0f && _runCurrency != null) _runCurrency.ApplyChange(reward);

            _roomManager.AdvanceToNextRoom();
        }

        public void HandlePlayerDied() => EndExpedition(victory: false);

        private void HandleDungeonCompleted() => EndExpedition(victory: true);

        private void EndExpedition(bool victory)
        {
            if (State != ExpeditionState.Active) return;

            State = victory ? ExpeditionState.Victory : ExpeditionState.Defeat;
            ResetRunState();
            OnExpeditionEnded?.Invoke(victory);
        }

        private void ResetRunState()
        {
            if (_enemyPool != null) _enemyPool.ReturnAll();
            if (_upgradeTracker != null) _upgradeTracker.ClearRunUpgrades();
            if (_runCurrency != null) _runCurrency.SetValue(0f);
        }

        private void Subscribe()
        {
            if (_encounterController != null) _encounterController.OnRoomCleared += HandleRoomCleared;
            if (_roomManager != null) _roomManager.OnDungeonCompleted += HandleDungeonCompleted;
        }

        private void Unsubscribe()
        {
            if (_encounterController != null) _encounterController.OnRoomCleared -= HandleRoomCleared;
            if (_roomManager != null) _roomManager.OnDungeonCompleted -= HandleDungeonCompleted;
        }
    }
}
