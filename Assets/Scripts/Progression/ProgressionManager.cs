using System;
using System.Collections.Generic;
using UnityEngine;
using EternalEchoes.SaveSystem;

namespace EternalEchoes.Progression
{
    /// <summary>
    /// Manages persistent currency (Echo Shards), permanent upgrades, and weapon unlocks.
    /// </summary>
    public class ProgressionManager : MonoBehaviour
    {
        private readonly Dictionary<string, int> _upgradeLevels = new Dictionary<string, int>();
        private readonly HashSet<string> _unlockedEquipment = new HashSet<string>();

        public int EchoShards { get; private set; }
        public string EquippedWeaponId { get; private set; } = string.Empty;

        public event Action OnProgressionChanged;

        public void AddEchoShards(int amount)
        {
            if (amount <= 0) return;
            EchoShards += amount;
            OnProgressionChanged?.Invoke();
        }

        public int GetUpgradeLevel(string upgradeId)
        {
            return !string.IsNullOrEmpty(upgradeId) && _upgradeLevels.TryGetValue(upgradeId, out int lvl) ? lvl : 0;
        }

        public bool TryPurchaseUpgrade(PermanentUpgradeSO upgrade)
        {
            if (upgrade == null || string.IsNullOrEmpty(upgrade.UpgradeId)) return false;

            int currentLevel = GetUpgradeLevel(upgrade.UpgradeId);
            if (currentLevel >= upgrade.MaxLevel) return false;

            int cost = upgrade.GetCostForNextLevel(currentLevel);
            if (EchoShards < cost) return false;

            EchoShards -= cost;
            _upgradeLevels[upgrade.UpgradeId] = currentLevel + 1;
            OnProgressionChanged?.Invoke();
            return true;
        }

        public bool IsEquipmentUnlocked(EquipmentItemSO item)
        {
            if (item == null || string.IsNullOrEmpty(item.ItemId)) return false;
            return item.UnlockedByDefault || _unlockedEquipment.Contains(item.ItemId);
        }

        public bool TryUnlockEquipment(EquipmentItemSO item)
        {
            if (item == null || string.IsNullOrEmpty(item.ItemId)) return false;
            if (IsEquipmentUnlocked(item)) return false;
            if (EchoShards < item.UnlockCost) return false;

            EchoShards -= item.UnlockCost;
            _unlockedEquipment.Add(item.ItemId);
            OnProgressionChanged?.Invoke();
            return true;
        }

        public bool EquipWeapon(EquipmentItemSO item)
        {
            if (!IsEquipmentUnlocked(item)) return false;
            EquippedWeaponId = item.ItemId;
            OnProgressionChanged?.Invoke();
            return true;
        }

        public void ExportToSaveData(PersistentSaveData data)
        {
            if (data == null) return;

            data.EchoShards = EchoShards;
            data.EquippedWeaponId = EquippedWeaponId;

            data.UpgradeLevels.Clear();
            foreach (var kvp in _upgradeLevels)
            {
                data.UpgradeLevels.Add(new UpgradeLevelEntry { UpgradeId = kvp.Key, Level = kvp.Value });
            }

            data.UnlockedEquipmentIds.Clear();
            foreach (string id in _unlockedEquipment)
            {
                data.UnlockedEquipmentIds.Add(id);
            }
        }

        public void ImportFromSaveData(PersistentSaveData data)
        {
            _upgradeLevels.Clear();
            _unlockedEquipment.Clear();
            EchoShards = 0;
            EquippedWeaponId = string.Empty;

            if (data == null) return;

            EchoShards = Mathf.Max(0, data.EchoShards);
            EquippedWeaponId = data.EquippedWeaponId ?? string.Empty;

            if (data.UpgradeLevels != null)
            {
                foreach (var entry in data.UpgradeLevels)
                {
                    if (!string.IsNullOrEmpty(entry.UpgradeId))
                    {
                        _upgradeLevels[entry.UpgradeId] = Mathf.Max(0, entry.Level);
                    }
                }
            }

            if (data.UnlockedEquipmentIds != null)
            {
                foreach (string id in data.UnlockedEquipmentIds)
                {
                    if (!string.IsNullOrEmpty(id)) _unlockedEquipment.Add(id);
                }
            }

            OnProgressionChanged?.Invoke();
        }
    }
}
