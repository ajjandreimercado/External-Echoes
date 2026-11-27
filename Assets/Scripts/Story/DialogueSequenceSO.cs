using System;
using System.Collections.Generic;
using UnityEngine;

namespace EternalEchoes.Story
{
    [Serializable]
    public class DialogueChoice
    {
        public string ChoiceText;
        public string RequiredFlag;
        public string GrantedFlag;
        public int TargetLineIndex = -1;
    }

    [Serializable]
    public class DialogueLine
    {
        public string Speaker;
        [TextArea(2, 4)]
        public string Text;
        public int NextLineIndex = -1;
        public List<DialogueChoice> Choices = new List<DialogueChoice>();
    }

    /// <summary>
    /// Branching dialogue sequence asset supporting flag-gated choices.
    /// </summary>
    [CreateAssetMenu(menuName = "Eternal Echoes/Story/Dialogue Sequence")]
    public class DialogueSequenceSO : ScriptableObject
    {
        [SerializeField] private string _sequenceId;
        [SerializeField] private List<DialogueLine> _lines = new List<DialogueLine>();

        public string SequenceId => _sequenceId;
        public IReadOnlyList<DialogueLine> Lines => _lines;

        public void Configure(string sequenceId, IEnumerable<DialogueLine> lines)
        {
            _sequenceId = sequenceId;
            _lines.Clear();
            if (lines != null) _lines.AddRange(lines);
        }
    }
}
