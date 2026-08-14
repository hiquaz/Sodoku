using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Meowdoku.Home
{
    public class HomeViewOld : MonoBehaviour
    {
        [Header("Buttons")]
        [SerializeField] private Button _continueButton;
        [SerializeField] private Button _selectLevelButton;
        [SerializeField] private Button _dailyPuzzleButton; // for late
        [SerializeField] private Button[] _settingButtons;
        [SerializeField] private Button _closeSettingButton;
        [SerializeField] private Button _resumeSettingButton;
        [SerializeField] private GameObject _settingPopup;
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
            if (_settingButtons == null || _settingButtons.Length == 0)
                _settingButtons = FindButtons("ButtonSetting");
            _settingPopup = _settingPopup ?? FindObject("PopupSetting");
            _closeSettingButton = _closeSettingButton ?? FindButtonIn(_settingPopup, "Button_Close");
            _resumeSettingButton = _resumeSettingButton ?? FindButtonIn(_settingPopup, "Button_Resume");
            SetSettingsVisible(false);
        }

        private void OnEnable()
        {
            AddListener(_continueButton, OnContinueButtonClick);
            AddListener(_selectLevelButton, OnSelectLevelButtonClick);
            AddListener(_dailyPuzzleButton, OnDailyPuzzleButtonClick);
            AddListeners(_settingButtons, ShowSettings);
            AddListener(_closeSettingButton, HideSettings);
            AddListener(_resumeSettingButton, HideSettings);
        }

        private void OnDisable()
        {
            RemoveListener(_continueButton, OnContinueButtonClick);
            RemoveListener(_selectLevelButton, OnSelectLevelButtonClick);
            RemoveListener(_dailyPuzzleButton, OnDailyPuzzleButtonClick);
            RemoveListeners(_settingButtons, ShowSettings);
            RemoveListener(_closeSettingButton, HideSettings);
            RemoveListener(_resumeSettingButton, HideSettings);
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

        private Button[] FindButtons(string objectName)
        {
            var canvas = GetComponentInParent<Canvas>();
            if (canvas == null)
                return Array.Empty<Button>();
            var buttons = canvas.GetComponentsInChildren<Button>(true);
            var result = new System.Collections.Generic.List<Button>();
            for (var i = 0; i < buttons.Length; i++)
                if (buttons[i].name == objectName)
                    result.Add(buttons[i]);
            return result.ToArray();
        }

        private static Button FindButtonIn(GameObject root, string objectName)
        {
            if (root == null)
                return null;
            var buttons = root.GetComponentsInChildren<Button>(true);
            for (var i = 0; i < buttons.Length; i++)
                if (buttons[i].name == objectName)
                    return buttons[i];
            return null;
        }

        private GameObject FindObject(string objectName)
        {
            var canvas = GetComponentInParent<Canvas>();
            if (canvas == null)
                return null;
            var transforms = canvas.GetComponentsInChildren<Transform>(true);
            for (var i = 0; i < transforms.Length; i++)
                if (transforms[i].name == objectName)
                    return transforms[i].gameObject;
            return null;
        }

        private void ShowSettings() => SetSettingsVisible(true);
        private void HideSettings() => SetSettingsVisible(false);

        private void SetSettingsVisible(bool visible)
        {
            if (_settingPopup != null)
                _settingPopup.SetActive(visible);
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

        private static void AddListeners(Button[] buttons, UnityEngine.Events.UnityAction action)
        {
            if (buttons == null)
                return;
            for (var i = 0; i < buttons.Length; i++)
                AddListener(buttons[i], action);
        }

        private static void RemoveListeners(Button[] buttons, UnityEngine.Events.UnityAction action)
        {
            if (buttons == null)
                return;
            for (var i = 0; i < buttons.Length; i++)
                RemoveListener(buttons[i], action);
        }
    }

}
