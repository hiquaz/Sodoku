using System.Collections.Generic;
using Meowdoku.Domain;
using Meowdoku.Domain.Rules;

public sealed class RegionRule: IRule
{
    public string RuleId => "region";

    public RuleResult Evaluate(LevelData level, BoardState state)
    {
        var catsByRegion = new Dictionary<int, List<CellIndex>>();

        for (var y = 0; y < level.Height; y++)
        {
            for (var x = 0; x < level.Width; x++)
            {
                var regionId = level.GetRegionId(x, y);
                if (!catsByRegion.ContainsKey(regionId))
                    catsByRegion.Add(regionId, new List<CellIndex>());

                if (state.GetCell(x, y) == CellState.Cat)
                    catsByRegion[regionId].Add(new CellIndex(x, y));
            }
        }

        var violations = new List<RuleViolation>();

        foreach (var pair in catsByRegion)
        {
            var regionId = pair.Key;
            var catCells = pair.Value;

            switch (catCells.Count)
            {
                case 0:
                    violations.Add(new RuleViolation(
                        ViolationKind.MissingCatInRegion,
                        ViolationSeverity.Incomplete,
                        FindFirstCellInRegion(level, regionId),
                        $"Region {regionId} has no cat."));
                    break;
                case 1:
                    break;
                default:
                    foreach (var cell in catCells)
                    {
                        violations.Add(new RuleViolation(
                            ViolationKind.DuplicateInRegion,
                            ViolationSeverity.Error,
                            cell,
                            $"Region {regionId} has more than one cat."));
                    }

                    break;
            }
        }

        return new RuleResult(RuleId, violations);
    }

    private static CellIndex FindFirstCellInRegion(LevelData level, int regionId)
    {
        for (var y = 0; y < level.Height; y++)
        {
            for (var x = 0; x < level.Width; x++)
            {
                if (level.GetRegionId(x, y) == regionId)
                    return new CellIndex(x, y);
            }
        }

        return new CellIndex(0, 0);
    }
}
