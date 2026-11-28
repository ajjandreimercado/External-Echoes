using System;
using System.Collections.Generic;

namespace EternalEchoes.Story
{
    /// <summary>
    /// Deterministically resolves the highest-priority matching ending from persistent story flags.
    /// </summary>
    public static class EndingEvaluator
    {
        public static EndingDefinitionSO Evaluate(
            StoryStateTracker storyState,
            IReadOnlyList<EndingDefinitionSO> endings)
        {
            if (storyState == null || endings == null || endings.Count == 0)
            {
                return null;
            }

            EndingDefinitionSO best = null;
            for (int i = 0; i < endings.Count; i++)
            {
                EndingDefinitionSO candidate = endings[i];
                if (candidate == null || !AreRequirementsMet(storyState, candidate.RequiredFlags))
                {
                    continue;
                }

                if (best == null || IsHigherPriority(candidate, best))
                {
                    best = candidate;
                }
            }

            return best;
        }

        private static bool AreRequirementsMet(StoryStateTracker storyState, IReadOnlyList<string> requiredFlags)
        {
            if (requiredFlags == null)
            {
                return true;
            }

            for (int i = 0; i < requiredFlags.Count; i++)
            {
                string flag = requiredFlags[i];
                if (!string.IsNullOrEmpty(flag) && !storyState.HasFlag(flag))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsHigherPriority(EndingDefinitionSO candidate, EndingDefinitionSO currentBest)
        {
            if (candidate.Priority != currentBest.Priority)
            {
                return candidate.Priority > currentBest.Priority;
            }

            return string.CompareOrdinal(candidate.EndingId, currentBest.EndingId) < 0;
        }
    }
}
