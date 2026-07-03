using System.Collections.Generic;
using Meowdoku.Domain;
using Meowdoku.Domain.Rules;

public sealed class ColumnRule : IRule
{
    public string RuleId => "column";

    public RuleResult Evaluate(LevelData level, BoardState state)
    {
        var violations = new List<RuleViolation>();

        for (var x = 0; x < level.Width; x++)
        {
            var catCells = new List<CellIndex>();

            for (var y = 0; y < level.Height; y++)
            {
                if (state.GetCell(x, y) == CellState.Cat)
                    catCells.Add(new CellIndex(x, y));
            }

            if (catCells.Count <= 1)
                continue;

            foreach (var cell in catCells)
            {
                violations.Add(new RuleViolation(
                    ViolationKind.DuplicateInColumn,
                    ViolationSeverity.Error,
                    cell,
                    $"Column {x} has more than one cat."));
            }
        }

        return new RuleResult(RuleId, violations);
    }
}
