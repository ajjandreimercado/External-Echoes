using System.Collections.Generic;
using UnityEngine;

namespace EternalEchoes.Dungeon
{
    /// <summary>
    /// Configuration for procedural dungeon run generation.
    /// Numerical defaults are [PLACEHOLDER] values pending playtesting.
    /// </summary>
    [CreateAssetMenu(menuName = "Eternal Echoes/Dungeon/Layout Config")]
    public class DungeonLayoutConfigSO : ScriptableObject
    {
        [Header("Run Structure [PLACEHOLDER]")]
        [Min(3)]
        [SerializeField] private int _totalRooms = 5;

        [SerializeField] private List<EncounterConfigSO> _combatEncounters = new List<EncounterConfigSO>();
        [SerializeField] private EncounterConfigSO _miniBossEncounter;

        public int TotalRooms => _totalRooms;
        public IReadOnlyList<EncounterConfigSO> CombatEncounters => _combatEncounters;
        public EncounterConfigSO MiniBossEncounter => _miniBossEncounter;

        public void Configure(int totalRooms, IEnumerable<EncounterConfigSO> combatEncounters, EncounterConfigSO miniBossEncounter)
        {
            _totalRooms = Mathf.Max(3, totalRooms);
            _combatEncounters.Clear();
            if (combatEncounters != null) _combatEncounters.AddRange(combatEncounters);
            _miniBossEncounter = miniBossEncounter;
        }
    }
}
