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
        [SerializeField] private TMP_Text _totalStarsText;

        public event Action ContinueRequested;
        public event Action SelectLevelRequested;
        public event Action DailyPuzzleRequested;

        private void Awake()
        {
            _continueButton = _continueButton ?? FindButton("ButtonContinue");
            _selectLevelButton = _selectLevelButton ?? FindButton("ButtonPlay");
            _dailyPuzzleButton = _dailyPuzzleButton ?? FindButton("ButtonDaily");
            _currentLevelText = _currentLevelText ?? FindText("Text_CurrentLevel") ?? FindText("Text_Value");
            _totalStarsText = _totalStarsText ?? FindText("Text_TotalStars");
        }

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

        public void SetTotalStars(int totalStars)
        {
            if (_totalStarsText == null)
                _totalStarsText = FindText("Text_TotalStars") ?? FindText("Text_Star") ?? FindText("Star");
            if (_totalStarsText != null)
                _totalStarsText.text = Mathf.Max(0, totalStars).ToString();
        }

        private TMP_Text FindText(string objectName)
        {
            var texts = GetComponentsInChildren<TMP_Text>(true);
            for (var i = 0; i < texts.Length; i++)
                if (texts[i].name == objectName)
                    return texts[i];
            return null;
        }

        private Button FindButton(string objectName)
        {
            var buttons = GetComponentsInChildren<Button>(true);
            for (var i = 0; i < buttons.Length; i++)
                if (buttons[i].name == objectName)
                    return buttons[i];
            return null;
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
