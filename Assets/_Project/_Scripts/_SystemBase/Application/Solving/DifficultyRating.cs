using System;
using System.Collections.Generic;

namespace Meowdoku.Application.Solving
{
    public sealed class DifficultyRating
    {
        public DifficultyLevel Level { get; }
        public int Score { get; }
        public int SolutionCount { get; }
        public bool HasUniqueSolution => SolutionCount == 1;
        public IReadOnlyList<SolveStep> Steps { get; }

        public DifficultyRating(
            DifficultyLevel level,
            int score,
            int solutionCount,
            IReadOnlyList<SolveStep> steps)
        {
            Level = level;
            Score = score;
            SolutionCount = solutionCount;
            Steps = steps ?? throw new ArgumentNullException(nameof(steps));
        }
    }
}
