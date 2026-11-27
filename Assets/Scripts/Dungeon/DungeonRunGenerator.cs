using System;
using System.Collections.Generic;

namespace EternalEchoes.Dungeon
{
    /// <summary>
    /// Stateless seeded procedural generator producing a dungeon room sequence.
    /// </summary>
    public static class DungeonRunGenerator
    {
        public static List<RoomNode> Generate(DungeonLayoutConfigSO config, int seed)
        {
            var rooms = new List<RoomNode>();
            if (config == null || config.TotalRooms < 3) return rooms;

            var rng = new Random(seed);
            int total = config.TotalRooms;
            int treasureIndex = total >= 4 ? rng.Next(1, total - 1) : 1;

            for (int i = 0; i < total; i++)
            {
                if (i == total - 1)
                {
                    rooms.Add(new RoomNode(i, RoomType.MiniBoss, config.MiniBossEncounter));
                }
                else if (i == treasureIndex)
                {
                    rooms.Add(new RoomNode(i, RoomType.Treasure, null));
                }
                else
                {
                    EncounterConfigSO encounter = PickCombatEncounter(config.CombatEncounters, rng);
                    rooms.Add(new RoomNode(i, RoomType.Combat, encounter));
                }
            }

            return rooms;
        }

        private static EncounterConfigSO PickCombatEncounter(IReadOnlyList<EncounterConfigSO> pool, Random rng)
        {
            if (pool == null || pool.Count == 0) return null;
            return pool[rng.Next(0, pool.Count)];
        }
    }
}
