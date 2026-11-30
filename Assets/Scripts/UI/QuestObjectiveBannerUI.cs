using UnityEngine;
using UnityEngine.UI;
using EternalEchoes.Story;

namespace EternalEchoes.UI
{
    /// <summary>
    /// Presentation-only HUD banner displaying the current QuestDefinitionSO step from StoryStateTracker.
    /// </summary>
    public class QuestObjectiveBannerUI : MonoBehaviour
    {
        [SerializeField] private StoryStateTracker _storyState;
        [SerializeField] private QuestDefinitionSO _quest;
        [SerializeField] private Text _titleText;
        [SerializeField] private Text _objectiveText;

        public void Configure(StoryStateTracker storyState, QuestDefinitionSO quest, Text titleText, Text objectiveText)
        {
            _storyState = storyState;
            _quest = quest;
            _titleText = titleText;
            _objectiveText = objectiveText;
            Refresh();
        }

        private void OnEnable() => Refresh();

        private void Update() => Refresh();

        public void Refresh()
        {
            if (_quest == null) return;
            if (_titleText != null) _titleText.text = _quest.Title;
            if (_objectiveText == null || _quest.Steps == null || _quest.Steps.Count == 0) return;

            int stage = _storyState != null ? _storyState.GetQuestStage(_quest.QuestId) : 0;
            int idx = Mathf.Clamp(stage, 0, _quest.Steps.Count - 1);
            _objectiveText.text = _quest.Steps[idx];
        }
    }
}
