using System;
using System.Linq;
using Meowdoku.Application;
using Meowdoku.Domain;
using Meowdoku.Domain.Commands;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

namespace Meowdoku.Runtime
{
    public sealed class GameController : IInitializable, ITickable, IDisposable
    {
        private readonly GameplayLevelContext _levelContext;
        private readonly BoardPresenter _boardPresenter;
        private readonly IGameplayScoreService _scoreService;
        private readonly ILevelSelectionService _levelSelectionService;

        private PuzzleSession _session;
        private readonly UserData _userData;
        private bool _gameEnded;
        private bool _isPaused;

        [Inject(Optional = true)] private HUDView _hudView;
        [Inject(Optional = true)] private GameplayPopupView _popupView;

        public GameController(
            GameplayLevelContext levelContext,
            BoardPresenter boardPresenter,
            IGameplayScoreService scoreService,
            UserData userData,
            ILevelSelectionService levelSelectionService)
        {
            _levelContext = levelContext ?? throw new ArgumentNullException(nameof(levelContext));
            _boardPresenter = boardPresenter ?? throw new ArgumentNullException(nameof(boardPresenter));
            _scoreService = scoreService ?? throw new ArgumentNullException(nameof(scoreService));
            _userData = userData ?? throw new ArgumentNullException(nameof(userData));
            _levelSelectionService = levelSelectionService ?? throw new ArgumentNullException(nameof(levelSelectionService));
        }

        public void Initialize()
        {
            _userData.CheckNullableObject();
            SubscribePopupView();
            CreateLevel();
        }

        public void Dispose()
        {
            UnsubscribeBoardPresenter();
            UnsubscribePopupView();
            _session?.CancelCrossBatch();
        }

        private void CreateLevel()
        {
            var puzzleDefinition = LevelAssetConverter.ToPuzzleDefinition(_levelContext.LevelAsset);
            ValidatePuzzleDefinition(puzzleDefinition);

            _gameEnded = false;
            _isPaused = false;
            _session = PuzzleSessionFactory.Create(puzzleDefinition);
            _scoreService.Reset(puzzleDefinition.Solution.CatPositions.Count, _levelContext.LevelAsset.scoring);

            _boardPresenter.InputEnabled = true;
            _boardPresenter.Initialize(_session.Level);
            SubscribeBoardPresenter();
            RefreshBoard();
            RefreshHud();
            _popupView?.HideAll();
        }

        public void Tick()
        {
            if (!CanPlay() || _session.History.NextUndoType == CommandType.PlaceCat)
                return;

            _scoreService.Tick(Time.deltaTime);
            RefreshHud();
        }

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

        private void SubscribePopupView()
        {
            if (_popupView == null)
                return;

            _popupView.SettingRequested += ShowSettings;
            _popupView.SettingClosed += HideSettings;
            _popupView.HomeRequested += GoHome;
            _popupView.RestartRequested += RestartLevel;
            _popupView.ResumeRequested += ResumeLevel;
            _popupView.NextLevelRequested += NextLevel;
        }

        private void UnsubscribePopupView()
        {
            if (_popupView == null)
                return;

            _popupView.SettingRequested -= ShowSettings;
            _popupView.SettingClosed -= HideSettings;
            _popupView.HomeRequested -= GoHome;
            _popupView.RestartRequested -= RestartLevel;
            _popupView.ResumeRequested -= ResumeLevel;
            _popupView.NextLevelRequested -= NextLevel;
        }

        private void Undo()
        {
            if (!CanPlay() || _session.History.NextRedoType == CommandType.PlaceCat)
                return;

            var result = _session.TryUndo();
            if (result == MoveResult.Success)
                RefreshBoard();
        }

        private void Redo()
        {
            if (!CanPlay())
                return;

            var result = _session.TryRedo();
            if (result == MoveResult.Success)
                RefreshBoard();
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
                _boardPresenter.ShowMessage("Correct");
            }

            if (result == CellCheckResult.AlreadyRevealedCat)
                _boardPresenter.PlayAlreadyRevealedCatFeedback(index);

            if (result == CellCheckResult.WrongCell)
            {
                _scoreService.RegisterWrongPick();
                _boardPresenter.PlayWrongFeedback(index);
                _boardPresenter.ShowMessage("Chon sai");
            }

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

        private void CompleteLevel()
        {
            _gameEnded = true;
            _boardPresenter.InputEnabled = false;

            _scoreService.Complete();
            var state = _scoreService.State;
            SaveCompletedProgress(state);
            RefreshHud();

            _boardPresenter.ShowMessage("LEVEL COMPLETE");
            _popupView?.ShowComplete(state.Score, state.Stars);
        }

        private void FailLevel()
        {
            _gameEnded = true;
            _boardPresenter.InputEnabled = false;

            var state = _scoreService.State;
            state.Stars = _scoreService.CalculateStars(false);
            SaveAttemptProgress(state);
            RefreshHud();

            _boardPresenter.ShowMessage("LEVEL FAIL");
            _popupView?.ShowFail(state.Score, state.Stars);
        }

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

