using System;
using System.Collections.Generic;
using Meowdoku.Domain;
using Meowdoku.Domain.Commands;
using Meowdoku.Domain.Rules;

namespace Meowdoku.Application
{
    public sealed class PuzzleSession
    {
        private readonly IPlacementValidator _placementValidator;
        private readonly IRuleEngine _ruleEngine;

        public LevelData Level { get; }
        public BoardState State { get; }
        public CommandHistory History { get; }

        public PuzzleSession(
            LevelData level,
            IPlacementValidator placementValidator,
            IRuleEngine ruleEngine)
        {
            Level = level ?? throw new ArgumentNullException(nameof(level));
            _placementValidator = placementValidator
                                  ?? throw new ArgumentNullException(nameof(placementValidator));
            _ruleEngine = ruleEngine ?? throw new ArgumentNullException(nameof(ruleEngine));

            State = new BoardState(level.Width, level.Height);
            History = new CommandHistory();
        }

        public IReadOnlyList<RuleResult> EvaluateRules()
            => _ruleEngine.EvaluateAll(Level, State);

        public bool IsWin()
            => _ruleEngine.IsSatisfied(Level, State);

        public MoveResult TryPlaceCat(int x, int y)
        {
            if (!Level.IsWithinBounds(x, y))
                return MoveResult.OutOfBounds;

            if (State.GetCell(x, y) == CellState.Cat)
                return MoveResult.CellAlreadyHasCat;

            if (!_placementValidator.CanPlaceCat(Level, State, x, y))
                return MoveResult.InvalidPlacement;

            History.Execute(new PlaceCatCommand(x, y), State);
            return MoveResult.Success;
        }

        public MoveResult TryToggleCross(int x, int y)
        {
            if (!Level.IsWithinBounds(x, y))
                return MoveResult.OutOfBounds;

            if (State.GetCell(x, y) == CellState.Cat)
                return MoveResult.CannotMarkCrossOnCat;

            if (!_placementValidator.CanToggleCross(Level, State, x, y))
                return MoveResult.InvalidPlacement;

            History.Execute(new ToggleCrossCommand(x, y), State);
            return MoveResult.Success;
        }

        public MoveResult TryUndo()
            => History.TryUndo(State) ? MoveResult.Success : MoveResult.NothingToUndo;

        public MoveResult TryRedo()
            => History.TryRedo(State) ? MoveResult.Success : MoveResult.NothingToRedo;
    }
}