using System;

namespace Meowdoku.Domain
{
    /// <summary>
    /// Mutable runtime board. Does not duplicate static level information.
    /// </summary>
    public sealed class BoardState
    {
        private readonly CellState[] _cells;

        public int Width { get; }
        public int Height { get; }

        public BoardState(int width, int height)
        {
            if (width <= 0)
                throw new ArgumentOutOfRangeException(nameof(width));
            if (height <= 0)
                throw new ArgumentOutOfRangeException(nameof(height));

            Width = width;
            Height = height;
            _cells = new CellState[width * height];
        }

        private BoardState(int width, int height, CellState[] cells)
        {
            Width = width;
            Height = height;
            _cells = cells;
        }

        public CellState GetCell(int x, int y)
        {
            ValidateCoordinates(x, y);
            return _cells[y * Width + x];
        }

        public void SetCell(int x, int y, CellState state)
        {
            ValidateCoordinates(x, y);
            _cells[y * Width + x] = state;
        }

        public int CountCells(CellState state)
        {
            var count = 0;
            for (var i = 0; i < _cells.Length; i++)
            {
                if (_cells[i] == state)
                    count++;
            }

            return count;
        }

        public BoardState Clone()
        {
            var copy = new CellState[_cells.Length];
            Array.Copy(_cells, copy, _cells.Length);
            return new BoardState(Width, Height, copy);
        }

        public bool IsWithinBounds(int x, int y)
            => x >= 0 && x < Width && y >= 0 && y < Height;

        private void ValidateCoordinates(int x, int y)
        {
            if (!IsWithinBounds(x, y))
                throw new ArgumentOutOfRangeException(
                    $"Cell ({x}, {y}) is outside board bounds {Width}x{Height}.");
        }
    }

}

