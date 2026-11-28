using System.Collections.Generic;
using UnityEngine;

namespace EternalEchoes.Story
{
    /// <summary>
    /// Data-driven definition for a game ending gated by persistent story flags.
    /// </summary>
    [CreateAssetMenu(menuName = "Eternal Echoes/Story/Ending Definition")]
    public class EndingDefinitionSO : ScriptableObject
    {
        [SerializeField] private string _endingId;
        [SerializeField] private string _title;
        [TextArea(2, 5)]
        [SerializeField] private string _epilogueText;
        [SerializeField] private int _priority;
        [SerializeField] private List<string> _requiredFlags = new List<string>();

        public string EndingId => _endingId;
        public string Title => _title;
        public string EpilogueText => _epilogueText;
        public int Priority => _priority;
        public IReadOnlyList<string> RequiredFlags => _requiredFlags;

        public void Configure(
            string endingId,
            string title,
            string epilogueText,
            int priority,
            IEnumerable<string> requiredFlags)
        {
            _endingId = endingId;
            _title = title;
            _epilogueText = epilogueText;
            _priority = priority;
            _requiredFlags.Clear();
            if (requiredFlags != null)
            {
                _requiredFlags.AddRange(requiredFlags);
            }
        }
    }
}
