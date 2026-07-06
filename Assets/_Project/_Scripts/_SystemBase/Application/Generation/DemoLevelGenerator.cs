using System;
using System.Collections.Generic;
using Meowdoku.Domain;

namespace Meowdoku.Application.Generation
{
    public sealed class DemoLevelGenerator : ILevelGenerator
    {
        private static readonly CellIndex[] Directions =
        {
            new CellIndex(1, 0),
            new CellIndex(-1, 0),
            new CellIndex(0, 1),
            new CellIndex(0, -1)
        };

        public LevelGenerationResult Generate(LevelGenerationRequest request)
        {
            if (request.CatCount > Math.Min(request.Width, request.Height))
                return LevelGenerationResult.Failed("Cat count cannot exceed min(width, height) while row/column duplicates are forbidden.");

            var baseSeed = request.Seed == 0 ? Environment.TickCount : request.Seed;

            for (var attempt = 0; attempt < request.MaxAttempts; attempt++)
            {
                var random = new Random(baseSeed + attempt);
                if (!TryPlaceCats(request, random, out var cats))
                    continue;
                if (!TryGrowRegions(request.Width, request.Height, cats, random, out var regionIds))
                    continue;

                var level = new LevelData(request.Width, request.Height, regionIds);
                var solution = new LevelSolution(request.Width, request.Height, cats);
                return LevelGenerationResult.Succeeded(new PuzzleDefinition(level, solution));
            }

            return LevelGenerationResult.Failed("Could not generate a demo level with the requested parameters.");
        }

        private static bool TryPlaceCats(LevelGenerationRequest request, Random random, out CellIndex[] cats)
        {
            var placed = new List<CellIndex>();
            var candidates = new List<CellIndex>();

            for (var y = 0; y < request.Height; y++)
            {
                for (var x = 0; x < request.Width; x++)
                    candidates.Add(new CellIndex(x, y));
            }

            Shuffle(candidates, random);

            foreach (var candidate in candidates)
            {
                if (!CanPlaceCat(candidate, placed))
                    continue;

                placed.Add(candidate);
                if (placed.Count == request.CatCount)
                {
                    cats = placed.ToArray();
                    return true;
                }
            }

            cats = Array.Empty<CellIndex>();
            return false;
        }

        private static bool CanPlaceCat(CellIndex candidate, IReadOnlyList<CellIndex> placed)
        {
            for (var i = 0; i < placed.Count; i++)
            {
                var cat = placed[i];
                if (cat.X == candidate.X || cat.Y == candidate.Y)
                    return false;
                if (Math.Abs(cat.X - candidate.X) <= 1 && Math.Abs(cat.Y - candidate.Y) <= 1)
                    return false;
            }

            return true;
        }

        private static bool TryGrowRegions(
            int width,
            int height,
            IReadOnlyList<CellIndex> cats,
            Random random,
            out int[] regionIds)
        {
            regionIds = new int[width * height];
            for (var i = 0; i < regionIds.Length; i++)
                regionIds[i] = -1;

            var frontiers = new List<CellIndex>[cats.Count];
            for (var region = 0; region < cats.Count; region++)
            {
                frontiers[region] = new List<CellIndex>();
                var cat = cats[region];
                regionIds[cat.ToFlatIndex(width)] = region;
                AddNeighbors(width, height, cat, regionIds, frontiers[region]);
            }

            var unassigned = width * height - cats.Count;
            while (unassigned > 0)
            {
                var expandableRegions = new List<int>();
                for (var region = 0; region < frontiers.Length; region++)
                {
                    RemoveAssignedFrontierCells(width, regionIds, frontiers[region]);
                    if (frontiers[region].Count > 0)
                        expandableRegions.Add(region);
                }

                if (expandableRegions.Count == 0)
                    return false;

                var chosenRegion = expandableRegions[random.Next(expandableRegions.Count)];
                var frontier = frontiers[chosenRegion];
                var chosenCellIndex = random.Next(frontier.Count);
                var cell = frontier[chosenCellIndex];
                frontier.RemoveAt(chosenCellIndex);

                if (regionIds[cell.ToFlatIndex(width)] != -1)
                    continue;

                regionIds[cell.ToFlatIndex(width)] = chosenRegion;
                unassigned--;
                AddNeighbors(width, height, cell, regionIds, frontier);
            }

            return true;
        }

        private static void AddNeighbors(
            int width,
            int height,
            CellIndex cell,
            IReadOnlyList<int> regionIds,
            ICollection<CellIndex> frontier)
        {
            for (var i = 0; i < Directions.Length; i++)
            {
                var next = new CellIndex(cell.X + Directions[i].X, cell.Y + Directions[i].Y);
                if (next.X < 0 || next.X >= width || next.Y < 0 || next.Y >= height)
                    continue;
                if (regionIds[next.ToFlatIndex(width)] != -1)
                    continue;

                frontier.Add(next);
            }
        }

        private static void RemoveAssignedFrontierCells(
            int width,
            IReadOnlyList<int> regionIds,
            IList<CellIndex> frontier)
        {
            for (var i = frontier.Count - 1; i >= 0; i--)
            {
                if (regionIds[frontier[i].ToFlatIndex(width)] != -1)
                    frontier.RemoveAt(i);
            }
        }

        private static void Shuffle<T>(IList<T> items, Random random)
        {
            for (var i = items.Count - 1; i > 0; i--)
            {
                var j = random.Next(i + 1);
                var temp = items[i];
                items[i] = items[j];
                items[j] = temp;
            }
        }
    }
}


