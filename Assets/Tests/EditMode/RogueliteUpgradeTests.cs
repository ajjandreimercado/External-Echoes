using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using EternalEchoes.Roguelite;

namespace EternalEchoes.Tests.EditMode
{
    public class RogueliteUpgradeTests
    {
        [Test]
        public void UpgradeSelector_PicksDistinctChoicesWithoutMutatingPool()
        {
            var u1 = ScriptableObject.CreateInstance<RunUpgradeSO>();
            u1.Configure("u1", "U1", "D1", UpgradeStatType.AttackDamage, 10f);
            var u2 = ScriptableObject.CreateInstance<RunUpgradeSO>();
            u2.Configure("u2", "U2", "D2", UpgradeStatType.MoveSpeed, 0.75f);
            var u3 = ScriptableObject.CreateInstance<RunUpgradeSO>();
            u3.Configure("u3", "U3", "D3", UpgradeStatType.MaxHealth, 25f);
            var u4 = ScriptableObject.CreateInstance<RunUpgradeSO>();
            u4.Configure("u4", "U4", "D4", UpgradeStatType.StaminaRegen, 5f);

            var pool = new List<RunUpgradeSO> { u1, u2, u3, u4 };
            var choices = UpgradeSelector.PickDistinctChoices(pool, 3, new System.Random(99));

            Assert.AreEqual(3, choices.Count);
            Assert.AreEqual(3, choices.Distinct().Count());
            Assert.AreEqual(4, pool.Count);

            Object.DestroyImmediate(u1);
            Object.DestroyImmediate(u2);
            Object.DestroyImmediate(u3);
            Object.DestroyImmediate(u4);
        }

        [Test]
        public void RunUpgradeTracker_AppliesStacksAndClearsOnReset()
        {
            var u1 = ScriptableObject.CreateInstance<RunUpgradeSO>();
            u1.Configure("u1", "Edge", "+10", UpgradeStatType.AttackDamage, 10f);
            var u2 = ScriptableObject.CreateInstance<RunUpgradeSO>();
            u2.Configure("u2", "Edge II", "+15", UpgradeStatType.AttackDamage, 15f);

            var go = new GameObject("Tracker");
            var tracker = go.AddComponent<RunUpgradeTracker>();

            tracker.ApplyUpgrade(u1);
            tracker.ApplyUpgrade(u2);
            Assert.AreEqual(2, tracker.ActiveUpgrades.Count);
            Assert.AreEqual(25f, tracker.GetTotalBonus(UpgradeStatType.AttackDamage), 0.001f);

            tracker.ClearRunUpgrades();
            Assert.AreEqual(0, tracker.ActiveUpgrades.Count);
            Assert.AreEqual(0f, tracker.GetTotalBonus(UpgradeStatType.AttackDamage), 0.001f);

            Object.DestroyImmediate(go);
            Object.DestroyImmediate(u1);
            Object.DestroyImmediate(u2);
        }
    }
}
