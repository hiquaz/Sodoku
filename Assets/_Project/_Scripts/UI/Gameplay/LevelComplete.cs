using System;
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
        
        [SerializeField] private StarDisplay _starDisplay; // Do some star animation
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

        public void ShowLevelComplete() // add info level here
        {
            OpenPopup();
        }
    }
}