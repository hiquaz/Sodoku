using System.Collections.Generic;
using Meowdoku.Domain;
using Meowdoku.Domain.Rules;

public class ColumnRule : IRule
{
    public string RuleId => "column";
    public RuleResult Evaluate(LevelData level, BoardState state)
    {
        return new RuleResult(RuleId, new List<RuleViolation>());
    }
}