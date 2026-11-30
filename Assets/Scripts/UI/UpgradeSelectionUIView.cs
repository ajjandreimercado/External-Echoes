using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using EternalEchoes.Roguelite;

namespace EternalEchoes.UI
{
    /// <summary>
    /// Presentation-only 3-card upgrade selection overlay shown between cleared dungeon rooms.
    /// </summary>
    public class UpgradeSelectionUIView : MonoBehaviour
    {
        [SerializeField] private GameObject _rootPanel;
        [SerializeField] private Button[] _cardButtons;
        [SerializeField] private Text[] _cardTitles;
        [SerializeField] private Text[] _cardDescriptions;

        private Action<RunUpgradeSO> _onSelected;

        public bool IsVisible => _rootPanel != null && _rootPanel.activeSelf;

        public void Configure(GameObject rootPanel, Button[] cardButtons, Text[] cardTitles, Text[] cardDescriptions)
        {
            _rootPanel = rootPanel;
            _cardButtons = cardButtons;
            _cardTitles = cardTitles;
            _cardDescriptions = cardDescriptions;
            if (_rootPanel != null) _rootPanel.SetActive(false);
        }

        public void ShowChoices(IReadOnlyList<RunUpgradeSO> choices, Action<RunUpgradeSO> onSelected)
        {
            if (choices == null || choices.Count == 0)
            {
                onSelected?.Invoke(null);
                return;
            }

            _onSelected = onSelected;
            if (_rootPanel != null) _rootPanel.SetActive(true);
            Time.timeScale = 0f;

            if (_cardButtons == null) return;
            for (int i = 0; i < _cardButtons.Length; i++)
            {
                Button btn = _cardButtons[i];
                if (btn == null) continue;

                if (i < choices.Count && choices[i] != null)
                {
                    RunUpgradeSO upgrade = choices[i];
                    btn.gameObject.SetActive(true);
                    if (_cardTitles != null && i < _cardTitles.Length && _cardTitles[i] != null)
                        _cardTitles[i].text = upgrade.Title;
                    if (_cardDescriptions != null && i < _cardDescriptions.Length && _cardDescriptions[i] != null)
                        _cardDescriptions[i].text = upgrade.Description;

                    btn.onClick.RemoveAllListeners();
                    btn.onClick.AddListener(() => Select(upgrade));
                }
                else
                {
                    btn.gameObject.SetActive(false);
                }
            }
        }

        public void Select(RunUpgradeSO upgrade)
        {
            if (_rootPanel != null) _rootPanel.SetActive(false);
            Time.timeScale = 1f;
            var cb = _onSelected;
            _onSelected = null;
            cb?.Invoke(upgrade);
        }
    }
}
