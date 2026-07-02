namespace Meowdoku.Domain.Rules
{
    public interface IRule
    {
        string RuleId { get; }
        RuleResult Evaluate(LevelData level, BoardState state);
    }

}

