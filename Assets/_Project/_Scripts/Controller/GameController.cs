using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Meowdoku.Analytics;
using Meowdoku.Application;
using Meowdoku.Domain;
using Meowdoku.Domain.Commands;
using Meowdoku.Gameplay;
using UnityEngine;
using Zenject;

namespace Meowdoku.Runtime
{
    public sealed class GameController : IInitializable, ITickable, IDisposable
    {
        public event Action<CellIndex, CellCheckResult> CellChecked;
        private readonly GameplayLevelContext _levelContext;
        private readonly BoardPresenter _boardPresenter;
        private readonly IGameplayScoreService _scoreService;
        private readonly ILevelSelectionService _levelSelectionService;
        
        private readonly UserData _userData;
        private readonly UIController _uiController;
        
        private PuzzleSession _session;
        private bool _gameEnded;
        private bool _isPaused;
        private CancellationTokenSource _popupDelayCancellation;
        private float _nextHintRefreshTime;
        private int _hintsUsed;
        
        public GameController(
            GameplayLevelContext levelContext,
            BoardPresenter boardPresenter,
            IGameplayScoreService scoreService,
            UserData userData,
            ILevelSelectionService levelSelectionService,
            UIController uiController)
        {
            _levelContext = levelContext ?? throw new ArgumentNullException(nameof(levelContext));
            _boardPresenter = boardPresenter ?? throw new ArgumentNullException(nameof(boardPresenter));
            _scoreService = scoreService ?? throw new ArgumentNullException(nameof(scoreService));
            _userData = userData ?? throw new ArgumentNullException(nameof(userData));
            _levelSelectionService = levelSelectionService ?? throw new ArgumentNullException(nameof(levelSelectionService));
            _uiController = uiController ?? throw new ArgumentNullException(nameof(uiController));
        }
        public void Initialize()
        {
            _userData.CheckNullableObject();
            if (_userData.RefreshDailyHints(DateTime.Now, HintResetInterval))
                GameTool.SaveUserData(_userData);
            SetUpUI();
            CreateLevel();
        }
        public void Dispose()
        {
            CancelPopupDelay();
            UnsubscribeBoardPresenter();
            TearDownUI();
            _session?.CancelCrossBatch();
        }
        private void CreateLevel()
        {
            var puzzleDefinition = LevelAssetConverter.ToPuzzleDefinition(_levelContext.LevelAsset);
            ValidatePuzzleDefinition(puzzleDefinition);

            _gameEnded = false;
            _isPaused = false;
            _hintsUsed = 0;
            _session = PuzzleSessionFactory.Create(puzzleDefinition);
            var scoring = _levelContext.LevelAsset.scoring.Clone();
            scoring.ComboWindowSeconds = GameplayBalance.ComboWindowSeconds;
            _scoreService.Reset(puzzleDefinition.Solution.CatPositions.Count, scoring);

            _boardPresenter.InputEnabled = true;
            _boardPresenter.Initialize(_session.Level);
            
            SubscribeBoardPresenter();
            RefreshBoard();
            
            _uiController.gameplayView?.SetLevel(_levelContext.LevelIndex);
            RefreshHintState(true);
            
            RefreshHud();
            _uiController.levelComplete?.SetDefault();
            _uiController.levelFail?.SetDefault();
            _uiController.settingPopup?.SetDefault();
            _uiController.ResetConfetti();
            EventTracking.Instance?.LevelStart(_levelContext.LevelIndex + 1);
        }
        public void Tick()
        {
            if (!CanPlay())
                return;

            _scoreService.Tick(Time.deltaTime);
            RefreshHintState(false);
            RefreshHud();
        }

        void SetUpUI()
        {
            ValidateUIReferences();
            SetUpGameplayUI();
            _uiController.levelComplete.NextLevelRequest += NextLevel;
            _uiController.levelComplete.ReplayRequest += RestartLevel;
            _uiController.levelComplete.ReturnHomeRequest += ReturnHome;

            _uiController.levelFail.ReturnHomeRequest += ReturnHome;
            _uiController.levelFail.ReplayRequest += RestartLevel;

            _uiController.settingPopup.OnOpenPopup += PauseLevel;
            _uiController.settingPopup.OnClosePopup += ResumeLevel;
        }

        void SetUpGameplayUI()
        {
            _uiController.gameplayView.settingButton.onClick.AddListener(OpenSettings);
            _uiController.gameplayView.homeButton.onClick.AddListener(ReturnHome);
            _uiController.gameplayView.hintButton.onClick.AddListener(UseHint);
        }

