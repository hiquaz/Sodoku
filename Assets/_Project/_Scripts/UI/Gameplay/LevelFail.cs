using UnityEngine;
using Meowdoku.Application;
using UnityEngine.UI;

namespace Meowdoku.Gameplay
{
    public class LevelFail : Popup
    {
        public System.Action ReturnHomeRequest;
        public System.Action ReplayRequest;

        [SerializeField] private StarDisplay _starDisplay;
        [SerializeField] private NumberCounterText _scoreText;
        [SerializeField] private Button _homeButton;
        // some lost animation here
        [SerializeField] private Button _replayButton;
        
        private void Start()
        {
            _homeButton.onClick.AddListener(ReturnHome);
            _replayButton.onClick.AddListener(Replay);
        }
        void ReturnHome()
        {
            ReturnHomeRequest?.Invoke();
        }

        void Replay()
        {
            ReplayRequest?.Invoke();
        }

        public void ShowLevelFail(GameplayScoreState state)
        {
            if (state == null)
                return;

            _starDisplay?.SetDefaultStar(0);
            _scoreText?.SetValueImmediate(0);

            OpenPopup();
            SoundManager.Instance?.Play(SoundId.LevelFail);

            _starDisplay?.SetStar(state.Stars, true);
            _scoreText?.SetValue(state.Score);
        }

        public override void SetDefault()
        {
            base.SetDefault();
            _starDisplay?.SetDefaultStar(0);
            _scoreText?.SetValueImmediate(0);
        }
    }
}
