using System;
using System.Collections.Generic;
using UnityEngine;

namespace EternalEchoes.Story
{
    /// <summary>
    /// Pure narrative dialogue runner decoupled from UI presentation.
    /// </summary>
    public class DialogueRunner : MonoBehaviour
    {
        [SerializeField] private StoryStateTracker _storyState;

        private DialogueSequenceSO _activeSequence;
        private int _currentLineIndex = -1;
        private readonly List<DialogueChoice> _availableChoices = new List<DialogueChoice>();

        public bool IsActive => _activeSequence != null && _currentLineIndex >= 0;
        public DialogueLine CurrentLine =>
            IsActive && _currentLineIndex < _activeSequence.Lines.Count
                ? _activeSequence.Lines[_currentLineIndex]
                : null;

        public event Action<DialogueLine> OnLinePresented;
        public event Action<IReadOnlyList<DialogueChoice>> OnChoicesPresented;
        public event Action OnDialogueEnded;

        public void Configure(StoryStateTracker storyState) => _storyState = storyState;

        public void StartDialogue(DialogueSequenceSO sequence)
        {
            if (sequence == null || sequence.Lines.Count == 0)
            {
                EndDialogue();
                return;
            }

            _activeSequence = sequence;
            GoToLine(0);
        }

        public void Advance()
        {
            DialogueLine line = CurrentLine;
            if (line == null)
            {
                EndDialogue();
                return;
            }

            if (GetAvailableChoices().Count > 0) return;

            if (line.NextLineIndex >= 0 && line.NextLineIndex < _activeSequence.Lines.Count)
            {
                GoToLine(line.NextLineIndex);
            }
            else
            {
                EndDialogue();
            }
        }

        public IReadOnlyList<DialogueChoice> GetAvailableChoices()
        {
            _availableChoices.Clear();
            DialogueLine line = CurrentLine;
            if (line == null || line.Choices == null) return _availableChoices;

            for (int i = 0; i < line.Choices.Count; i++)
            {
                DialogueChoice choice = line.Choices[i];
                if (choice == null) continue;
                if (string.IsNullOrEmpty(choice.RequiredFlag) ||
                    (_storyState != null && _storyState.HasFlag(choice.RequiredFlag)))
                {
                    _availableChoices.Add(choice);
                }
            }

            return _availableChoices;
        }

        public bool SelectChoice(int availableChoiceIndex)
        {
            var choices = GetAvailableChoices();
            if (availableChoiceIndex < 0 || availableChoiceIndex >= choices.Count) return false;

            DialogueChoice chosen = choices[availableChoiceIndex];
            if (_storyState != null && !string.IsNullOrEmpty(chosen.GrantedFlag))
            {
                _storyState.SetFlag(chosen.GrantedFlag);
            }

            if (chosen.TargetLineIndex >= 0 && chosen.TargetLineIndex < _activeSequence.Lines.Count)
            {
                GoToLine(chosen.TargetLineIndex);
            }
            else
            {
                EndDialogue();
            }

            return true;
        }

        public void EndDialogue()
        {
            _activeSequence = null;
            _currentLineIndex = -1;
            _availableChoices.Clear();
            OnDialogueEnded?.Invoke();
        }

        private void GoToLine(int index)
        {
            _currentLineIndex = index;
            DialogueLine line = CurrentLine;
            if (line == null)
            {
                EndDialogue();
                return;
            }

            OnLinePresented?.Invoke(line);
            var choices = GetAvailableChoices();
            if (choices.Count > 0) OnChoicesPresented?.Invoke(choices);
        }
    }
}
