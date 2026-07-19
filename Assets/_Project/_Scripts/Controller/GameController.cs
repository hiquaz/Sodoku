using System;
using System.Linq;
using Meowdoku.Application;
using Meowdoku.Domain;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

namespace Meowdoku.Runtime
{
    public sealed class GameController : IInitializable, IDisposable
    {
        private readonly GameplayLevelContext _levelContext;
        private readonly BoardPresenter _boardPresenter;
        private readonly IGameplayScoreService _scoreService;
        private readonly IUserDataRepository _userDataRepository;
        private readonly ILevelSelectionService _levelSelectionService;

        private PuzzleSession _session;
        private UserData _userData;
        private bool _gameEnded;

        [Inject(Optional = true)] private HUDView _hudView;
        [Inject(Optional = true)] private GameplayPopupView _popupView;

        public GameController(
            GameplayLevelContext levelContext,
            BoardPresenter boardPresenter,
            IGameplayScoreService scoreService,
            IUserDataRepository userDataRepository,
            ILevelSelectionService levelSelectionService)
        {
            _levelContext = levelContext ?? throw new ArgumentNullException(nameof(levelContext));
            _boardPresenter = boardPresenter ?? throw new ArgumentNullException(nameof(boardPresenter));
            _scoreService = scoreService ?? throw new ArgumentNullException(nameof(scoreService));
            _userDataRepository = userDataRepository ?? throw new ArgumentNullException(nameof(userDataRepository));
            _levelSelectionService = levelSelectionService ?? throw new ArgumentNullException(nameof(levelSelectionService));
        }

        public void Initialize()
        {
            _userData = _userDataRepository.Load();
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
            _session = PuzzleSessionFactory.Create(puzzleDefinition);
            _scoreService.Reset(puzzleDefinition.Solution.CatPositions.Count);

            _boardPresenter.InputEnabled = true;
            _boardPresenter.Initialize(_session.Level);
            SubscribeBoardPresenter();
            RefreshBoard();
            RefreshHud();
            _popupView?.HideAll();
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
            if (!CanPlay())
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

            var state = _scoreService.State;
            state.IsCompleted = true;
            state.Stars = _scoreService.CalculateStars(true);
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
            progress.completed = true;
            progress.attempts++;
            progress.bestScore = Mathf.Max(progress.bestScore, scoreState.Score);
            progress.bestStars = Mathf.Max(progress.bestStars, scoreState.Stars);
            progress.bestCombo = Mathf.Max(progress.bestCombo, scoreState.BestCombo);

            _userData.totalScore = Mathf.Max(_userData.totalScore, CalculateTotalBestScore(_userData));
            _userData.highestUnlockedLevelIndex = Mathf.Max(
                _userData.highestUnlockedLevelIndex,
                Mathf.Min(_levelContext.LevelIndex + 1, _levelSelectionService.LevelCount - 1));
            _userData.currentLevelIndex = _levelContext.LevelIndex;
            _userDataRepository.Save(_userData);
        }

        private void SaveAttemptProgress(GameplayScoreState scoreState)
        {
            var progress = _userData.GetOrCreateLevel(_levelContext.LevelId, _levelContext.LevelIndex);
            progress.attempts++;
            progress.bestScore = Mathf.Max(progress.bestScore, scoreState.Score);
            progress.bestCombo = Mathf.Max(progress.bestCombo, scoreState.BestCombo);
            _userData.currentLevelIndex = _levelContext.LevelIndex;
            _userDataRepository.Save(_userData);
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

        private void ShowSettings()
        {
            _boardPresenter.InputEnabled = false;
            _popupView?.ShowSettings();
        }

        private void HideSettings()
        {
            _popupView?.HideSettings();
            _boardPresenter.InputEnabled = !_gameEnded;
        }

        private void ResumeLevel()
        {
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
            => !_gameEnded && _session != null;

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
        private readonly IUserDataRepository _userDataRepository;
        private readonly LevelAsset[] _levels;
        private readonly UserData _userData;

        public int CurrentLevelIndex => Mathf.Clamp(_userData.currentLevelIndex, 0, LevelCount - 1);
        public int LevelCount => _levels.Length;

        public LevelSelectionService(IUserDataRepository userDataRepository)
        {
            _userDataRepository = userDataRepository ?? throw new ArgumentNullException(nameof(userDataRepository));
            _levels = Resources.LoadAll<LevelAsset>("LevelData")
                .OrderBy(level => level.name)
                .ToArray();

            if (_levels.Length == 0)
                throw new InvalidOperationException("No LevelAsset found in Resources/LevelData.");

            _userData = _userDataRepository.Load();
            _userData.currentLevelIndex = CurrentLevelIndex;
            _userDataRepository.Save(_userData);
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
            _userDataRepository.Save(_userData);
        }

        public bool HasNextLevel()
            => CurrentLevelIndex + 1 < LevelCount;

        public void SelectNextLevel()
        {
            if (HasNextLevel())
                SelectLevel(CurrentLevelIndex + 1);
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

    public interface IGameplayScoreService
    {
        GameplayScoreState State { get; }
        void Reset(int totalCats);
        void RegisterCorrectCat();
        void RegisterWrongPick();
        int CalculateStars(bool completed);
    }

    public sealed class GameplayScoreService : IGameplayScoreService
    {
        private const int BaseCatScore = 100;
        private const int ComboBonusStep = 25;
        private const int MaxMistakesBeforeFail = 3;

        public GameplayScoreState State { get; } = new GameplayScoreState();

        public void Reset(int totalCats)
        {
            State.Score = 0;
            State.Combo = 0;
            State.BestCombo = 0;
            State.Stars = 3;
            State.Mistakes = 0;
            State.CatsFound = 0;
            State.TotalCats = Mathf.Max(0, totalCats);
            State.IsFailed = false;
            State.IsCompleted = false;
        }

        public void RegisterCorrectCat()
        {
            if (State.IsFailed || State.IsCompleted)
                return;

            State.Combo++;
            State.BestCombo = Mathf.Max(State.BestCombo, State.Combo);
            State.CatsFound++;
            State.Score += BaseCatScore + Mathf.Max(0, State.Combo - 1) * ComboBonusStep;
            State.Stars = CalculateStars(false);
        }

        public void RegisterWrongPick()
        {
            if (State.IsFailed || State.IsCompleted)
                return;

            State.Combo = 0;
            State.Mistakes++;
            State.IsFailed = State.Mistakes > MaxMistakesBeforeFail;
            State.Stars = CalculateStars(false);
        }

        public int CalculateStars(bool completed)
        {
            if (!completed && State.IsFailed)
                return 0;
            if (State.Mistakes == 0)
                return 3;
            if (State.Mistakes <= 1)
                return 2;
            if (State.Mistakes <= MaxMistakesBeforeFail)
                return 1;

            return 0;
        }
    }

    [Serializable]
    public sealed class GameplayScoreState
    {
        public int Score;
        public int Combo;
        public int BestCombo;
        public int Stars;
        public int Mistakes;
        public int CatsFound;
        public int TotalCats;
        public bool IsFailed;
        public bool IsCompleted;
    }

    public static class SceneNames
    {
        public const string Home = "Home";
        public const string Gameplay = "Sodoku";
    }
}
