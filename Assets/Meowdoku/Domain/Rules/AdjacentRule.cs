using System.Collections.Generic;
using Meowdoku.Domain;
using Meowdoku.Domain.Rules;

public class AdjacentRule: IRule
{
    public string RuleId => "adjacent";
    public RuleResult Evaluate(LevelData level, BoardState state)
    {
        return new RuleResult(RuleId, new List<RuleViolation>());
    }
}