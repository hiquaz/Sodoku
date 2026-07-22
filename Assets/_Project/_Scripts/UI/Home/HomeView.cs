using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Meowdoku.Home
{
    public class HomeView : MonoBehaviour
    {
        [Header("Buttons")]
        [SerializeField] private Button _continueButton;
        [SerializeField] private Button _selectLevelButton;
        [SerializeField] private Button _dailyPuzzleButton; // for late
        [Header("Text")] 
        [SerializeField] private TMP_Text _currentLevelText;

        public event Action ContinueRequested;
        public event Action SelectLevelRequested;
        public event Action DailyPuzzleRequested;

        private void OnEnable()
        {
            AddListener(_continueButton, OnContinueButtonClick);
            AddListener(_selectLevelButton, OnSelectLevelButtonClick);
            AddListener(_dailyPuzzleButton, OnDailyPuzzleButtonClick);
        }

        private void OnDisable()
        {
            RemoveListener(_continueButton, OnContinueButtonClick);
            RemoveListener(_selectLevelButton, OnSelectLevelButtonClick);
            RemoveListener(_dailyPuzzleButton, OnDailyPuzzleButtonClick);
        }

        public void SetCurrentLevel(int levelIndex)
        {
            if (_currentLevelText != null)
                _currentLevelText.text = $"Level {levelIndex + 1}";
        }

        public void SetContinueInteractable(bool interactable)
        {
            if (_continueButton != null)
                _continueButton.interactable = interactable;
        }

        void OnContinueButtonClick()
        {
            ContinueRequested?.Invoke();
        }

        void OnSelectLevelButtonClick()
        {
            SelectLevelRequested?.Invoke();
        }

        private void OnDailyPuzzleButtonClick()
        {
            DailyPuzzleRequested?.Invoke();
        }

        private static void AddListener(Button button, UnityEngine.Events.UnityAction action)
        {
            if (button != null)
                button.onClick.AddListener(action);
        }

        private static void RemoveListener(Button button, UnityEngine.Events.UnityAction action)
        {
            if (button != null)
                button.onClick.RemoveListener(action);
        }
    }

}
