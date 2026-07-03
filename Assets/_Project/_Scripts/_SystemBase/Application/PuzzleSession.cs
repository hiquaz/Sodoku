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
        private readonly List<ICommand> _activeCrossBatchCommands = new List<ICommand>();
        private readonly HashSet<CellIndex> _activeCrossBatchCells = new HashSet<CellIndex>();
        private bool _hasActiveCrossBatch;
        private CrossMarkMode _activeCrossBatchMode;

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

        public CellCheckResult TryCheckCell(int x, int y)
        {
            if (!Level.IsWithinBounds(x, y))
                return CellCheckResult.OutOfBounds;
            if (_solution == null)
                return CellCheckResult.NoSolution;

            if (_solution.IsCatAt(x, y))
            {
                if (State.GetCell(x, y) == CellState.Cat)
                    return CellCheckResult.AlreadyRevealedCat;

                History.Execute(new PlaceCatCommand(x, y), State);
                return CellCheckResult.CorrectCat;
            }

            if (State.GetCell(x, y) != CellState.Cross)
                History.Execute(new SetCrossCommand(x, y, CrossMarkMode.AddCross), State);

            return CellCheckResult.WrongCell;
        }

        public MoveResult TrySetCrossBatch(IEnumerable<CellIndex> cells, CrossMarkMode mode)
        {
            if (cells == null)
                throw new ArgumentNullException(nameof(cells));

            var commands = new List<ICommand>();
            var visited = new HashSet<CellIndex>();
            var targetState = mode == CrossMarkMode.AddCross ? CellState.Cross : CellState.Empty;

            foreach (var cell in cells)
            {
                if (!visited.Add(cell))
                    continue;
                if (!Level.IsWithinBounds(cell.X, cell.Y))
                    return MoveResult.OutOfBounds;

                var currentState = State.GetCell(cell.X, cell.Y);
                if (currentState == CellState.Cat)
                    continue;
                if (currentState == targetState)
                    continue;
                if (!_placementValidator.CanToggleCross(Level, State, cell.X, cell.Y))
                    return MoveResult.InvalidPlacement;

                commands.Add(new SetCrossCommand(cell.X, cell.Y, mode));
            }

            if (commands.Count == 0)
                return MoveResult.NothingChanged;

            History.Execute(new BatchCommand(commands), State);
            return MoveResult.Success;
        }

        public void BeginCrossBatch(CrossMarkMode mode)
        {
            _hasActiveCrossBatch = true;
            _activeCrossBatchMode = mode;
            _activeCrossBatchCommands.Clear();
            _activeCrossBatchCells.Clear();
        }

        public MoveResult TryApplyCrossInActiveBatch(CellIndex cell)
        {
            if (!_hasActiveCrossBatch)
                throw new InvalidOperationException("BeginCrossBatch must be called before applying cells.");
            if (!_activeCrossBatchCells.Add(cell))
                return MoveResult.NothingChanged;
            if (!Level.IsWithinBounds(cell.X, cell.Y))
                return MoveResult.OutOfBounds;

            var targetState = _activeCrossBatchMode == CrossMarkMode.AddCross
                ? CellState.Cross
                : CellState.Empty;
            var currentState = State.GetCell(cell.X, cell.Y);

            if (currentState == CellState.Cat)
                return MoveResult.NothingChanged;
            if (currentState == targetState)
                return MoveResult.NothingChanged;
            if (!_placementValidator.CanToggleCross(Level, State, cell.X, cell.Y))
                return MoveResult.InvalidPlacement;

            var command = new SetCrossCommand(cell.X, cell.Y, _activeCrossBatchMode);
            command.Execute(State);
            _activeCrossBatchCommands.Add(command);
            return MoveResult.Success;
        }

        public MoveResult CommitCrossBatch()
        {
            if (!_hasActiveCrossBatch)
                return MoveResult.NothingChanged;

            _hasActiveCrossBatch = false;
            _activeCrossBatchCells.Clear();

            if (_activeCrossBatchCommands.Count == 0)
                return MoveResult.NothingChanged;

            History.RecordExecuted(new BatchCommand(_activeCrossBatchCommands.ToArray()));
            _activeCrossBatchCommands.Clear();
            return MoveResult.Success;
        }

        public void CancelCrossBatch()
        {
            if (!_hasActiveCrossBatch)
                return;

            for (var i = _activeCrossBatchCommands.Count - 1; i >= 0; i--)
                _activeCrossBatchCommands[i].Undo(State);

            _hasActiveCrossBatch = false;
            _activeCrossBatchCommands.Clear();
            _activeCrossBatchCells.Clear();
        }

        public MoveResult TryUndo()
            => History.TryUndo(State) ? MoveResult.Success : MoveResult.NothingToUndo;

        public MoveResult TryRedo()
            => History.TryRedo(State) ? MoveResult.Success : MoveResult.NothingToRedo;
    }
}
