using System;
using System.Collections.Generic;
using Meowdoku.Domain;
using Meowdoku.Domain.Rules;

namespace Meowdoku.Application
{
    public sealed class RuleEngine : IRuleEngine
    {
        private readonly IReadOnlyList<IRule> _rules;

        public RuleEngine(IReadOnlyList<IRule> rules)
        {
            _rules = rules ?? throw new ArgumentNullException(nameof(rules));
            if (_rules.Count == 0)
                throw new ArgumentException("At least one rule is required.", nameof(rules));
        }

        public IReadOnlyList<RuleResult> EvaluateAll(LevelData level, BoardState state)
        {
            var results = new RuleResult[_rules.Count];

            for (var i = 0; i < _rules.Count; i++)
                results[i] = _rules[i].Evaluate(level, state);

            return results;
        }

        public bool IsSatisfied(LevelData level, BoardState state)
        {
            foreach (var rule in _rules)
            {
                var result = rule.Evaluate(level, state);
                if (result.HasErrors || !result.IsComplete)
                    return false;
            }

            return true;
        }
    }

}

