using System;

namespace Meowdoku.Application.Generation
{
    public readonly struct LevelGenerationRequest
    {
        public int Width { get; }
        public int Height { get; }
        public int CatCount { get; }
        public int Seed { get; }
        public int MaxAttempts { get; }
        public int DifficultyScore { get; }

        public LevelGenerationRequest(
            int width,
            int height,
            int catCount,
            int seed = 0,
            int maxAttempts = 100,
            int difficultyScore = 1)
        {
            if (width <= 0)
                throw new ArgumentOutOfRangeException(nameof(width));
            if (height <= 0)
                throw new ArgumentOutOfRangeException(nameof(height));
            if (catCount <= 0)
                throw new ArgumentOutOfRangeException(nameof(catCount));
            if (maxAttempts <= 0)
                throw new ArgumentOutOfRangeException(nameof(maxAttempts));
            if (difficultyScore <= 0)
                throw new ArgumentOutOfRangeException(nameof(difficultyScore));

            Width = width;
            Height = height;
            CatCount = catCount;
            Seed = seed;
            MaxAttempts = maxAttempts;
            DifficultyScore = difficultyScore;
        }
    }
}
