using System;
using System.Collections.Generic;

namespace Meowdoku.Domain
{
    /// <summary>
    /// Immutable puzzle definition. Never mutated during gameplay.
    /// </summary>
    public sealed class LevelData
    {
        public int Width { get; }
        public int Height { get; }
        public IReadOnlyList<int> RegionIds { get; }

        public LevelData(int width, int height, IReadOnlyList<int> regionIds)
        {
            if (width <= 0)
                throw new ArgumentOutOfRangeException(nameof(width));
            if (height <= 0)
                throw new ArgumentOutOfRangeException(nameof(height));
            if (regionIds == null)
                throw new ArgumentNullException(nameof(regionIds));
            if (regionIds.Count != width * height)
                throw new ArgumentException(
                    $"Expected {width * height} region ids, got {regionIds.Count}.",
                    nameof(regionIds));

            Width = width;
            Height = height;
            RegionIds = regionIds;
        }

        public int GetRegionId(int x, int y)
        {
            ValidateCoordinates(x, y);
            return RegionIds[y * Width + x];
        }

        public bool IsWithinBounds(int x, int y)
            => x >= 0 && x < Width && y >= 0 && y < Height;

        public void ValidateCoordinates(int x, int y)
        {
            if (!IsWithinBounds(x, y))
                throw new ArgumentOutOfRangeException(
                    $"Cell ({x}, {y}) is outside board bounds {Width}x{Height}.");
        }
    }

}

