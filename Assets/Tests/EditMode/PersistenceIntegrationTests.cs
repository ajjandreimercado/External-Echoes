using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using EternalEchoes.Progression;
using EternalEchoes.Story;

namespace EternalEchoes.Tests.EditMode
{
    public class PersistenceIntegrationTests
    {
        [Test]
        public void GamePersistenceCoordinator_SaveAndLoadAll_RestoresProgressionAndStory()
        {
            string tempPath = Path.Combine(Path.GetTempPath(), $"ee_full_save_{System.Guid.NewGuid():N}.json");
            var vitality = AssetDatabase.LoadAssetAtPath<PermanentUpgradeSO>("Assets/ScriptableObjects/Upgrades/Perm_Vitality.asset");
            var echoBlade = AssetDatabase.LoadAssetAtPath<EquipmentItemSO>("Assets/ScriptableObjects/Items/Weapon_EchoBlade.asset");
            var memory = AssetDatabase.LoadAssetAtPath<MemoryFragmentSO>("Assets/ScriptableObjects/Dialogue/Memory_FirstEcho.asset");

            var host1 = new GameObject("Host1");
            var prog1 = host1.AddComponent<ProgressionManager>();
            var story1 = host1.AddComponent<StoryStateTracker>();
            var coord1 = host1.AddComponent<GamePersistenceCoordinator>();
            coord1.Configure(prog1, story1);

            var host2 = new GameObject("Host2");
            var prog2 = host2.AddComponent<ProgressionManager>();
            var story2 = host2.AddComponent<StoryStateTracker>();
            var coord2 = host2.AddComponent<GamePersistenceCoordinator>();
            coord2.Configure(prog2, story2);

            try
            {
                prog1.AddEchoShards(100);
                prog1.TryPurchaseUpgrade(vitality);
                prog1.TryUnlockEquipment(echoBlade);
                prog1.EquipWeapon(echoBlade);

                story1.CollectMemory(memory);
                story1.AdvanceQuest("quest_fallen_crown", 2);

                coord1.SaveAll(tempPath);
                coord2.LoadAll(tempPath);

                Assert.AreEqual(30, prog2.EchoShards);
                Assert.AreEqual(1, prog2.GetUpgradeLevel(vitality.UpgradeId));
                Assert.IsTrue(prog2.IsEquipmentUnlocked(echoBlade));
                Assert.AreEqual("wpn_echo_blade", prog2.EquippedWeaponId);

                Assert.IsTrue(story2.HasMemory(memory.MemoryId));
                Assert.IsTrue(story2.HasFlag(memory.GrantedStoryFlag));
                Assert.AreEqual(2, story2.GetQuestStage("quest_fallen_crown"));
            }
            finally
            {
                coord1.DeleteSave(tempPath);
                Object.DestroyImmediate(host1);
                Object.DestroyImmediate(host2);
            }
        }
    }
}
