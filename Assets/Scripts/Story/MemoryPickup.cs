using UnityEngine;

namespace EternalEchoes.Story
{
    /// <summary>
    /// World trigger that unlocks a MemoryFragmentSO and optionally advances a quest stage.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class MemoryPickup : MonoBehaviour
    {
        [SerializeField] private MemoryFragmentSO _memory;
        [SerializeField] private QuestDefinitionSO _questToAdvance;
        [SerializeField] private int _targetQuestStage = 1;
        [SerializeField] private StoryStateTracker _storyState;

        private void Awake()
        {
            var col = GetComponent<Collider2D>();
            if (col != null) col.isTrigger = true;
        }

        public void Configure(
            MemoryFragmentSO memory,
            QuestDefinitionSO questToAdvance = null,
            int targetQuestStage = 1,
            StoryStateTracker storyState = null)
        {
            _memory = memory;
            _questToAdvance = questToAdvance;
            _targetQuestStage = targetQuestStage;
            _storyState = storyState;
        }

        public bool Collect(StoryStateTracker overrideTracker = null)
        {
            StoryStateTracker tracker = overrideTracker != null ? overrideTracker : _storyState;
            if (tracker == null || _memory == null) return false;

            bool collected = tracker.CollectMemory(_memory);
            if (_questToAdvance != null)
            {
                tracker.AdvanceQuest(_questToAdvance.QuestId, _targetQuestStage);
            }

            gameObject.SetActive(false);
            return collected;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other == null || !other.CompareTag("Player")) return;
            var tracker = other.GetComponentInParent<StoryStateTracker>() ?? _storyState;
            if (tracker != null)
            {
                Collect(tracker);
            }
        }
    }
}
