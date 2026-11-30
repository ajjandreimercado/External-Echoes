using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using EternalEchoes.Dungeon;
using EternalEchoes.Roguelite;
using EternalEchoes.UI;

namespace EternalEchoes.Tests.EditMode
{
    public class GameSceneLoopTests
    {
        [Test]
        public void GameScene_HasExpeditionSystems_UpgradeUI_AndEndUI()
        {
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/GameScene.unity", OpenSceneMode.Single);
            Assert.IsTrue(scene.IsValid());

            Assert.NotNull(Object.FindFirstObjectByType<ExpeditionManager>(), "GameScene should have ExpeditionManager.");
            Assert.NotNull(Object.FindFirstObjectByType<DungeonRoomManager>(), "GameScene should have DungeonRoomManager.");
            Assert.NotNull(Object.FindFirstObjectByType<RoomEncounterController>(), "GameScene should have RoomEncounterController.");
            Assert.NotNull(Object.FindFirstObjectByType<EnemyPool>(), "GameScene should have EnemyPool.");
            Assert.NotNull(Object.FindFirstObjectByType<GameSceneRunBootstrap>(), "GameScene should have GameSceneRunBootstrap.");
            Assert.NotNull(Object.FindFirstObjectByType<UpgradeSelectionUIView>(), "GameScene should have UpgradeSelectionUIView.");
            Assert.NotNull(Object.FindFirstObjectByType<ExpeditionEndUIView>(), "GameScene should have ExpeditionEndUIView.");
        }

        [Test]
        public void UpgradeSelectionUIView_ShowsCardsAndInvokesSelectionCallback()
        {
            var go = new GameObject("UpgradeUITest");
            var panel = new GameObject("Panel");
            var btn = new GameObject("Card0").AddComponent<Button>();
            var title = new GameObject("Title0").AddComponent<Text>();
            var desc = new GameObject("Desc0").AddComponent<Text>();
            var view = go.AddComponent<UpgradeSelectionUIView>();
            var upgrade = ScriptableObject.CreateInstance<RunUpgradeSO>();
            upgrade.Configure("u_test", "Echoing Edge", "+10 Damage", UpgradeStatType.AttackDamage, 10f);

            try
            {
                view.Configure(panel, new[] { btn }, new[] { title }, new[] { desc });
                RunUpgradeSO picked = null;
                view.ShowChoices(new List<RunUpgradeSO> { upgrade }, u => picked = u);

                Assert.IsTrue(view.IsVisible);
                Assert.AreEqual("Echoing Edge", title.text);
                Assert.AreEqual(0f, Time.timeScale, 0.001f);

                view.Select(upgrade);
                Assert.IsFalse(view.IsVisible);
                Assert.AreEqual(1f, Time.timeScale, 0.001f);
                Assert.AreSame(upgrade, picked);
            }
            finally
            {
                Time.timeScale = 1f;
                Object.DestroyImmediate(upgrade);
                Object.DestroyImmediate(go);
                Object.DestroyImmediate(panel);
                Object.DestroyImmediate(btn.gameObject);
                Object.DestroyImmediate(title.gameObject);
                Object.DestroyImmediate(desc.gameObject);
            }
        }
    }
}
