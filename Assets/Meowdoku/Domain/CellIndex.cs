using System;

namespace Meowdoku.Domain
{
    public readonly struct CellIndex : IEquatable<CellIndex>
    {
        public int X { get; }
        public int Y { get; }

        public CellIndex(int x, int y)
        {
            X = x;
            Y = y;
        }

        public int ToFlatIndex(int width) => Y * width + X;

        public static CellIndex FromFlatIndex(int flatIndex, int width)
            => new(flatIndex % width, flatIndex / width);

        public bool Equals(CellIndex other) => X == other.X && Y == other.Y;

        public override bool Equals(object? obj) => obj is CellIndex other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(X, Y);

        public static bool operator ==(CellIndex left, CellIndex right) => left.Equals(right);

        public static bool operator !=(CellIndex left, CellIndex right) => !left.Equals(right);

        public override string ToString() => $"({X}, {Y})";
    }

}

