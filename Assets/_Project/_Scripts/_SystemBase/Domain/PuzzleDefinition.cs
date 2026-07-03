using System;

namespace Meowdoku.Domain
{
    /// <summary>
    /// Complete immutable puzzle package: level layout plus its stored answer.
    /// </summary>
    public sealed class PuzzleDefinition
    {
        public LevelData Level { get; }
        public LevelSolution Solution { get; }

        public PuzzleDefinition(LevelData level, LevelSolution solution)
        {
            Level = level ?? throw new ArgumentNullException(nameof(level));
            Solution = solution ?? throw new ArgumentNullException(nameof(solution));

            if (level.Width != solution.Width || level.Height != solution.Height)
                throw new ArgumentException("Level and solution dimensions must match.", nameof(solution));
        }
    }
}