        private void ShowSettings()
        {
            _isPaused = true;
            _boardPresenter.InputEnabled = false;
            _popupView?.ShowSettings();
        }

        private void HideSettings()
        {
            _isPaused = false;
            _popupView?.HideSettings();
            _boardPresenter.InputEnabled = !_gameEnded;
        }

        private void ResumeLevel()
        {
            _isPaused = false;
            _popupView?.HideAll();
            _boardPresenter.InputEnabled = !_gameEnded;
        }

        private void RestartLevel()
        {
            _session?.CancelCrossBatch();
            UnsubscribeBoardPresenter();
            CreateLevel();
        }

        private void NextLevel()
        {
            if (_levelSelectionService.HasNextLevel())
            {
                _levelSelectionService.SelectNextLevel();
                SceneManager.LoadScene(SceneNames.Gameplay);
                return;
            }

            GoHome();
        }

        private void GoHome()
        {
            SceneManager.LoadScene(SceneNames.Home);
        }

        private void RefreshBoard()
        {
            _boardPresenter.Refresh(_session.State);
        }

        private void RefreshHud()
        {
            _hudView?.Refresh(_scoreService.State);
        }

        private bool CanPlay()
            => !_gameEnded && !_isPaused && _session != null;

        private static void ValidatePuzzleDefinition(PuzzleDefinition puzzleDefinition)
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

    public interface ILevelSelectionService
    {
        int CurrentLevelIndex { get; }
        int LevelCount { get; }
        LevelAsset GetCurrentLevel();
        LevelAsset GetLevel(int levelIndex);
        void SelectLevel(int levelIndex);
        bool HasNextLevel();
        void SelectNextLevel();
    }

    public sealed class LevelSelectionService : ILevelSelectionService
    {
        private readonly LevelAsset[] _levels;
        private readonly UserData _userData;

        public int CurrentLevelIndex => Mathf.Clamp(_userData.currentLevelIndex, 0, LevelCount - 1);
        public int LevelCount => _levels.Length;

        public LevelSelectionService(UserData userData)
        {
            _userData = userData ?? throw new ArgumentNullException(nameof(userData));
            _userData.CheckNullableObject();

            _levels = Resources.LoadAll<LevelAsset>("LevelData")
                .OrderBy(GetLevelNumber)
                .ThenBy(level => level.name)
                .ToArray();

            if (_levels.Length == 0)
                throw new InvalidOperationException("No LevelAsset found in Resources/LevelData.");

            _userData.currentLevelIndex = CurrentLevelIndex;
            _userData.highestUnlockedLevelIndex = Mathf.Clamp(
                _userData.highestUnlockedLevelIndex,
                0,
                LevelCount - 1);
            GameTool.SaveUserData(_userData);
        }

        public LevelAsset GetCurrentLevel()
            => GetLevel(CurrentLevelIndex);

        public LevelAsset GetLevel(int levelIndex)
            => _levels[Mathf.Clamp(levelIndex, 0, LevelCount - 1)];

        public void SelectLevel(int levelIndex)
        {
            _userData.currentLevelIndex = Mathf.Clamp(levelIndex, 0, LevelCount - 1);
            _userData.highestUnlockedLevelIndex = Mathf.Max(
                _userData.highestUnlockedLevelIndex,
                _userData.currentLevelIndex);
            GameTool.SaveUserData(_userData);
        }

        public bool HasNextLevel()
            => CurrentLevelIndex + 1 < LevelCount;

        public void SelectNextLevel()
        {
            if (HasNextLevel())
                SelectLevel(CurrentLevelIndex + 1);
        }

        private static int GetLevelNumber(LevelAsset level)
        {
            var name = level != null ? level.name : string.Empty;
            var value = 0;
            var foundDigit = false;
            for (var i = 0; i < name.Length; i++)
            {
                if (!char.IsDigit(name[i]))
                    continue;
                foundDigit = true;
                value = value * 10 + (name[i] - '0');
            }
            return foundDigit ? value : int.MaxValue;
        }
    }

    public sealed class GameplayLevelContext
    {
        public GameplayLevelContext(LevelAsset levelAsset, int levelIndex)
        {
            LevelAsset = levelAsset ?? throw new ArgumentNullException(nameof(levelAsset));
            LevelIndex = levelIndex;
            LevelId = string.IsNullOrWhiteSpace(levelAsset.levelID)
                ? levelAsset.name
                : levelAsset.levelID;
        }

        public LevelAsset LevelAsset { get; }
        public int LevelIndex { get; }
        public string LevelId { get; }
    }

    public static class SceneNames
    {
        public const string Home = "Home";
        public const string Gameplay = "Sodoku";
    }
}
