using System;
using System.Collections.Generic;
using UnityEngine;
using EternalEchoes.Core;

namespace EternalEchoes.Story
{
    [Serializable]
    public class QuestStageEntry
    {
        public string QuestId;
        public int Stage;
    }

    [Serializable]
    public class StoryStateData
    {
        public List<string> StoryFlags = new List<string>();
        public List<string> CollectedMemories = new List<string>();
        public List<QuestStageEntry> QuestStages = new List<QuestStageEntry>();
    }

    /// <summary>
    /// Persistent narrative state registry (flags, collected memories, quest stages).
    /// </summary>
    public class StoryStateTracker : MonoBehaviour
    {
        [SerializeField] private GameEvent _onMemoryCollectedEvent;

        private readonly HashSet<string> _storyFlags = new HashSet<string>();
        private readonly HashSet<string> _collectedMemories = new HashSet<string>();
        private readonly Dictionary<string, int> _questStages = new Dictionary<string, int>();

        public event Action<string> OnFlagSet;
        public event Action<MemoryFragmentSO> OnMemoryCollected;
        public event Action<string, int> OnQuestStageChanged;

        public int CollectedMemoryCount => _collectedMemories.Count;

        public void Configure(GameEvent onMemoryCollectedEvent) => _onMemoryCollectedEvent = onMemoryCollectedEvent;

        public bool HasFlag(string flag) => !string.IsNullOrEmpty(flag) && _storyFlags.Contains(flag);

        public bool SetFlag(string flag)
        {
            if (string.IsNullOrEmpty(flag) || !_storyFlags.Add(flag)) return false;
            OnFlagSet?.Invoke(flag);
            return true;
        }

        public bool HasMemory(string memoryId) => !string.IsNullOrEmpty(memoryId) && _collectedMemories.Contains(memoryId);

        public bool CollectMemory(MemoryFragmentSO memory)
        {
            if (memory == null || string.IsNullOrEmpty(memory.MemoryId)) return false;
            if (!_collectedMemories.Add(memory.MemoryId)) return false;

            if (!string.IsNullOrEmpty(memory.GrantedStoryFlag))
            {
                SetFlag(memory.GrantedStoryFlag);
            }

            OnMemoryCollected?.Invoke(memory);
            if (_onMemoryCollectedEvent != null) _onMemoryCollectedEvent.Raise();
            return true;
        }

        public int GetQuestStage(string questId)
        {
            return !string.IsNullOrEmpty(questId) && _questStages.TryGetValue(questId, out int stage) ? stage : 0;
        }

        public void AdvanceQuest(string questId, int stage)
        {
            if (string.IsNullOrEmpty(questId)) return;
            int current = GetQuestStage(questId);
            if (stage <= current) return;

            _questStages[questId] = stage;
            OnQuestStageChanged?.Invoke(questId, stage);
        }

        public StoryStateData ExportState()
        {
            var data = new StoryStateData
            {
                StoryFlags = new List<string>(_storyFlags),
                CollectedMemories = new List<string>(_collectedMemories)
            };

            foreach (var kvp in _questStages)
            {
                data.QuestStages.Add(new QuestStageEntry { QuestId = kvp.Key, Stage = kvp.Value });
            }

            return data;
        }

        public void ImportState(StoryStateData data)
        {
            _storyFlags.Clear();
            _collectedMemories.Clear();
            _questStages.Clear();
            if (data == null) return;

            if (data.StoryFlags != null)
            {
                foreach (string f in data.StoryFlags) if (!string.IsNullOrEmpty(f)) _storyFlags.Add(f);
            }

            if (data.CollectedMemories != null)
            {
                foreach (string m in data.CollectedMemories) if (!string.IsNullOrEmpty(m)) _collectedMemories.Add(m);
            }

            if (data.QuestStages != null)
            {
                foreach (var q in data.QuestStages)
                {
                    if (!string.IsNullOrEmpty(q.QuestId)) _questStages[q.QuestId] = q.Stage;
                }
            }
        }
    }
}
