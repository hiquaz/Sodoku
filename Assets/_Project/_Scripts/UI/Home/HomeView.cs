using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Meowdoku.Home
{
    public class HomeView : MonoBehaviour
    {
        public Button continueButton;
        public Button selectLevelButton;
        public Button dailyPuzzleButton;

        public TMP_Text currentLevelText;
        public TMP_Text dailyTimeCounterText;

        [SerializeField] private UIEntranceAnimator _animator;

        public void OpenHome()
        {
            _animator?.Play();
        }
        
        public void SetCurrentLevel(int levelIndex)
        {
            if (currentLevelText != null)
                currentLevelText.text = $"Level {Mathf.Max(0, levelIndex) + 1}";
        }

        public void SetContinueInteractable(bool interactable)
        {
            if (continueButton != null)
                continueButton.interactable = interactable;
        }

        public void SetDailyTime(string value)
        {
            if (dailyTimeCounterText != null)
                dailyTimeCounterText.text = value ?? string.Empty;
        }
    }
}
