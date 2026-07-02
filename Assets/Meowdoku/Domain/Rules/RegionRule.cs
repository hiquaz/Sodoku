using System.Collections.Generic;
using Meowdoku.Domain;
using Meowdoku.Domain.Rules;

public class RegionRule: IRule
{
    public string RuleId => "region";
    public RuleResult Evaluate(LevelData level, BoardState state)
    {
        return new RuleResult(RuleId, new List<RuleViolation>());
    }
}