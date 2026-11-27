using System;
using System.Collections.Generic;
using UnityEngine;

namespace EternalEchoes.Dungeon
{
    [Serializable]
    public struct EncounterSpawnEntry
    {
        public GameObject Prefab;
        public Vector2 Offset;

        public EncounterSpawnEntry(GameObject prefab, Vector2 offset)
        {
            Prefab = prefab;
            Offset = offset;
        }
    }

    /// <summary>
    /// Defines a room encounter wave as prefab + local offset entries.
    /// </summary>
    [CreateAssetMenu(menuName = "Eternal Echoes/Dungeon/Encounter Config")]
    public class EncounterConfigSO : ScriptableObject
    {
        [SerializeField] private List<EncounterSpawnEntry> _spawns = new List<EncounterSpawnEntry>();

        public IReadOnlyList<EncounterSpawnEntry> Spawns => _spawns;

        public void SetSpawns(IEnumerable<EncounterSpawnEntry> entries)
        {
            _spawns.Clear();
            if (entries != null) _spawns.AddRange(entries);
        }
    }
}
