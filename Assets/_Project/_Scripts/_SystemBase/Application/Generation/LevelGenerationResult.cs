using System;
using System.Collections.Generic;
using Meowdoku.Application.Solving;
using Meowdoku.Domain;

namespace Meowdoku.Application.Generation
{
    public sealed class LevelGenerationResult
    {
        public bool Success => PuzzleDefinition != null;
        public PuzzleDefinition PuzzleDefinition { get; }
        public DifficultyRating DifficultyRating { get; }
        public string Error { get; }

        private LevelGenerationResult(PuzzleDefinition puzzleDefinition, DifficultyRating difficultyRating, string error)
        {
            PuzzleDefinition = puzzleDefinition;
            DifficultyRating = difficultyRating;
            Error = error;
        }

        public static LevelGenerationResult Succeeded(PuzzleDefinition puzzleDefinition)
            => new LevelGenerationResult(puzzleDefinition, null, string.Empty);

        public static LevelGenerationResult Succeeded(PuzzleDefinition puzzleDefinition, DifficultyRating difficultyRating)
            => new LevelGenerationResult(puzzleDefinition, difficultyRating, string.Empty);

        public static LevelGenerationResult Failed(string error)
            => new LevelGenerationResult(null, null, error);
    }
}
