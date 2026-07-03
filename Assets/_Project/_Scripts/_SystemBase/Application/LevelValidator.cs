using System;
using System.Collections.Generic;
using System.Linq;
using Meowdoku.Domain;
using Meowdoku.Domain.Rules;

namespace Meowdoku.Application
{
    public sealed class LevelValidator
    {
        private readonly IRuleEngine _ruleEngine;

        public LevelValidator(IRuleEngine ruleEngine)
        {
            _ruleEngine = ruleEngine ?? throw new ArgumentNullException(nameof(ruleEngine));
        }

        public LevelValidationResult Validate(PuzzleDefinition puzzleDefinition, int? expectedRegionCount = null)
        {
            if (puzzleDefinition == null)
                throw new ArgumentNullException(nameof(puzzleDefinition));

            var errors = new List<string>();
            var level = puzzleDefinition.Level;

            ValidateRegionCount(level, expectedRegionCount, errors);
            ValidateRegionConnectivity(level, errors);
            ValidateSolution(puzzleDefinition, errors);

            return new LevelValidationResult(errors);
        }

        private static void ValidateRegionCount(
            LevelData level,
            int? expectedRegionCount,
            ICollection<string> errors)
        {
            var regionIds = new HashSet<int>(level.RegionIds);
            if (regionIds.Count == 0)
                errors.Add("Level must contain at least one region.");

            if (expectedRegionCount.HasValue && regionIds.Count != expectedRegionCount.Value)
                errors.Add($"Expected {expectedRegionCount.Value} regions, found {regionIds.Count}.");
        }

        private static void ValidateRegionConnectivity(LevelData level, ICollection<string> errors)
        {
            var cellsByRegion = new Dictionary<int, List<CellIndex>>();

            for (var y = 0; y < level.Height; y++)
            {
                for (var x = 0; x < level.Width; x++)
                {
                    var regionId = level.GetRegionId(x, y);
                    if (!cellsByRegion.ContainsKey(regionId))
                        cellsByRegion.Add(regionId, new List<CellIndex>());

                    cellsByRegion[regionId].Add(new CellIndex(x, y));
                }
            }

            foreach (var pair in cellsByRegion)
            {
                if (!IsConnected(level, pair.Key, pair.Value))
                    errors.Add($"Region {pair.Key} is not 4-way connected.");
            }
        }

        private void ValidateSolution(PuzzleDefinition puzzleDefinition, ICollection<string> errors)
        {
            var level = puzzleDefinition.Level;
            var state = new BoardState(level.Width, level.Height);

            foreach (var cat in puzzleDefinition.Solution.CatPositions)
                state.SetCell(cat.X, cat.Y, CellState.Cat);

            foreach (var result in _ruleEngine.EvaluateAll(level, state))
            {
                foreach (var violation in result.Violations)
                {
                    errors.Add(
                        $"{result.RuleId}: {violation.Kind} at {violation.Cell} - {violation.Message}");
                }
            }
        }

        private static bool IsConnected(LevelData level, int regionId, IReadOnlyCollection<CellIndex> cells)
        {
            if (cells.Count == 0)
                return false;

            var remaining = new HashSet<CellIndex>(cells);
            var queue = new Queue<CellIndex>();
            var first = cells.First();

            remaining.Remove(first);
            queue.Enqueue(first);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                EnqueueIfSameRegion(level, regionId, current.X + 1, current.Y, remaining, queue);
                EnqueueIfSameRegion(level, regionId, current.X - 1, current.Y, remaining, queue);
                EnqueueIfSameRegion(level, regionId, current.X, current.Y + 1, remaining, queue);
                EnqueueIfSameRegion(level, regionId, current.X, current.Y - 1, remaining, queue);
            }

            return remaining.Count == 0;
        }

        private static void EnqueueIfSameRegion(
            LevelData level,
            int regionId,
            int x,
            int y,
            ISet<CellIndex> remaining,
            Queue<CellIndex> queue)
        {
            if (!level.IsWithinBounds(x, y))
                return;
            if (level.GetRegionId(x, y) != regionId)
                return;

            var next = new CellIndex(x, y);
            if (!remaining.Remove(next))
                return;

            queue.Enqueue(next);
        }
    }
}
