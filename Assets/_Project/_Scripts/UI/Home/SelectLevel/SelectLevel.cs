using System;
using Meowdoku.Runtime;
using UnityEngine;
using UnityEngine.UI;

namespace Meowdoku.Home
{
    public class SelectLevel : Popup
    {
        [SerializeField] private SelectLevelItemViewOld itemViewOld;
        [SerializeField] private Transform _contentHolder;
        [SerializeField] private Button _closeButton;
        [SerializeField] private ScrollRect _scrollRect;
       
        private UserData _userData;
        private ILevelSelectionService _levelSelectionService;
        private Coroutine _scrollRoutine;

        public event Action<int> LevelSelected;
        public event Action BackRequested;

        protected override void Awake()
        {
            base.Awake();
            if (_scrollRect == null)
                _scrollRect = GetComponentInChildren<ScrollRect>(true);
            if (_closeButton != null)
                _closeButton.onClick.AddListener(OnBackClicked);
        }

        private void OnBackClicked() => BackRequested?.Invoke();

        public void Initialize(UserData userData, ILevelSelectionService levelSelectionService)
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

            var highestUnlockedLevelIndex = 
                Mathf.Clamp(userData.highestUnlockedLevelIndex, 0, Mathf.Max(0, _levelSelectionService.LevelCount - 1));

            itemViewOld.gameObject.SetActive(false);
            RectTransform currentItem = null;

            for (var i = 0; i < _levelSelectionService.LevelCount; i++)
            {
                var level = _levelSelectionService.GetLevel(i);
                var levelId = string.IsNullOrWhiteSpace(level.levelID) ? level.name : level.levelID;

                var progress = FindProgress(userData, levelId, i);
                var item = Instantiate(itemViewOld, _contentHolder);
                item.gameObject.SetActive(true);
                var isCurrent = i == highestUnlockedLevelIndex;
                item.Setup(i, i > highestUnlockedLevelIndex, isCurrent,
                    progress?.bestStars ?? 0,
                    OnItemSelected);
                if (isCurrent)
                    currentItem = item.transform as RectTransform;
            }

            if (_scrollRoutine != null)
                StopCoroutine(_scrollRoutine);
            _scrollRoutine = StartCoroutine(ScrollToItemNextFrame(currentItem));
        }

        private System.Collections.IEnumerator ScrollToItemNextFrame(RectTransform target)
        {
            yield return null;
            Canvas.ForceUpdateCanvases();
            _scrollRoutine = null;

            if (_scrollRect == null || target == null || _scrollRect.content == null)
                yield break;

            var viewport = _scrollRect.viewport != null
                ? _scrollRect.viewport
                : _scrollRect.transform as RectTransform;
            if (viewport == null)
                yield break;

            var contentBounds = RectTransformUtility.CalculateRelativeRectTransformBounds(
                _scrollRect.content, _scrollRect.content);
            var targetBounds = RectTransformUtility.CalculateRelativeRectTransformBounds(
                _scrollRect.content, target);
            var scrollableHeight = contentBounds.size.y - viewport.rect.height;
            if (scrollableHeight <= 0f)
            {
                _scrollRect.verticalNormalizedPosition = 1f;
                yield break;
            }

            var distanceFromTop = contentBounds.max.y - targetBounds.center.y;
            var desiredOffset = distanceFromTop - viewport.rect.height * 0.5f;
            _scrollRect.verticalNormalizedPosition =
                1f - Mathf.Clamp01(desiredOffset / scrollableHeight);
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

        private static LevelProgressData FindProgress(UserData userData, string levelId, int levelIndex)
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
    }
}
