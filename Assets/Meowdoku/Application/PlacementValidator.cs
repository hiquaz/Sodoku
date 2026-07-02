using System;
using System.Collections.Generic;
using Meowdoku.Domain;
using Meowdoku.Domain.Rules;

namespace Meowdoku.Application
{
    public sealed class PlacementValidator : IPlacementValidator
    {
        private readonly IReadOnlyList<IRule> _rules;

        public PlacementValidator(IReadOnlyList<IRule> rules)
        {
            _rules = rules ?? throw new ArgumentNullException(nameof(rules));
        }

        public bool CanPlaceCat(LevelData level, BoardState state, int x, int y)
        {
            if (!level.IsWithinBounds(x, y))
                return false;

            if (state.GetCell(x, y) == CellState.Cat)
                return false;

            var probe = state.Clone();
            probe.SetCell(x, y, CellState.Cat);

            foreach (var rule in _rules)
            {
                var result = rule.Evaluate(level, probe);
                if (result.HasErrors)
                    return false;
            }

            return true;
        }

        public bool CanToggleCross(LevelData level, BoardState state, int x, int y)
        {
            if (!level.IsWithinBounds(x, y))
                return false;

            var cell = state.GetCell(x, y);
            return cell is CellState.Empty or CellState.Cross;
        }
    }

}

