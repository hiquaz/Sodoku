using System;
using Meowdoku.Application.Solving;
using Meowdoku.Domain;

namespace Meowdoku.Application.Generation
{
    public sealed class DifficultyFilteredLevelGenerator
    {
        private readonly ILevelGenerator _generator;
        private readonly PuzzleDifficultyRater _difficultyRater;

        public DifficultyFilteredLevelGenerator(ILevelGenerator generator, PuzzleDifficultyRater difficultyRater)
        {
            _generator = generator ?? throw new ArgumentNullException(nameof(generator));
            _difficultyRater = difficultyRater ?? throw new ArgumentNullException(nameof(difficultyRater));
        }

        public LevelGenerationResult Generate(LevelGenerationRequest request, DifficultyLevel targetDifficulty)
        {
            for (var attempt = 0; attempt < request.MaxAttempts; attempt++)
            {
                var candidateRequest = new LevelGenerationRequest(
                    request.Width,
                    request.Height,
                    request.CatCount,
                    request.Seed + attempt,
                    1);
                var result = _generator.Generate(candidateRequest);
                if (!result.Success)
                    continue;

                var rating = _difficultyRater.Rate(result.PuzzleDefinition);
                if (rating.Level == targetDifficulty)
                    return result;
            }

            return LevelGenerationResult.Failed($"Could not generate a {targetDifficulty} level in {request.MaxAttempts} attempts.");
        }
    }
}
