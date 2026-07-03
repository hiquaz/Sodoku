using System;
using System.Collections.Generic;

namespace Meowdoku.Domain
{
    /// <summary>
    /// Immutable answer data. Cross marks are runtime-only and are not part of the solution.
    /// </summary>
    public sealed class LevelSolution
    {
        private readonly HashSet<int> _catFlatIndices;

        public int Width { get; }
        public int Height { get; }
        public IReadOnlyList<CellIndex> CatPositions { get; }

        public LevelSolution(int width, int height, IReadOnlyList<CellIndex> catPositions)
        {
            if (width <= 0)
                throw new ArgumentOutOfRangeException(nameof(width));
            if (height <= 0)
                throw new ArgumentOutOfRangeException(nameof(height));
            if (catPositions == null)
                throw new ArgumentNullException(nameof(catPositions));

            Width = width;
            Height = height;

            var copy = new CellIndex[catPositions.Count];
            var flatIndices = new HashSet<int>();

            for (var i = 0; i < catPositions.Count; i++)
            {
                var position = catPositions[i];
                ValidateCoordinates(position.X, position.Y);

                var flatIndex = position.ToFlatIndex(width);
                if (!flatIndices.Add(flatIndex))
                    throw new ArgumentException($"Duplicate solution cat at {position}.", nameof(catPositions));

                copy[i] = position;
            }

            CatPositions = copy;
            _catFlatIndices = flatIndices;
        }

        public bool IsCatAt(int x, int y)
        {
            ValidateCoordinates(x, y);
            return _catFlatIndices.Contains(y * Width + x);
        }

        private void ValidateCoordinates(int x, int y)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height)
                throw new ArgumentOutOfRangeException(
                    $"Cell ({x}, {y}) is outside solution bounds {Width}x{Height}.");
        }
    }
}
