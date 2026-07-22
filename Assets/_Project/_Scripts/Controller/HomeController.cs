using System;
using Meowdoku.Runtime;
using UnityEngine.SceneManagement;
using Zenject;

namespace Meowdoku.Home
{
    public class HomeController : IInitializable, IDisposable
    {
        private readonly UserData _userData;
        private readonly ILevelSelectionService _levelSelectionService;

        [Inject(Optional = true)] private HomeView _homeView;
        [Inject(Optional = true)] private SelectLevel _selectLevel;
        [Inject(Optional = true)] private UIController _uiController;

        public HomeController(
            UserData userData,
            ILevelSelectionService levelSelectionService)
        {
            _userData = userData ?? throw new ArgumentNullException(nameof(userData));
            _levelSelectionService = levelSelectionService ?? throw new ArgumentNullException(nameof(levelSelectionService));
        }

        public void Initialize()
        {
            if (_homeView != null)
            {
                _homeView.ContinueRequested += ContinueCurrentLevel;
                _homeView.SelectLevelRequested += ShowSelectLevel;
                _homeView.DailyPuzzleRequested += ContinueCurrentLevel;
            }

            if (_selectLevel != null)
            {
                _selectLevel.Initialize(_userData, _levelSelectionService);
                _selectLevel.LevelSelected += PlayLevel;
            }

            RefreshHomeView();
            _uiController?.ShowHome();
        }

        public void Dispose()
        {
            if (_homeView != null)
            {
                _homeView.ContinueRequested -= ContinueCurrentLevel;
                _homeView.SelectLevelRequested -= ShowSelectLevel;
                _homeView.DailyPuzzleRequested -= ContinueCurrentLevel;
            }

            if (_selectLevel != null)
                _selectLevel.LevelSelected -= PlayLevel;
        }

        private void ContinueCurrentLevel()
        {
            LoadGameplay();
        }

        private void ShowSelectLevel()
        {
            _selectLevel?.CreateView();
            _uiController?.ShowSelectLevel();
        }

        private void PlayLevel(int levelIndex)
        {
            var highestUnlockedLevelIndex = Math.Max(0, _userData.highestUnlockedLevelIndex);

            if (levelIndex > highestUnlockedLevelIndex)
                return;

            _levelSelectionService.SelectLevel(levelIndex);
            LoadGameplay();
        }

        private void RefreshHomeView()
        {
            if (_homeView == null)
                return;

            _homeView.SetCurrentLevel(_levelSelectionService.CurrentLevelIndex);
            _homeView.SetContinueInteractable(_levelSelectionService.LevelCount > 0);
        }

        private static void LoadGameplay()
        {
            if (SceneLoader.Instance != null)
                SceneLoader.Instance.LoadSudoku();
            else
                SceneManager.LoadScene(SceneNames.Gameplay);
        }
    }
}
