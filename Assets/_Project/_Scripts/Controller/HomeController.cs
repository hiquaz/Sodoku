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
                _selectLevel.BackRequested += ShowHome;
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
            {
                _selectLevel.LevelSelected -= PlayLevel;
                _selectLevel.BackRequested -= ShowHome;
            }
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
            _homeView.SetTotalStars(CalculateTotalStars());
            _homeView.SetContinueInteractable(_levelSelectionService.LevelCount > 0);
        }

        private void ShowHome()
        {
            RefreshHomeView();
            _uiController?.ShowHome();
        }

        private int CalculateTotalStars()
        {
            var total = 0;
            if (_userData.levels != null)
            {
                for (var i = 0; i < _userData.levels.Count; i++)
                    if (_userData.levels[i] != null)
                        total += UnityEngine.Mathf.Clamp(_userData.levels[i].bestStars, 0, 3);
            }
            _userData.totalStars = total;
            return total;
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