        private void TearDownUI()
        {
            if (_uiController == null)
                return;

            if (_uiController.gameplayView != null)
            {
                _uiController.gameplayView.settingButton?.onClick.RemoveListener(OpenSettings);
                _uiController.gameplayView.homeButton?.onClick.RemoveListener(ReturnHome);
                _uiController.gameplayView.hintButton?.onClick.RemoveListener(UseHint);
            }

            if (_uiController.levelComplete != null)
            {
                _uiController.levelComplete.NextLevelRequest -= NextLevel;
                _uiController.levelComplete.ReplayRequest -= RestartLevel;
                _uiController.levelComplete.ReturnHomeRequest -= ReturnHome;
            }

            if (_uiController.levelFail != null)
            {
                _uiController.levelFail.ReturnHomeRequest -= ReturnHome;
                _uiController.levelFail.ReplayRequest -= RestartLevel;
            }

            if (_uiController.settingPopup != null)
            {
                _uiController.settingPopup.OnOpenPopup -= PauseLevel;
                _uiController.settingPopup.OnClosePopup -= ResumeLevel;
            }
        }

        private void ValidateUIReferences()
        {
            if (_uiController.gameplayView == null
                || _uiController.levelComplete == null
                || _uiController.levelFail == null
                || _uiController.settingPopup == null)
                throw new InvalidOperationException("UIController is missing one or more gameplay UI references.");

            if (_uiController.gameplayView.settingButton == null
                || _uiController.gameplayView.homeButton == null
                || _uiController.gameplayView.hintButton == null)
                throw new InvalidOperationException("GameplayView is missing one or more button references.");
        }
        private void ValidatePuzzleDefinition(PuzzleDefinition puzzleDefinition)
        {
            var rules = System.Linq.Enumerable.ToArray(PuzzleSessionFactory.DefaultRules());
            var ruleEngine = new RuleEngine(rules);
            var validator = new LevelValidator(ruleEngine);
            var result = validator.Validate(puzzleDefinition);

            if (result.IsValid)
                return;

            Debug.LogWarning($"Level validation found {result.Errors.Count} issue(s):\n{string.Join("\n", result.Errors)}");
        }

