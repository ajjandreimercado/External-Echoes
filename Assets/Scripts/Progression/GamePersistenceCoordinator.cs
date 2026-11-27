using UnityEngine;
using EternalEchoes.SaveSystem;
using EternalEchoes.Story;

namespace EternalEchoes.Progression
{
    /// <summary>
    /// Bridges ProgressionManager and StoryStateTracker with local offline JsonSaveStorage.
    /// </summary>
    public class GamePersistenceCoordinator : MonoBehaviour
    {
        [SerializeField] private ProgressionManager _progression;
        [SerializeField] private StoryStateTracker _storyState;

        public void Configure(ProgressionManager progression, StoryStateTracker storyState)
        {
            _progression = progression;
            _storyState = storyState;
        }

        public void SaveAll(string overridePath = null)
        {
            var data = new PersistentSaveData();

            if (_progression != null)
            {
                _progression.ExportToSaveData(data);
            }

            if (_storyState != null)
            {
                StoryStateData story = _storyState.ExportState();
                data.StoryFlags = story.StoryFlags;
                data.CollectedMemories = story.CollectedMemories;
                data.QuestStages.Clear();
                foreach (var q in story.QuestStages)
                {
                    data.QuestStages.Add(new SavedQuestEntry { QuestId = q.QuestId, Stage = q.Stage });
                }
            }

            new JsonSaveStorage(overridePath).Save(data);
        }

        public void LoadAll(string overridePath = null)
        {
            PersistentSaveData data = new JsonSaveStorage(overridePath).Load();

            if (_progression != null)
            {
                _progression.ImportFromSaveData(data);
            }

            if (_storyState != null)
            {
                var story = new StoryStateData
                {
                    StoryFlags = data.StoryFlags,
                    CollectedMemories = data.CollectedMemories
                };
                if (data.QuestStages != null)
                {
                    foreach (var q in data.QuestStages)
                    {
                        story.QuestStages.Add(new QuestStageEntry { QuestId = q.QuestId, Stage = q.Stage });
                    }
                }
                _storyState.ImportState(story);
            }
        }

        public void DeleteSave(string overridePath = null)
        {
            new JsonSaveStorage(overridePath).Delete();
        }
    }
}
