using System.Collections.Generic;

namespace Meowdoku.Domain.Rules
{
    public sealed class RowRule : IRule
    {
        public string RuleId => "row";

        public RuleResult Evaluate(LevelData level, BoardState state)
        {
            var violations = new List<RuleViolation>();

            for (var y = 0; y < level.Height; y++)
            {
                var catCells = new List<CellIndex>();

                for (var x = 0; x < level.Width; x++)
                {
                    if (state.GetCell(x, y) == CellState.Cat)
                        catCells.Add(new CellIndex(x, y));
                }

                switch (catCells.Count)
                {
                    case 0:
                        violations.Add(new RuleViolation(
                            ViolationKind.MissingCatInRow,
                            ViolationSeverity.Incomplete,
                            new CellIndex(0, y),
                            $"Row {y} has no cat."));
                        break;

                    case 1:
                        break;

                    default:
                        foreach (var cell in catCells)
                        {
                            violations.Add(new RuleViolation(
                                ViolationKind.DuplicateInRow,
                                ViolationSeverity.Error,
                                cell,
                                $"Row {y} has more than one cat."));
                        }

                        break;
                }
            }

            return new RuleResult(RuleId, violations);
        }
    }

}

