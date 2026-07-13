using System;
using Meowdoku.Application;
using Meowdoku.Domain;
using UnityEngine;
using Zenject;

namespace Meowdoku.Runtime
{
    public class GameController : IInitializable, IDisposable
    {
        private readonly LevelAsset _currentLevelData;
        private readonly BoardPresenter _boardPresenter;

        private PuzzleSession _session;

        public GameController(LevelAsset currentLevel, BoardPresenter boardPresenter)
        {
            _currentLevelData = currentLevel;
            _boardPresenter = boardPresenter;
        }

        public void Initialize()
        {
            CreateLevel();
        }

        public void Dispose()
        {
            UnsubscribeBoardPresenter();
            _session?.CancelCrossBatch();
        }

        private void CreateLevel()
        {
            var puzzleDefinition = LevelAssetConverter.ToPuzzleDefinition(_currentLevelData);
            ValidatePuzzleDefinition(puzzleDefinition);

            _session = PuzzleSessionFactory.Create(puzzleDefinition);

            _boardPresenter.Initialize(_session.Level);
            SubscribeBoardPresenter();
            RefreshBoard();
        }

        private void SubscribeBoardPresenter()
        {
            _boardPresenter.CellTapped += OnCellTapped;
            _boardPresenter.CellDoubleTapped += OnCellDoubleTapped;
            _boardPresenter.CrossDragStarted += OnCrossDragStarted;
            _boardPresenter.CrossDragCellEntered += OnCrossDragCellEntered;
            _boardPresenter.CrossDragCompleted += OnCrossDragCompleted;
            _boardPresenter.UndoRequested += Undo;
            _boardPresenter.RedoRequested += Redo;
        }

        private void UnsubscribeBoardPresenter()
        {
            if (_boardPresenter == null)
                return;

            _boardPresenter.CellTapped -= OnCellTapped;
            _boardPresenter.CellDoubleTapped -= OnCellDoubleTapped;
            _boardPresenter.CrossDragStarted -= OnCrossDragStarted;
            _boardPresenter.CrossDragCellEntered -= OnCrossDragCellEntered;
            _boardPresenter.CrossDragCompleted -= OnCrossDragCompleted;
            _boardPresenter.UndoRequested -= Undo;
            _boardPresenter.RedoRequested -= Redo;
        }

        private void Undo()
        {
            if (_session == null)
                return;

            var result = _session.TryUndo();
            if (result == MoveResult.Success)
                RefreshBoard();
        }

        private void Redo()
        {
            if (_session == null)
                return;

            var result = _session.TryRedo();
            if (result == MoveResult.Success)
                RefreshBoard();
        }

        private void OnCellTapped(CellIndex index)
        {
            var result = _session.TryToggleCross(index.X, index.Y);

            if (result != MoveResult.Success)
                return;

            RefreshBoard();
            _boardPresenter.PlayTapFeedback(index);
        }

        private void OnCellDoubleTapped(CellIndex index)
        {
            var result = _session.TryCheckCell(index.X, index.Y);

            if (result == CellCheckResult.CorrectCat
                || result == CellCheckResult.WrongCell
                || result == CellCheckResult.AlreadyRevealedCat)
                RefreshBoard();

            if (result == CellCheckResult.CorrectCat)
                _boardPresenter.PlayCatFeedback(index);

            if (result == CellCheckResult.AlreadyRevealedCat)
                _boardPresenter.PlayAlreadyRevealedCatFeedback(index);

            if (result == CellCheckResult.WrongCell)
            {
                _boardPresenter.PlayWrongFeedback(index);
                _boardPresenter.ShowMessage("Chon sai");
            }

            if (_session.IsWin())
            {
                _boardPresenter.ShowMessage("WIN");
                Debug.Log("WIN");
            }
        }

        private void OnCrossDragStarted(CrossMarkMode mode)
        {
            _session.BeginCrossBatch(mode);
        }

        private void OnCrossDragCellEntered(CellIndex index)
        {
            var result = _session.TryApplyCrossInActiveBatch(index);

            if (result != MoveResult.Success)
                return;

            RefreshBoard();
            _boardPresenter.PlayTapFeedback(index);
        }

        private void OnCrossDragCompleted()
        {
            _session.CommitCrossBatch();
        }

        private void RefreshBoard()
        {
            _boardPresenter.Refresh(_session.State);
        }

        private static void ValidatePuzzleDefinition(Meowdoku.Domain.PuzzleDefinition puzzleDefinition)
        {
            var rules = System.Linq.Enumerable.ToArray(PuzzleSessionFactory.DefaultRules());
            var ruleEngine = new RuleEngine(rules);
            var validator = new LevelValidator(ruleEngine);
            var result = validator.Validate(puzzleDefinition);

            if (result.IsValid)
                return;

            Debug.LogWarning($"Level validation found {result.Errors.Count} issue(s):\n{string.Join("\n", result.Errors)}");
        }
    }
}
