using System;
using System.Collections.Generic;

namespace EternalEchoes.Roguelite
{
    /// <summary>
    /// Pure C# helper for selecting distinct random upgrades without mutating the source pool.
    /// </summary>
    public static class UpgradeSelector
    {
        public static List<RunUpgradeSO> PickDistinctChoices(IReadOnlyList<RunUpgradeSO> pool, int count, Random rng = null)
        {
            var result = new List<RunUpgradeSO>();
            if (pool == null || pool.Count == 0 || count <= 0) return result;

            rng ??= new Random();
            var candidates = new List<RunUpgradeSO>(pool.Count);
            for (int i = 0; i < pool.Count; i++)
            {
                if (pool[i] != null) candidates.Add(pool[i]);
            }

            int pickCount = Math.Min(count, candidates.Count);
            for (int i = 0; i < pickCount; i++)
            {
                int swapIndex = rng.Next(i, candidates.Count);
                (candidates[i], candidates[swapIndex]) = (candidates[swapIndex], candidates[i]);
                result.Add(candidates[i]);
            }

            return result;
        }
    }
}
