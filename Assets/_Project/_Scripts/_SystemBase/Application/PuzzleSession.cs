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
        private readonly LevelSolution _solution;

        public LevelData Level { get; }
        public BoardState State { get; }
        public CommandHistory History { get; }

        public PuzzleSession(
            PuzzleDefinition puzzleDefinition,
            IPlacementValidator placementValidator,
            IRuleEngine ruleEngine)
            : this(
                puzzleDefinition?.Level ?? throw new ArgumentNullException(nameof(puzzleDefinition)),
                puzzleDefinition.Solution,
                placementValidator,
                ruleEngine)
        {
        }

        public PuzzleSession(
            LevelData level,
            IPlacementValidator placementValidator,
            IRuleEngine ruleEngine)
            : this(level, null, placementValidator, ruleEngine)
        {
        }

        private PuzzleSession(
            LevelData level,
            LevelSolution solution,
            IPlacementValidator placementValidator,
            IRuleEngine ruleEngine)
        {
            Level = level ?? throw new ArgumentNullException(nameof(level));
            _solution = solution;
            _placementValidator = placementValidator
                                  ?? throw new ArgumentNullException(nameof(placementValidator));
            _ruleEngine = ruleEngine ?? throw new ArgumentNullException(nameof(ruleEngine));

            State = new BoardState(level.Width, level.Height);
            History = new CommandHistory();
        }

        public IReadOnlyList<RuleResult> EvaluateRules()
            => _ruleEngine.EvaluateAll(Level, State);

        public bool IsWin()
        {
            if (_solution == null)
                return _ruleEngine.IsSatisfied(Level, State);

            for (var y = 0; y < State.Height; y++)
            {
                for (var x = 0; x < State.Width; x++)
                {
                    var shouldHaveCat = _solution.IsCatAt(x, y);
                    var hasCat = State.GetCell(x, y) == CellState.Cat;

                    if (shouldHaveCat != hasCat)
                        return false;
                }
            }

            return true;
        }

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
