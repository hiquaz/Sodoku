using System;
using System.Collections.Generic;
using Meowdoku.Domain;

namespace Meowdoku.Application.Solving
{
    public sealed class PuzzleSolutionCounter
    {
        public int CountSolutions(LevelData level, int limit = 2)
        {
            if (level == null)
                throw new ArgumentNullException(nameof(level));
            if (limit <= 0)
                throw new ArgumentOutOfRangeException(nameof(limit));

            var regions = BuildRegions(level);
            var orderedRegionIds = new List<int>(regions.Keys);
            orderedRegionIds.Sort((left, right) => regions[left].Count.CompareTo(regions[right].Count));

            return CountRecursive(level, regions, orderedRegionIds, 0, new List<CellIndex>(), limit, 0);
        }

        private static int CountRecursive(
            LevelData level,
            IReadOnlyDictionary<int, List<CellIndex>> regions,
            IReadOnlyList<int> orderedRegionIds,
            int regionIndex,
            List<CellIndex> placedCats,
            int limit,
            int count)
        {
            if (count >= limit)
                return count;
            if (regionIndex >= orderedRegionIds.Count)
                return count + 1;

            var regionId = orderedRegionIds[regionIndex];
            var candidates = regions[regionId];

            for (var i = 0; i < candidates.Count; i++)
            {
                var candidate = candidates[i];
                if (!CanPlace(candidate, placedCats))
                    continue;

                placedCats.Add(candidate);
                count = CountRecursive(level, regions, orderedRegionIds, regionIndex + 1, placedCats, limit, count);
                placedCats.RemoveAt(placedCats.Count - 1);

                if (count >= limit)
                    return count;
            }

            return count;
        }

        private static Dictionary<int, List<CellIndex>> BuildRegions(LevelData level)
        {
            var regions = new Dictionary<int, List<CellIndex>>();

            for (var y = 0; y < level.Height; y++)
            {
                for (var x = 0; x < level.Width; x++)
                {
                    var regionId = level.GetRegionId(x, y);
                    if (!regions.ContainsKey(regionId))
                        regions.Add(regionId, new List<CellIndex>());

                    regions[regionId].Add(new CellIndex(x, y));
                }
            }

            return regions;
        }

        private static bool CanPlace(CellIndex candidate, IReadOnlyList<CellIndex> placedCats)
        {
            for (var i = 0; i < placedCats.Count; i++)
            {
                var cat = placedCats[i];
                if (cat.X == candidate.X || cat.Y == candidate.Y)
                    return false;
                if (Math.Abs(cat.X - candidate.X) <= 1 && Math.Abs(cat.Y - candidate.Y) <= 1)
                    return false;
            }

            return true;
        }
    }
}
