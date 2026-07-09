using System;
using System.Collections.Generic;
using Meowdoku.Application.Solving;

namespace Meowdoku.Application.Generation
{
    public sealed class DifficultyScoreLevelGenerator
    {
        private readonly ILevelGenerator _candidateGenerator;
        private readonly PuzzleDifficultyRater _difficultyRater;

        public DifficultyScoreLevelGenerator(ILevelGenerator candidateGenerator, PuzzleDifficultyRater difficultyRater)
        {
            _candidateGenerator = candidateGenerator ?? throw new ArgumentNullException(nameof(candidateGenerator));
            _difficultyRater = difficultyRater ?? throw new ArgumentNullException(nameof(difficultyRater));
        }

        public LevelGenerationResult Generate(LevelGenerationRequest request)
        {
            var baseSeed = request.Seed == 0 ? Environment.TickCount : request.Seed;
            LevelGenerationResult bestResult = null;
            var bestDistance = int.MaxValue;

            for (var attempt = 0; attempt < request.MaxAttempts; attempt++)
            {
                var candidateRequest = new LevelGenerationRequest(
                    request.Width,
                    request.Height,
                    request.CatCount,
                    baseSeed + attempt,
                    1,
                    request.DifficultyScore);

                var candidate = _candidateGenerator.Generate(candidateRequest);
                if (!candidate.Success)
                    continue;

                var rating = _difficultyRater.Rate(candidate.PuzzleDefinition);
                if (!rating.HasUniqueSolution)
                    continue;

                var distance = Math.Abs(rating.Score - request.DifficultyScore);
                if (bestResult == null || distance < bestDistance)
                {
                    bestDistance = distance;
                    bestResult = LevelGenerationResult.Succeeded(candidate.PuzzleDefinition, rating);
                }

                if (distance == 0)
                    break;
            }

            return bestResult ?? LevelGenerationResult.Failed(
                $"Could not generate a unique level near difficulty score {request.DifficultyScore} in {request.MaxAttempts} attempts.");
        }

        public IReadOnlyList<LevelGenerationResult> GenerateMany(
            int width,
            int height,
            int catCount,
            int seed,
            IReadOnlyList<int> difficultyScores,
            int maxAttemptsPerLevel = 100)
        {
            if (difficultyScores == null)
                throw new ArgumentNullException(nameof(difficultyScores));

            var results = new List<LevelGenerationResult>(difficultyScores.Count);
            var baseSeed = seed == 0 ? Environment.TickCount : seed;

            for (var i = 0; i < difficultyScores.Count; i++)
            {
                var request = new LevelGenerationRequest(
                    width,
                    height,
                    catCount,
                    baseSeed + i * 1000003,
                    maxAttemptsPerLevel,
                    difficultyScores[i]);

                results.Add(Generate(request));
            }

            return results;
        }

        public IReadOnlyList<LevelGenerationResult> GenerateMany(
            int width,
            int height,
            int catCount,
            int difficultyScore,
            int levelCount,
            int maxAttemptsPerLevel = 100)
        {
            if (levelCount <= 0)
                throw new ArgumentOutOfRangeException(nameof(levelCount));

            var results = new List<LevelGenerationResult>(levelCount);
            var baseSeed = Environment.TickCount;

            for (var i = 0; i < levelCount; i++)
            {
                var request = new LevelGenerationRequest(
                    width,
                    height,
                    catCount,
                    baseSeed + i * 1000003,
                    maxAttemptsPerLevel,
                    difficultyScore);

                results.Add(Generate(request));
            }

            return results;
        }

        public LevelGenerationResult GenerateWithFlexibleCatCount(LevelGenerationRequest request)
        {
            var maxCatCount = Math.Min(request.Width, request.Height);
            LevelGenerationResult bestResult = null;
            var bestDistance = int.MaxValue;

            for (var catCount = request.CatCount; catCount <= maxCatCount; catCount++)
            {
                var adjustedRequest = new LevelGenerationRequest(
                    request.Width,
                    request.Height,
                    catCount,
                    request.Seed,
                    request.MaxAttempts,
                    request.DifficultyScore);

                var result = Generate(adjustedRequest);
                if (!result.Success)
                    continue;

                var distance = Math.Abs(result.DifficultyRating.Score - request.DifficultyScore);
                if (bestResult == null || distance < bestDistance)
                {
                    bestResult = result;
                    bestDistance = distance;
                }

                if (distance == 0)
                    break;
            }

            return bestResult ?? LevelGenerationResult.Failed(
                $"Could not generate a unique level near difficulty score {request.DifficultyScore} with cat count {request.CatCount}..{maxCatCount}.");
        }

        public IReadOnlyList<LevelGenerationResult> GenerateManyWithFlexibleCatCount(
            int width,
            int height,
            int catCount,
            int difficultyScore,
            int levelCount,
            int maxAttemptsPerLevel = 100)
        {
            if (levelCount <= 0)
                throw new ArgumentOutOfRangeException(nameof(levelCount));

            var results = new List<LevelGenerationResult>(levelCount);
            var baseSeed = Environment.TickCount;

            for (var i = 0; i < levelCount; i++)
            {
                var request = new LevelGenerationRequest(
                    width,
                    height,
                    catCount,
                    baseSeed + i * 1000003,
                    maxAttemptsPerLevel,
                    difficultyScore);

                results.Add(GenerateWithFlexibleCatCount(request));
            }

            return results;
        }
    }
}


