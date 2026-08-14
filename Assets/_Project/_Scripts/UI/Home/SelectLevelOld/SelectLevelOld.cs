using System;
using Meowdoku.Runtime;
using UnityEngine;
using UnityEngine.UI;

namespace Meowdoku.Home
{
    public class SelectLevelOld : MonoBehaviour
    {
        [SerializeField] private SelectLevelItemViewOld itemViewOld;
        [SerializeField] private Transform _contentHolder;

        private UserData _userData;
        private ILevelSelectionService _levelSelectionService;

        public event Action<int> LevelSelected;
        public event Action BackRequested;
        private Button _backButton;

        private void Awake()
        {
            if (itemViewOld == null)
            {
                var item = FindObject("Level");
                itemViewOld = item != null ? item.GetComponent<SelectLevelItemViewOld>() : null;
            }
            if (_contentHolder == null)
            {
                var holder = FindObject("LevelHolder");
                _contentHolder = holder != null ? holder.transform : null;
            }
            var back = FindObject("ButtonHome");
            _backButton = back != null ? back.GetComponent<Button>() : null;
        }

        private void OnEnable()
        {
            if (_backButton != null)
                _backButton.onClick.AddListener(OnBackClicked);
        }

        private void OnDisable()
        {
            if (_backButton != null)
                _backButton.onClick.RemoveListener(OnBackClicked);
        }

        private void OnBackClicked() => BackRequested?.Invoke();

        public void Initialize(
            UserData userData,
            ILevelSelectionService levelSelectionService)
        {
            _userData = userData;
            _levelSelectionService = levelSelectionService;
        }

        public void CreateView()
        {
            if (itemViewOld == null || _contentHolder == null || _levelSelectionService == null)
                return;

            ClearItems();

            var userData = _userData ?? new UserData();
            userData.CheckNullableObject();

            var highestUnlockedLevelIndex = Mathf.Clamp(
                userData.highestUnlockedLevelIndex,
                0,
                Mathf.Max(0, _levelSelectionService.LevelCount - 1));

            itemViewOld.gameObject.SetActive(false);

            for (var i = 0; i < _levelSelectionService.LevelCount; i++)
            {
                var level = _levelSelectionService.GetLevel(i);
                var levelId = string.IsNullOrWhiteSpace(level.levelID)
                    ? level.name
                    : level.levelID;

                var progress = FindProgress(userData, levelId, i);
                var item = Instantiate(itemViewOld, _contentHolder);
                item.gameObject.SetActive(true);
                item.Setup(
                    i,
                    i > highestUnlockedLevelIndex,
                    i == _levelSelectionService.CurrentLevelIndex,
                    progress?.bestStars ?? 0,
                    OnItemSelected);
            }
        }

        private void ClearItems()
        {
            for (var i = _contentHolder.childCount - 1; i >= 0; i--)
            {
                var child = _contentHolder.GetChild(i);
                if (child == itemViewOld.transform)
                    continue;

                Destroy(child.gameObject);
            }
        }

        private void OnItemSelected(int levelIndex)
        {
            LevelSelected?.Invoke(levelIndex);
        }

        private static LevelProgressData FindProgress(
            UserData userData,
            string levelId,
            int levelIndex)
        {
            if (userData?.levels == null)
                return null;

            for (var i = 0; i < userData.levels.Count; i++)
            {
                var progress = userData.levels[i];
                if (progress == null)
                    continue;

                if (progress.levelId == levelId || progress.levelIndex == levelIndex)
                    return progress;
            }

            return null;
        }

        private static GameObject FindObject(string objectName)
        {
            var transforms = FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (var i = 0; i < transforms.Length; i++)
                if (transforms[i].name == objectName)
                    return transforms[i].gameObject;
            return null;
        }
    }
}
