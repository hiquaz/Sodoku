using System;

namespace Meowdoku.Domain.Rules
{
    public enum ViolationSeverity
    {
        Error = 0,
        Incomplete = 1
    }

    public enum ViolationKind
    {
        DuplicateInRow = 0,
        DuplicateInColumn = 1,
        DuplicateInRegion = 2,
        AdjacentCats = 3,
        MissingCatInRow = 10,
        MissingCatInColumn = 11,
        MissingCatInRegion = 12
    }

    public readonly struct RuleViolation : IEquatable<RuleViolation>
    {
        public ViolationKind Kind { get; }
        public ViolationSeverity Severity { get; }
        public CellIndex Cell { get; }
        public string Message { get; }

        public RuleViolation(
            ViolationKind kind,
            ViolationSeverity severity,
            CellIndex cell,
            string message)
        {
            Kind = kind;
            Severity = severity;
            Cell = cell;
            Message = message;
        }

        public bool Equals(RuleViolation other)
            => Kind == other.Kind
               && Severity == other.Severity
               && Cell.Equals(other.Cell)
               && Message == other.Message;

        public override bool Equals(object? obj) => obj is RuleViolation other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Kind, Severity, Cell, Message);
    }

}

