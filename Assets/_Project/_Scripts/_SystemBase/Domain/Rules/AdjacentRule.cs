using System.Collections.Generic;
using Meowdoku.Domain;
using Meowdoku.Domain.Rules;

public sealed class AdjacentRule: IRule
{
    public string RuleId => "adjacent";

    public RuleResult Evaluate(LevelData level, BoardState state)
    {
        var violations = new List<RuleViolation>();

        for (var y = 0; y < level.Height; y++)
        {
            for (var x = 0; x < level.Width; x++)
            {
                if (state.GetCell(x, y) != CellState.Cat)
                    continue;

                for (var dy = -1; dy <= 1; dy++)
                {
                    for (var dx = -1; dx <= 1; dx++)
                    {
                        if (dx == 0 && dy == 0)
                            continue;

                        var neighborX = x + dx;
                        var neighborY = y + dy;

                        if (!level.IsWithinBounds(neighborX, neighborY))
                            continue;
                        if (state.GetCell(neighborX, neighborY) != CellState.Cat)
                            continue;

                        violations.Add(new RuleViolation(
                            ViolationKind.AdjacentCats,
                            ViolationSeverity.Error,
                            new CellIndex(x, y),
                            $"Cat at ({x}, {y}) touches another cat."));
                    }
                }
            }
        }

        return new RuleResult(RuleId, violations);
    }
}
