using System;
using System.Collections.Generic;

namespace EternalEchoes.SaveSystem
{
    [Serializable]
    public class UpgradeLevelEntry
    {
        public string UpgradeId;
        public int Level;
    }

    [Serializable]
    public class SavedQuestEntry
    {
        public string QuestId;
        public int Stage;
    }

    /// <summary>
    /// Persistent-only offline save schema. Temporary run data is never stored here.
    /// </summary>
    [Serializable]
    public class PersistentSaveData
    {
        public int SchemaVersion = 1;
        public int EchoShards = 0;
        public string EquippedWeaponId = string.Empty;
        public List<UpgradeLevelEntry> UpgradeLevels = new List<UpgradeLevelEntry>();
        public List<string> UnlockedEquipmentIds = new List<string>();
        public List<string> StoryFlags = new List<string>();
        public List<string> CollectedMemories = new List<string>();
        public List<SavedQuestEntry> QuestStages = new List<SavedQuestEntry>();
    }
}
