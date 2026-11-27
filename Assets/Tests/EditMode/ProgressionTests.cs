using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Progression;
using EternalEchoes.SaveSystem;

namespace EternalEchoes.Tests.EditMode
{
    public class ProgressionTests
    {
        [Test]
        public void ProgressionManager_PurchasesUpgradesUnlocksWeapons_AndExportsToSave()
        {
            var vitality = AssetDatabase.LoadAssetAtPath<PermanentUpgradeSO>("Assets/ScriptableObjects/Upgrades/Perm_Vitality.asset");
            var echoBlade = AssetDatabase.LoadAssetAtPath<EquipmentItemSO>("Assets/ScriptableObjects/Items/Weapon_EchoBlade.asset");
            Assert.NotNull(vitality);
            Assert.NotNull(echoBlade);

            var go = new GameObject("ProgressionHost");
            var mgr = go.AddComponent<ProgressionManager>();

            // Cannot purchase with 0 shards
            Assert.IsFalse(mgr.TryPurchaseUpgrade(vitality));
            Assert.IsFalse(mgr.TryUnlockEquipment(echoBlade));
            Assert.IsFalse(mgr.EquipWeapon(echoBlade));

            // Add 100 shards -> purchase level 1 (cost 20) + unlock Echo Blade (cost 50) -> 30 left
            mgr.AddEchoShards(100);
            Assert.IsTrue(mgr.TryPurchaseUpgrade(vitality));
            Assert.AreEqual(1, mgr.GetUpgradeLevel(vitality.UpgradeId));
            Assert.AreEqual(80, mgr.EchoShards);

            Assert.IsTrue(mgr.TryUnlockEquipment(echoBlade));
            Assert.IsTrue(mgr.IsEquipmentUnlocked(echoBlade));
            Assert.AreEqual(30, mgr.EchoShards);
            Assert.IsTrue(mgr.EquipWeapon(echoBlade));
            Assert.AreEqual("wpn_echo_blade", mgr.EquippedWeaponId);

            // Export & Import round-trip
            var save = new PersistentSaveData();
            mgr.ExportToSaveData(save);

            var go2 = new GameObject("ProgressionHost2");
            var mgr2 = go2.AddComponent<ProgressionManager>();
            mgr2.ImportFromSaveData(save);

            Assert.AreEqual(30, mgr2.EchoShards);
            Assert.AreEqual(1, mgr2.GetUpgradeLevel(vitality.UpgradeId));
            Assert.IsTrue(mgr2.IsEquipmentUnlocked(echoBlade));
            Assert.AreEqual("wpn_echo_blade", mgr2.EquippedWeaponId);

            Object.DestroyImmediate(go);
            Object.DestroyImmediate(go2);
        }
    }
}
