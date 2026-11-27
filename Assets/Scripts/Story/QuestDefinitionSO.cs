using System;
using System.Collections.Generic;
using UnityEngine;

namespace EternalEchoes.Story
{
    /// <summary>
    /// Defines a multi-stage narrative quest.
    /// </summary>
    [CreateAssetMenu(menuName = "Eternal Echoes/Story/Quest Definition")]
    public class QuestDefinitionSO : ScriptableObject
    {
        [SerializeField] private string _questId;
        [SerializeField] private string _title;
        [SerializeField] private List<string> _steps = new List<string>();

        public string QuestId => _questId;
        public string Title => _title;
        public IReadOnlyList<string> Steps => _steps;

        public void Configure(string questId, string title, IEnumerable<string> steps)
        {
            _questId = questId;
            _title = title;
            _steps.Clear();
            if (steps != null) _steps.AddRange(steps);
        }
    }
}
