using System.Collections.Generic;
using Meowdoku.Domain;
using Meowdoku.Domain.Rules;

namespace Meowdoku.Application
{
    public interface IRuleEngine
    {
        IReadOnlyList<RuleResult> EvaluateAll(LevelData level, BoardState state);
        bool IsSatisfied(LevelData level, BoardState state);
    }
}


