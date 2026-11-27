using System.IO;
using NUnit.Framework;
using EternalEchoes.SaveSystem;

namespace EternalEchoes.Tests.EditMode
{
    public class SaveSystemTests
    {
        [Test]
        public void JsonSaveStorage_SaveLoadAndDelete_RoundTripsCleanly()
        {
            string tempPath = Path.Combine(Path.GetTempPath(), $"ee_save_test_{System.Guid.NewGuid():N}.json");
            var storage = new JsonSaveStorage(tempPath);

            try
            {
                // Missing file returns clean default
                Assert.IsFalse(storage.Exists());
                var empty = storage.Load();
                Assert.AreEqual(1, empty.SchemaVersion);
                Assert.AreEqual(0, empty.EchoShards);

                // Save populated data
                var data = new PersistentSaveData
                {
                    EchoShards = 120,
                    EquippedWeaponId = "wpn_echo_blade"
                };
                data.UpgradeLevels.Add(new UpgradeLevelEntry { UpgradeId = "vitality", Level = 3 });
                data.UnlockedEquipmentIds.Add("wpn_echo_blade");
                data.StoryFlags.Add("found_first_echo");
                data.CollectedMemories.Add("mem_first_echo");
                data.QuestStages.Add(new SavedQuestEntry { QuestId = "quest_fallen_crown", Stage = 2 });

                storage.Save(data);
                Assert.IsTrue(storage.Exists());

                var loaded = storage.Load();
                Assert.AreEqual(120, loaded.EchoShards);
                Assert.AreEqual("wpn_echo_blade", loaded.EquippedWeaponId);
                Assert.AreEqual(1, loaded.UpgradeLevels.Count);
                Assert.AreEqual(3, loaded.UpgradeLevels[0].Level);
                Assert.Contains("found_first_echo", loaded.StoryFlags);
                Assert.Contains("mem_first_echo", loaded.CollectedMemories);
                Assert.AreEqual(2, loaded.QuestStages[0].Stage);

                storage.Delete();
                Assert.IsFalse(storage.Exists());
            }
            finally
            {
                if (File.Exists(tempPath)) File.Delete(tempPath);
            }
        }
    }
}
