using System;
using System.Collections.Generic;
using Meowdoku.Domain;

namespace Meowdoku.Application.Solving
{
    public sealed class PuzzleDifficultyRater
    {
        private readonly PuzzleSolutionCounter _solutionCounter;

        public PuzzleDifficultyRater(PuzzleSolutionCounter solutionCounter)
        {
            _solutionCounter = solutionCounter ?? throw new ArgumentNullException(nameof(solutionCounter));
        }

        public DifficultyRating Rate(PuzzleDefinition puzzleDefinition)
        {
            if (puzzleDefinition == null)
                throw new ArgumentNullException(nameof(puzzleDefinition));

            var solutionCount = _solutionCounter.CountSolutions(puzzleDefinition.Level, 2);
            if (solutionCount != 1)
                return new DifficultyRating(DifficultyLevel.Invalid, 0, solutionCount, Array.Empty<SolveStep>());

            var steps = new List<SolveStep>();
            var solvedRegions = new HashSet<int>();
            var eliminated = new HashSet<CellIndex>();
            var regions = BuildRegions(puzzleDefinition.Level);
            var initialCandidateCount = CountInitialCandidates(regions);
            var initialObviousMoveCount = CountInitialObviousMoves(regions);
            var progress = true;
            var usedMediumTechnique = false;

            while (progress && solvedRegions.Count < regions.Count)
            {
                progress = false;

                foreach (var pair in regions)
                {
                    if (solvedRegions.Contains(pair.Key))
                        continue;

                    var candidates = GetLiveCandidates(pair.Value, solvedRegions, eliminated, puzzleDefinition.Level, puzzleDefinition.Solution);
                    if (candidates.Count != 1)
                        continue;

                    var cat = candidates[0];
                    solvedRegions.Add(pair.Key);
                    EliminateBecauseCat(cat, puzzleDefinition.Level, eliminated);
                    steps.Add(new SolveStep(
                        SolveTechnique.RegionSingle,
                        pair.Key,
                        cat,
                        $"Region {pair.Key} has one remaining candidate."));
                    progress = true;
                }

                if (progress)
                    continue;

                foreach (var pair in regions)
                {
                    if (solvedRegions.Contains(pair.Key))
                        continue;

                    var candidates = GetLiveCandidates(pair.Value, solvedRegions, eliminated, puzzleDefinition.Level, puzzleDefinition.Solution);
                    if (candidates.Count <= 1)
                        continue;

                    if (TryApplyLockedLine(pair.Key, candidates, regions, solvedRegions, eliminated, true, steps))
                    {
                        usedMediumTechnique = true;
                        progress = true;
                    }

                    if (TryApplyLockedLine(pair.Key, candidates, regions, solvedRegions, eliminated, false, steps))
                    {
                        usedMediumTechnique = true;
                        progress = true;
                    }
                }
            }

            if (solvedRegions.Count < regions.Count)
            {
                steps.Add(new SolveStep(
                    SolveTechnique.SearchRequired,
                    -1,
                    new CellIndex(0, 0),
                    "Logical rater stalled; search or stronger techniques are required."));

                var hardScore = CalculateScore(
                    regions.Count,
                    initialCandidateCount,
                    initialObviousMoveCount,
                    steps.Count,
                    true,
                    true);

                return new DifficultyRating(
                    DifficultyLevel.Hard,
                    hardScore,
                    solutionCount,
                    steps,
                    initialCandidateCount,
                    initialObviousMoveCount,
                    true);
            }

            var score = CalculateScore(
                regions.Count,
                initialCandidateCount,
                initialObviousMoveCount,
                steps.Count,
                usedMediumTechnique,
                false);
            var level = usedMediumTechnique || score >= 6
                ? DifficultyLevel.Medium
                : DifficultyLevel.Easy;

            return new DifficultyRating(
                level,
                score,
                solutionCount,
                steps,
                initialCandidateCount,
                initialObviousMoveCount,
                false);
        }


        private static int CalculateScore(
            int regionCount,
            int initialCandidateCount,
            int initialObviousMoveCount,
            int logicalStepCount,
            bool usedMediumTechnique,
            bool searchRequired)
        {
            var averageCandidates = regionCount == 0 ? 0 : initialCandidateCount / regionCount;
            var nonObviousRegions = Math.Max(0, regionCount - initialObviousMoveCount);

            var score = 1;
            score += averageCandidates / 2;
            score += nonObviousRegions / 3;
            score += logicalStepCount / 2;

            if (usedMediumTechnique)
                score += 1;
            if (searchRequired)
                score += 3;

            return Math.Max(1, score);
        }

        private static int CountInitialCandidates(IReadOnlyDictionary<int, List<CellIndex>> regions)
        {
            var count = 0;
            foreach (var pair in regions)
                count += pair.Value.Count;

            return count;
        }

        private static int CountInitialObviousMoves(IReadOnlyDictionary<int, List<CellIndex>> regions)
        {
            var count = 0;
            foreach (var pair in regions)
            {
                if (pair.Value.Count == 1)
                    count++;
            }

            return count;
        }
        private static bool TryApplyLockedLine(
            int sourceRegionId,
            IReadOnlyList<CellIndex> sourceCandidates,
            IReadOnlyDictionary<int, List<CellIndex>> regions,
            ISet<int> solvedRegions,
            ISet<CellIndex> eliminated,
            bool useRow,
            ICollection<SolveStep> steps)
        {
            var line = useRow ? sourceCandidates[0].Y : sourceCandidates[0].X;
            for (var i = 1; i < sourceCandidates.Count; i++)
            {
                var candidateLine = useRow ? sourceCandidates[i].Y : sourceCandidates[i].X;
                if (candidateLine != line)
                    return false;
            }

            var changed = false;
            foreach (var pair in regions)
            {
                if (pair.Key == sourceRegionId || solvedRegions.Contains(pair.Key))
                    continue;

                foreach (var cell in pair.Value)
                {
                    var cellLine = useRow ? cell.Y : cell.X;
                    if (cellLine != line)
                        continue;
                    if (eliminated.Add(cell))
                        changed = true;
                }
            }

            if (!changed)
                return false;

            steps.Add(new SolveStep(
                useRow ? SolveTechnique.LockedRegionRow : SolveTechnique.LockedRegionColumn,
                sourceRegionId,
                sourceCandidates[0],
                useRow
                    ? $"Region {sourceRegionId} is locked to row {line}."
                    : $"Region {sourceRegionId} is locked to column {line}."));

            return true;
        }

        private static List<CellIndex> GetLiveCandidates(
            IReadOnlyList<CellIndex> regionCells,
            ISet<int> solvedRegions,
            ISet<CellIndex> eliminated,
            LevelData level,
            LevelSolution solution)
        {
            var candidates = new List<CellIndex>();

            for (var i = 0; i < regionCells.Count; i++)
            {
                var cell = regionCells[i];
                if (eliminated.Contains(cell))
                    continue;

                candidates.Add(cell);
            }

            return candidates;
        }

        private static void EliminateBecauseCat(CellIndex cat, LevelData level, ISet<CellIndex> eliminated)
        {
            for (var x = 0; x < level.Width; x++)
                eliminated.Add(new CellIndex(x, cat.Y));
            for (var y = 0; y < level.Height; y++)
                eliminated.Add(new CellIndex(cat.X, y));

            for (var dy = -1; dy <= 1; dy++)
            {
                for (var dx = -1; dx <= 1; dx++)
                {
                    var x = cat.X + dx;
                    var y = cat.Y + dy;
                    if (level.IsWithinBounds(x, y))
                        eliminated.Add(new CellIndex(x, y));
                }
            }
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
    }
}



