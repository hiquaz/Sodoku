using System;
using Meowdoku.Application;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Meowdoku.Gameplay
{
    public class LevelComplete : Popup
    {
        public System.Action ReturnHomeRequest;
        public System.Action ReplayRequest;
        public System.Action NextLevelRequest;
        
        [SerializeField] private StarDisplay _starDisplay;
        [SerializeField] private NumberCounterText _scoreText;
        [SerializeField] private GameObject _highScoreIcon;
        [SerializeField] private TMP_Text _timeText;
        [SerializeField] private TMP_Text _highComboText;

        [SerializeField] private Button _homeButton;
        [SerializeField] private Button _replayButton;
        [SerializeField] private Button _nextLevelButton;

        private void Start()
        {
            _homeButton.onClick.AddListener(ReturnHome);
            _replayButton.onClick.AddListener(Replay);
            _nextLevelButton.onClick.AddListener(NextLevel);
        }

        void ReturnHome()
        {
            ReturnHomeRequest?.Invoke();
        }

        void Replay()
        {
            ReplayRequest?.Invoke();
        }

        void NextLevel()
        {
            NextLevelRequest?.Invoke();
        }

        public void ShowLevelComplete(GameplayScoreState state, bool isNewHighScore)
        {
            if (state == null)
                return;

            _starDisplay?.SetDefaultStar(0);
            _scoreText?.SetValueImmediate(0);
            _highScoreIcon?.SetActive(isNewHighScore);
            SetText(_timeText, FormatTime(state.ElapsedSeconds));
            SetText(_highComboText, $"X{state.BestCombo}");

            OpenPopup();
            SoundManager.Instance?.Play(SoundId.LevelComplete);

            _starDisplay?.SetStar(state.Stars, true);
            _scoreText?.SetValue(state.Score);
        }

        public override void SetDefault()
        {
            base.SetDefault();
            _starDisplay?.SetDefaultStar(0);
            _scoreText?.SetValueImmediate(0);
            _highScoreIcon?.SetActive(false);
        }

        private static void SetText(TMP_Text text, string value)
        {
            if (text != null)
                text.text = value;
        }

        private static string FormatTime(float seconds)
        {
            int totalSeconds = Mathf.Max(0, Mathf.FloorToInt(seconds));
            return $"{totalSeconds / 60:00}:{totalSeconds % 60:00}";
        }
    }
}
