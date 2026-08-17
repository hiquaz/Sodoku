using UnityEngine;
using UnityEngine.UI;

namespace Meowdoku.Gameplay
{
    public class LevelFail : Popup
    {
        public System.Action ReturnHomeRequest;
        public System.Action ReplayRequest;
        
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

        public void ShowLevelFail()
        {
            OpenPopup();
        }
    }
}