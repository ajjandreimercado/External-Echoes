using UnityEngine;
using EternalEchoes.Combat;
using EternalEchoes.Dungeon;
using EternalEchoes.Roguelite;

namespace EternalEchoes.UI
{
    /// <summary>
    /// Bootstraps a live ExpeditionManager run in GameScene and bridges room clears / death to UI views.
    /// </summary>
    public class GameSceneRunBootstrap : MonoBehaviour
    {
        [Header("Run Systems")]
        [SerializeField] private ExpeditionManager _expeditionManager;
        [SerializeField] private DungeonRoomManager _roomManager;
        [SerializeField] private RunUpgradeTracker _upgradeTracker;
        [SerializeField] private DungeonLayoutConfigSO _layout;
        [SerializeField] private RunUpgradeSO[] _upgradePool;

        [Header("Player & UI")]
        [SerializeField] private HealthComponent _playerHealth;
        [SerializeField] private UpgradeSelectionUIView _upgradeUI;
        [SerializeField] private ExpeditionEndUIView _endUI;

        private int _roomsCleared;

        public void Configure(
            ExpeditionManager expeditionManager,
            DungeonRoomManager roomManager,
            RunUpgradeTracker upgradeTracker,
            DungeonLayoutConfigSO layout,
            RunUpgradeSO[] upgradePool,
            HealthComponent playerHealth,
            UpgradeSelectionUIView upgradeUI,
            ExpeditionEndUIView endUI)
        {
            _expeditionManager = expeditionManager;
            _roomManager = roomManager;
            _upgradeTracker = upgradeTracker;
            _layout = layout;
            _upgradePool = upgradePool;
            _playerHealth = playerHealth;
            _upgradeUI = upgradeUI;
            _endUI = endUI;
        }

        private void OnEnable()
        {
            if (_playerHealth != null) _playerHealth.OnDied += HandlePlayerDied;
            if (_roomManager != null) _roomManager.OnRoomEntered += HandleRoomEntered;
            if (_expeditionManager != null) _expeditionManager.OnExpeditionEnded += HandleExpeditionEnded;
        }

        private void OnDisable()
        {
            if (_playerHealth != null) _playerHealth.OnDied -= HandlePlayerDied;
            if (_roomManager != null) _roomManager.OnRoomEntered -= HandleRoomEntered;
            if (_expeditionManager != null) _expeditionManager.OnExpeditionEnded -= HandleExpeditionEnded;
        }

        private void Start()
        {
            Time.timeScale = 1f;
            _roomsCleared = 0;

            // Deactivate pre-placed starter test skeletons so EnemyPool owns the live encounter waves cleanly.
            foreach (string starterName in new[] { "SkeletonSentinel_1", "SkeletonSentinel_2" })
            {
                var starter = GameObject.Find(starterName);
                if (starter != null) starter.SetActive(false);
            }

            if (_expeditionManager != null && _layout != null)
            {
                int seed = System.Environment.TickCount;
                _expeditionManager.StartExpedition(_layout, seed);
            }
        }

        private void HandleRoomEntered(RoomNode room)
        {
            // After clearing room 0 (and subsequent rooms), offer 3 random RunUpgradeSO cards before fighting the new wave.
            if (room.Index <= 0) return;
            _roomsCleared = room.Index;

            if (_upgradeUI == null || _upgradePool == null || _upgradePool.Length == 0) return;
            var choices = UpgradeSelector.PickDistinctChoices(_upgradePool, 3);
            _upgradeUI.ShowChoices(choices, ApplyChosenUpgrade);
        }

        private void ApplyChosenUpgrade(RunUpgradeSO chosen)
        {
            if (chosen == null) return;
            _upgradeTracker?.ApplyUpgrade(chosen);

            if (chosen.StatType == UpgradeStatType.MaxHealth && _playerHealth != null)
            {
                _playerHealth.SetMaxHealth(_playerHealth.MaxHealth + chosen.BonusAmount, reset: false);
                _playerHealth.Heal(chosen.BonusAmount);
            }
        }

        private void HandlePlayerDied()
        {
            _expeditionManager?.HandlePlayerDied();
        }

        private void HandleExpeditionEnded(bool victory)
        {
            if (victory && _roomManager != null) _roomsCleared = _roomManager.Rooms.Count;
            _endUI?.Show(victory, _roomsCleared);
        }
    }
}
