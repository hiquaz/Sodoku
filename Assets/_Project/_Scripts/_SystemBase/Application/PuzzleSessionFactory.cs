using System;
using System.Collections.Generic;
using System.Linq;
using Meowdoku.Domain;
using Meowdoku.Domain.Rules;

namespace Meowdoku.Application
{
    /// <summary>
    /// Manual composition root for early iterations. Replace with DI container later.
    /// </summary>
    public static class PuzzleSessionFactory
    {
        public static PuzzleSession Create(LevelData level, IEnumerable<IRule>? rules = null)
        {
            //ArgumentNullException.ThrowIfNull(level);

            var ruleList = (rules ?? DefaultRules()).ToArray();
            var ruleEngine = new RuleEngine(ruleList);
            var placementValidator = new PlacementValidator(ruleList);

            return new PuzzleSession(level, placementValidator, ruleEngine);
        }

        public static PuzzleSession Create(PuzzleDefinition puzzleDefinition, IEnumerable<IRule>? rules = null)
        {
            if (puzzleDefinition == null)
                throw new ArgumentNullException(nameof(puzzleDefinition));

            var ruleList = (rules ?? DefaultRules()).ToArray();
            var ruleEngine = new RuleEngine(ruleList);
            var placementValidator = new PlacementValidator(ruleList);

            return new PuzzleSession(puzzleDefinition, placementValidator, ruleEngine);
        }

        public static IEnumerable<IRule> DefaultRules()
        {
            yield return new RowRule();
            yield return new ColumnRule();
            yield return new RegionRule();
            yield return new AdjacentRule();
        }
    }

}