        #region Gameplay
        private bool CanPlay() => !_gameEnded && !_isPaused && _session != null;
        private void SubscribeBoardPresenter()
        {
            UnsubscribeBoardPresenter();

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
        private void UseHint()
        {
            RefreshHintState(true);
            if (!CanPlay() || _userData.hintCount <= 0)
                return;

            var candidates = new List<CellIndex>();
            var cells = _levelContext.LevelAsset.cells;
            for (var i = 0; i < cells.Length; i++)
            {
                if (cells[i] == null || !cells[i].hasCat)
                    continue;

                var index = CellIndex.FromFlatIndex(i, _levelContext.LevelAsset.width);
                if (_session.State.GetCell(index.X, index.Y) != CellState.Cat)
                    candidates.Add(index);
            }

            if (candidates.Count == 0)
                return;

            var selected = candidates[UnityEngine.Random.Range(0, candidates.Count)];
            if (_session.TryCheckCell(selected.X, selected.Y) != CellCheckResult.CorrectCat)
                return;

            _userData.hintCount--;
            _hintsUsed++;
            GameTool.SaveUserData(_userData);
            RefreshHintState(true);
            RefreshBoard();
            _boardPresenter.PlayAlreadyRevealedCatFeedback(selected);
            SoundManager.Instance?.Play(SoundId.Hint);
            _boardPresenter.ShowMessage("Hint");

            if (_session.IsWin())
                CompleteLevel();
        }

        private void RefreshHintState(bool force)
        {
            if (!force && Time.unscaledTime < _nextHintRefreshTime)
                return;

            _nextHintRefreshTime = Time.unscaledTime + 1f;
            var now = DateTime.Now;
            if (_userData.RefreshDailyHints(now, HintResetInterval))
                GameTool.SaveUserData(_userData);
            _uiController.gameplayView?.SetHints(
                _userData.hintCount,
                GameplayBalance.DailyHintCount,
                _userData.GetTimeUntilHintReset(now, HintResetInterval));
        }

        private TimeSpan HintResetInterval =>
            _uiController.gameplayView != null
                ? _uiController.gameplayView.HintResetInterval
                : TimeSpan.FromHours(6);

        private void Undo()
        {
            if (!CanPlay() || _session.History.NextRedoType == CommandType.PlaceCat)
                return;

            var result = _session.TryUndo();
            if (result == MoveResult.Success)
            {
                RefreshBoard();
                SoundManager.Instance?.Play(SoundId.CellMark);
            }
        }

        private void Redo()
        {
            if (!CanPlay())
                return;

            var result = _session.TryRedo();
            if (result == MoveResult.Success)
            {
                RefreshBoard();
                SoundManager.Instance?.Play(SoundId.CellMark);
            }
        }

        private void OnCellTapped(CellIndex index)
        {
            if (!CanPlay())
                return;

            var result = _session.TryToggleCross(index.X, index.Y);
            if (result != MoveResult.Success)
                return;

            RefreshBoard();
            _boardPresenter.PlayTapFeedback(index);
        }

        private void OnCellDoubleTapped(CellIndex index)
        {
            if (!CanPlay())
                return;

            var result = _session.TryCheckCell(index.X, index.Y);

            if (result == CellCheckResult.CorrectCat
                || result == CellCheckResult.WrongCell
                || result == CellCheckResult.AlreadyRevealedCat)
                RefreshBoard();

            if (result == CellCheckResult.CorrectCat)
            {
                _scoreService.RegisterCorrectCat();
                _boardPresenter.PlayCatFeedback(index);
                _boardPresenter.ShowCorrectFeedback(_scoreService.State.Combo);
            }

            if (result == CellCheckResult.AlreadyRevealedCat)
                _boardPresenter.PlayAlreadyRevealedCatFeedback(index);

            if (result == CellCheckResult.WrongCell)
            {
                _scoreService.RegisterWrongPick();
                _boardPresenter.PlayWrongFeedback(index);
                _boardPresenter.ShowWrongFeedback();
            }

            CellChecked?.Invoke(index, result);

            RefreshHud();

            if (_scoreService.State.IsFailed)
            {
                FailLevel();
                return;
            }

            if (_session.IsWin())
                CompleteLevel();
        }

        private void OnCrossDragStarted(CrossMarkMode mode)
        {
            if (CanPlay())
                _session.BeginCrossBatch(mode);
        }

        private void OnCrossDragCellEntered(CellIndex index)
        {
            if (!CanPlay())
                return;

            var result = _session.TryApplyCrossInActiveBatch(index);
            if (result != MoveResult.Success)
                return;

            RefreshBoard();
            _boardPresenter.PlayTapFeedback(index);
        }

        private void OnCrossDragCompleted()
        {
            if (CanPlay())
                _session.CommitCrossBatch();
        }
        private void RefreshBoard()
        {
            _boardPresenter.Refresh(_session.State);
        }
        #endregion

        #region Gameflow

        private void CompleteLevel()
        {
            _gameEnded = true;
            _boardPresenter.InputEnabled = false;
            _uiController.PlayConfetti();

            _scoreService.Complete();
            var state = _scoreService.State;
            EventTracking.Instance?.LevelCompleted(_levelContext.LevelIndex + 1, state.ElapsedSeconds,
                state.Stars, _hintsUsed, state.BestCombo, state.CatsFound);
            if (_levelContext.LevelIndex == 0)
                EventTracking.Instance?.TutorialCompleted();
            var previousProgress = _userData.GetOrCreateLevel(_levelContext.LevelId, _levelContext.LevelIndex);
            bool isNewHighScore = state.Score > previousProgress.bestScore;
            SaveCompletedProgress(state);
            RefreshHud();
            
            WaitShowComplete(state, isNewHighScore);
            
            //_popupView?.ShowComplete(state.Score, state.Stars);
        }

        public void ApplyTutorialCrosses(IEnumerable<CellIndex> cells)
        {
            if (!CanPlay() || cells == null)
                return;

            foreach (var index in cells)
            {
                if (!_session.Level.IsWithinBounds(index.X, index.Y))
                    continue;
                if (_session.State.GetCell(index.X, index.Y) != CellState.Empty)
                    continue;

                _session.TryToggleCross(index.X, index.Y);
            }

            RefreshBoard();
        }

        private async void WaitShowComplete(GameplayScoreState state, bool isNewHighScore)
        {
            var token = ResetPopupDelay();
            try
            {
                await UniTask.Delay(TimeSpan.FromSeconds(2), ignoreTimeScale: true, cancellationToken: token);
                if (_gameEnded)
                    _uiController.levelComplete.ShowLevelComplete(state, isNewHighScore);
            }
            catch (OperationCanceledException) { }
        }
        
        private void FailLevel()
        {
            _gameEnded = true;
            _boardPresenter.InputEnabled = false;

            var state = _scoreService.State;
            state.Stars = _scoreService.CalculateStars(false);
            EventTracking.Instance?.LevelFailed(_levelContext.LevelIndex + 1, state.ElapsedSeconds,
                state.Stars, _hintsUsed, state.BestCombo, state.CatsFound);
            if (_levelContext.LevelIndex == 0)
                EventTracking.Instance?.TutorialFailed();
            SaveAttemptProgress(state);
            RefreshHud();

            WaitShowLevelFail(state);
            
            //_popupView?.ShowFail(state.Score, state.Stars);
        }
        private async void WaitShowLevelFail(GameplayScoreState state)
        {
            var token = ResetPopupDelay();
            try
            {
                await UniTask.Delay(TimeSpan.FromSeconds(2), ignoreTimeScale: true, cancellationToken: token);
                if (_gameEnded)
                    _uiController.levelFail.ShowLevelFail(state);
            }
            catch (OperationCanceledException) { }
        }
        private void RefreshHud()
        {
            _uiController.gameplayView?.Refresh(_scoreService.State);
        }

        private void ReturnHome()
        {
            CancelPopupDelay();
            if (SceneLoader.Instance != null)
                SceneLoader.Instance.LoadHome();
            else
                UnityEngine.SceneManagement.SceneManager.LoadScene(SceneNames.Home);
        }
        private void OpenSettings() => _uiController.settingPopup.OpenPopup();

        private void PauseLevel()
        {
            _isPaused = true;
            _boardPresenter.InputEnabled = false;
        }

        private void ResumeLevel()
        {
            _isPaused = false;
            _boardPresenter.InputEnabled = !_gameEnded;
        }

        private void RestartLevel()
        {
            CancelPopupDelay();
            _session?.CancelCrossBatch();
            UnsubscribeBoardPresenter();
            CreateLevel();
        }

        private CancellationToken ResetPopupDelay()
        {
            CancelPopupDelay();
            _popupDelayCancellation = new CancellationTokenSource();
            return _popupDelayCancellation.Token;
        }

        private void CancelPopupDelay()
        {
            if (_popupDelayCancellation == null)
                return;

            _popupDelayCancellation.Cancel();
            _popupDelayCancellation.Dispose();
            _popupDelayCancellation = null;
        }

        private void NextLevel()
        {
            if (_levelSelectionService.HasNextLevel())
            {
                _levelSelectionService.SelectNextLevel();
                if (SceneLoader.Instance != null)
                    SceneLoader.Instance.ReloadCurrentScene();
                else
                    UnityEngine.SceneManagement.SceneManager.LoadScene(SceneNames.Gameplay);
                return;
            }

            ReturnHome();
        }

        #endregion
        private void SaveCompletedProgress(GameplayScoreState scoreState)
        {
            var progress = _userData.GetOrCreateLevel(_levelContext.LevelId, _levelContext.LevelIndex);
            LevelProgressUpdater.RecordCompleted(progress, scoreState);

            _userData.totalScore = CalculateTotalBestScore(_userData);
            _userData.totalStars = CalculateTotalBestStars(_userData);
            _userData.highestUnlockedLevelIndex = Mathf.Max(
                _userData.highestUnlockedLevelIndex,
                Mathf.Min(_levelContext.LevelIndex + 1, _levelSelectionService.LevelCount - 1));
            _userData.currentLevelIndex = _levelContext.LevelIndex;
            GameTool.SaveUserData(_userData);
        }
        private void SaveAttemptProgress(GameplayScoreState scoreState)
        {
            var progress = _userData.GetOrCreateLevel(_levelContext.LevelId, _levelContext.LevelIndex);
            LevelProgressUpdater.RecordFailed(progress, scoreState);
            _userData.currentLevelIndex = _levelContext.LevelIndex;
            GameTool.SaveUserData(_userData);
        }
        private static int CalculateTotalBestScore(UserData userData)
        {
            var total = 0;
            if (userData.levels == null)
                return total;

            for (var i = 0; i < userData.levels.Count; i++)
            {
                if (userData.levels[i] != null)
                    total += userData.levels[i].bestScore;
            }

            return total;
        }

        private static int CalculateTotalBestStars(UserData userData)
        {
            var total = 0;
            if (userData.levels == null)
                return total;

            for (var i = 0; i < userData.levels.Count; i++)
            {
                if (userData.levels[i] != null)
                    total += Mathf.Clamp(userData.levels[i].bestStars, 0, 3);
            }

            return total;
        }
        
    }
}
