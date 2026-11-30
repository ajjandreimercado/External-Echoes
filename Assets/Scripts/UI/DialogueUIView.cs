using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using EternalEchoes.Movement;
using EternalEchoes.Story;

namespace EternalEchoes.UI
{
    [Serializable]
    public struct SpeakerPortrait
    {
        public string SpeakerName;
        public Sprite Portrait;
    }

    /// <summary>
    /// Presentation-only dialogue overlay bound to DialogueRunner events.
    /// Locks PlayerMovement while active when a PlayerMovement reference is assigned.
    /// </summary>
    public class DialogueUIView : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private DialogueRunner _runner;
        [SerializeField] private PlayerMovement _playerMovement;
        [SerializeField] private GameObject _rootPanel;
        [SerializeField] private Text _speakerText;
        [SerializeField] private Text _bodyText;
        [SerializeField] private Image _portraitImage;
        [SerializeField] private Button _advanceButton;
        [SerializeField] private Button[] _choiceButtons;
        [SerializeField] private Text[] _choiceLabels;
        [SerializeField] private SpeakerPortrait[] _portraits;

        public bool IsVisible => _rootPanel != null && _rootPanel.activeSelf;

        public void Configure(
            DialogueRunner runner,
            GameObject rootPanel,
            Text speakerText,
            Text bodyText,
            Image portraitImage,
            Button advanceButton,
            Button[] choiceButtons,
            Text[] choiceLabels,
            SpeakerPortrait[] portraits = null,
            PlayerMovement playerMovement = null)
        {
            Unsubscribe();
            _runner = runner;
            _rootPanel = rootPanel;
            _speakerText = speakerText;
            _bodyText = bodyText;
            _portraitImage = portraitImage;
            _advanceButton = advanceButton;
            _choiceButtons = choiceButtons;
            _choiceLabels = choiceLabels;
            _portraits = portraits;
            _playerMovement = playerMovement;
            Subscribe();
            if (_rootPanel != null) _rootPanel.SetActive(false);
        }

        private void OnEnable()
        {
            Subscribe();
            if (_rootPanel != null && (_runner == null || !_runner.IsActive))
            {
                _rootPanel.SetActive(false);
            }
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        private void Subscribe()
        {
            if (_runner != null)
            {
                _runner.OnLinePresented += HandleLinePresented;
                _runner.OnChoicesPresented += HandleChoicesPresented;
                _runner.OnDialogueEnded += HandleDialogueEnded;
            }
            if (_advanceButton != null)
            {
                _advanceButton.onClick.RemoveListener(HandleAdvanceClicked);
                _advanceButton.onClick.AddListener(HandleAdvanceClicked);
            }
        }

        private void Unsubscribe()
        {
            if (_runner != null)
            {
                _runner.OnLinePresented -= HandleLinePresented;
                _runner.OnChoicesPresented -= HandleChoicesPresented;
                _runner.OnDialogueEnded -= HandleDialogueEnded;
            }
            if (_advanceButton != null)
            {
                _advanceButton.onClick.RemoveListener(HandleAdvanceClicked);
            }
        }

        public void HandleLinePresented(DialogueLine line)
        {
            if (line == null) return;
            if (_rootPanel != null) _rootPanel.SetActive(true);
            if (_playerMovement != null) _playerMovement.SetMovementLocked(true);

            if (_speakerText != null) _speakerText.text = line.Speaker ?? string.Empty;
            if (_bodyText != null) _bodyText.text = line.Text ?? string.Empty;

            if (_portraitImage != null)
            {
                Sprite portrait = FindPortrait(line.Speaker);
                _portraitImage.sprite = portrait;
                _portraitImage.enabled = portrait != null;
            }

            HideAllChoices();
            if (_advanceButton != null) _advanceButton.gameObject.SetActive(true);
        }

        public void HandleChoicesPresented(IReadOnlyList<DialogueChoice> choices)
        {
            HideAllChoices();
            if (choices == null || choices.Count == 0 || _choiceButtons == null) return;

            if (_advanceButton != null) _advanceButton.gameObject.SetActive(false);

            int count = Mathf.Min(choices.Count, _choiceButtons.Length);
            for (int i = 0; i < count; i++)
            {
                Button btn = _choiceButtons[i];
                if (btn == null) continue;
                btn.gameObject.SetActive(true);
                if (_choiceLabels != null && i < _choiceLabels.Length && _choiceLabels[i] != null)
                {
                    _choiceLabels[i].text = choices[i].ChoiceText;
                }
                int choiceIdx = i;
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() => _runner?.SelectChoice(choiceIdx));
            }
        }

        public void HandleDialogueEnded()
        {
            HideAllChoices();
            if (_rootPanel != null) _rootPanel.SetActive(false);
            if (_playerMovement != null) _playerMovement.SetMovementLocked(false);
        }

        private void HandleAdvanceClicked() => _runner?.Advance();

        private void HideAllChoices()
        {
            if (_choiceButtons == null) return;
            for (int i = 0; i < _choiceButtons.Length; i++)
            {
                if (_choiceButtons[i] != null) _choiceButtons[i].gameObject.SetActive(false);
            }
        }

        private Sprite FindPortrait(string speaker)
        {
            if (_portraits == null || string.IsNullOrEmpty(speaker)) return null;
            for (int i = 0; i < _portraits.Length; i++)
            {
                if (string.Equals(_portraits[i].SpeakerName, speaker, StringComparison.OrdinalIgnoreCase))
                {
                    return _portraits[i].Portrait;
                }
            }
            return null;
        }
    }
}
