using System;
using System.Collections.Generic;
using UnityEngine;

namespace EternalEchoes.Roguelite
{
    /// <summary>
    /// Tracks temporary run-only upgrades in memory and clears them on expedition end.
    /// </summary>
    public class RunUpgradeTracker : MonoBehaviour
    {
        private readonly List<RunUpgradeSO> _activeUpgrades = new List<RunUpgradeSO>();
        private readonly Dictionary<UpgradeStatType, float> _statTotals = new Dictionary<UpgradeStatType, float>();

        public IReadOnlyList<RunUpgradeSO> ActiveUpgrades => _activeUpgrades;

        public event Action<RunUpgradeSO> OnUpgradeApplied;
        public event Action OnUpgradesCleared;

        public void ApplyUpgrade(RunUpgradeSO upgrade)
        {
            if (upgrade == null) return;
            _activeUpgrades.Add(upgrade);
            _statTotals.TryGetValue(upgrade.StatType, out float current);
            _statTotals[upgrade.StatType] = current + upgrade.BonusAmount;
            OnUpgradeApplied?.Invoke(upgrade);
        }

        public float GetTotalBonus(UpgradeStatType statType)
        {
            return _statTotals.TryGetValue(statType, out float total) ? total : 0f;
        }

        public void ClearRunUpgrades()
        {
            _activeUpgrades.Clear();
            _statTotals.Clear();
            OnUpgradesCleared?.Invoke();
        }
    }
}
