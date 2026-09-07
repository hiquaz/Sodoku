using Meowdoku.Runtime;
using System;
using Meowdoku.Analytics;
using UnityEngine.SceneManagement;
using Zenject;

namespace Meowdoku.Home
{
    public sealed class HomeController : IInitializable, IDisposable
    {
        private readonly UserData userData;
        private readonly ILevelSelectionService levelSelectionService;
        private readonly HomeView homeView;
        private readonly SelectLevel selectLevel;
        private readonly UIController uiController;

        public HomeController(
            UserData userData,
            ILevelSelectionService levelSelectionService,
            HomeView homeView,
            SelectLevel selectLevel,
            UIController uiController)
        {
            this.userData = userData ?? throw new ArgumentNullException(nameof(userData));
            this.levelSelectionService = levelSelectionService ?? throw new ArgumentNullException(nameof(levelSelectionService));
            this.homeView = homeView ?? throw new ArgumentNullException(nameof(homeView));
            this.selectLevel = selectLevel ?? throw new ArgumentNullException(nameof(selectLevel));
            this.uiController = uiController ?? throw new ArgumentNullException(nameof(uiController));
        }

        public void Initialize()
        {
            SelectHighestUnlockedLevel();
            homeView.continueButton?.onClick.AddListener(ContinueCurrentLevel);
            homeView.selectLevelButton?.onClick.AddListener(ShowSelectLevel);
            homeView.dailyPuzzleButton?.onClick.AddListener(ContinueCurrentLevel);

            selectLevel.Initialize(userData, levelSelectionService);
            selectLevel.LevelSelected += PlayLevel;
            selectLevel.BackRequested += ShowHome;

            RefreshHomeView();
            
            uiController.homeView.OpenHome();
        }

        public void Dispose()
        {
            homeView.continueButton?.onClick.RemoveListener(ContinueCurrentLevel);
            homeView.selectLevelButton?.onClick.RemoveListener(ShowSelectLevel);
            homeView.dailyPuzzleButton?.onClick.RemoveListener(ContinueCurrentLevel);

            selectLevel.LevelSelected -= PlayLevel;
            selectLevel.BackRequested -= ShowHome;
        }

        private void ContinueCurrentLevel()
        {
            SelectHighestUnlockedLevel();
            EventTracking.Instance?.HomePlay(levelSelectionService.CurrentLevelIndex + 1);
            LoadGameplay();
        }

        private void ShowSelectLevel()
        {
            selectLevel.CreateView();
            uiController.ShowSelectLevel();
        }

        private void PlayLevel(int levelIndex)
        {
            int highestUnlockedLevelIndex = Math.Max(0, userData.highestUnlockedLevelIndex);
            if (levelIndex > highestUnlockedLevelIndex)
                return;

            EventTracking.Instance?.HomeLevelSelect(levelIndex + 1, GetLevelStars(levelIndex));
            levelSelectionService.SelectLevel(levelIndex);
            LoadGameplay();
        }

        private void ShowHome()
        {
            RefreshHomeView();
            if (uiController.selectLevel.IsOpening)
            {
                uiController.selectLevel?.ClosePopup();
            }
            uiController.homeView.OpenHome();
        }

        private void RefreshHomeView()
        {
            homeView.SetCurrentLevel(GetHighestUnlockedLevelIndex());
            homeView.SetContinueInteractable(levelSelectionService.LevelCount > 0);
        }

        private int GetHighestUnlockedLevelIndex()
        {
            return Math.Min(
                Math.Max(0, userData.highestUnlockedLevelIndex),
                Math.Max(0, levelSelectionService.LevelCount - 1));
        }

        private void SelectHighestUnlockedLevel()
        {
            if (levelSelectionService.LevelCount > 0)
                levelSelectionService.SelectLevel(GetHighestUnlockedLevelIndex());
        }

        private int GetLevelStars(int levelIndex)
        {
            if (userData.levels == null)
                return 0;

            for (var i = 0; i < userData.levels.Count; i++)
            {
                var progress = userData.levels[i];
                if (progress != null && progress.levelIndex == levelIndex)
                    return progress.bestStars;
            }

            return 0;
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
