using System;
using Meowdoku.Runtime;
using UnityEngine.SceneManagement;
using Zenject;

namespace Meowdoku.Home
{
    public class HomeControllerOld : IInitializable, IDisposable
    {
        private readonly UserData _userData;
        private readonly ILevelSelectionService _levelSelectionService;

        [Inject(Optional = true)] private HomeViewOld _homeViewOld;
        [Inject(Optional = true)] private SelectLevelOld _selectLevelOld;
        [Inject(Optional = true)] private UIControllerOld _uiControllerOld;

        public HomeControllerOld(
            UserData userData,
            ILevelSelectionService levelSelectionService)
        {
            _userData = userData ?? throw new ArgumentNullException(nameof(userData));
            _levelSelectionService = levelSelectionService ?? throw new ArgumentNullException(nameof(levelSelectionService));
        }

        public void Initialize()
        {
            if (_homeViewOld != null)
            {
                _homeViewOld.ContinueRequested += ContinueCurrentLevel;
                _homeViewOld.SelectLevelRequested += ShowSelectLevel;
                _homeViewOld.DailyPuzzleRequested += ContinueCurrentLevel;
            }

            if (_selectLevelOld != null)
            {
                _selectLevelOld.Initialize(_userData, _levelSelectionService);
                _selectLevelOld.LevelSelected += PlayLevelOld;
                _selectLevelOld.BackRequested += ShowHome;
            }

            RefreshHomeView();
            _uiControllerOld?.ShowHome();
        }

        public void Dispose()
        {
            if (_homeViewOld != null)
            {
                _homeViewOld.ContinueRequested -= ContinueCurrentLevel;
                _homeViewOld.SelectLevelRequested -= ShowSelectLevel;
                _homeViewOld.DailyPuzzleRequested -= ContinueCurrentLevel;
            }

            if (_selectLevelOld != null)
            {
                _selectLevelOld.LevelSelected -= PlayLevelOld;
                _selectLevelOld.BackRequested -= ShowHome;
            }
        }

        private void ContinueCurrentLevel()
        {
            LoadGameplay();
        }

        private void ShowSelectLevel()
        {
            _selectLevelOld?.CreateView();
            _uiControllerOld?.ShowSelectLevel();
        }

        private void PlayLevelOld(int levelIndex)
        {
            var highestUnlockedLevelIndex = Math.Max(0, _userData.highestUnlockedLevelIndex);

            if (levelIndex > highestUnlockedLevelIndex)
                return;

            _levelSelectionService.SelectLevel(levelIndex);
            LoadGameplay();
        }

        private void RefreshHomeView()
        {
            if (_homeViewOld == null)
                return;

            _homeViewOld.SetCurrentLevel(_levelSelectionService.CurrentLevelIndex);
            _homeViewOld.SetTotalStars(CalculateTotalStars());
            _homeViewOld.SetContinueInteractable(_levelSelectionService.LevelCount > 0);
        }

        private void ShowHome()
        {
            RefreshHomeView();
            _uiControllerOld?.ShowHome();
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
