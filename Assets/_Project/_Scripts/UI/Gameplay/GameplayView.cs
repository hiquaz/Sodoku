using Meowdoku.Application;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Meowdoku.Gameplay
{
    public class GameplayView : MonoBehaviour
    {
        [Header("Hint Settings")]
        [SerializeField, Min(0.1f)] private float hintResetHours = 6f;

        public System.TimeSpan HintResetInterval => System.TimeSpan.FromHours(hintResetHours);

        public TMP_Text levelText;
        public TMP_Text targetText;
        public NumberCounterText scoreText;
        public StarDisplay lifeCounter;
        
        public StarProgressDisplay starProgress;
        
        public ComboText comboText;
        public SliderAnimation comboSlider;
        
        public TMP_Text hintCountText;
        
        public Button settingButton;
        public Button homeButton;
        public Button hintButton;

        private int _displayedScore = int.MinValue;
        private int _displayedCombo = int.MinValue;
        private int _displayedMistakes = int.MinValue;
        private int _displayedTargetsFound = int.MinValue;
        private int _displayedTargetTotal = int.MinValue;
        
        public void Refresh(GameplayScoreState state)
        {
            if (state == null)
                return;

            if (scoreText != null && _displayedScore != state.Score)
            {
                _displayedScore = state.Score;
                scoreText.SetValue(state.Score);
            }

            if (_displayedTargetsFound != state.CatsFound || _displayedTargetTotal != state.TotalCats)
            {
                _displayedTargetsFound = state.CatsFound;
                _displayedTargetTotal = state.TotalCats;
                SetText(targetText, $"{state.CatsFound}/{state.TotalCats}");
            }

            if (_displayedCombo != state.Combo)
            {
                _displayedCombo = state.Combo;
                comboText?.SetCombo(state.Combo);
            }

            comboSlider?.SetValue(state.ComboNormalized, false);

            starProgress?.Refresh(state);

            if (lifeCounter != null && _displayedMistakes != state.Mistakes)
            {
                bool animate = _displayedMistakes != int.MinValue;
                _displayedMistakes = state.Mistakes;
                int lives = 3 - state.Mistakes;
                if (animate)
                    lifeCounter.SetStar(lives, true);
                else
                    lifeCounter.SetDefaultStar(lives);
            }

        }
        public void SetLevel(int levelIndex) => SetText(levelText, $"Level {levelIndex + 1}");
        
        public void SetHints(int current, int maximum, System.TimeSpan timeUntilReset)
        {
            current = Mathf.Clamp(current, 0, maximum);
            if (current > 0)
                SetText(hintCountText, $"Hint <color=green>{current}/{maximum}</color>");
            else
                SetText(hintCountText, $"Reset <color=green>{Mathf.FloorToInt((float)timeUntilReset.TotalHours):00}:{timeUntilReset.Minutes:00}:{timeUntilReset.Seconds:00}</color>");
            if (hintButton != null) hintButton.interactable = current > 0;
        }

        public void SetHints(int current, int maximum)
        {
            SetHints(current, maximum, System.TimeSpan.Zero);
        }
        
        private void SetText(TMP_Text text, string value)
        {
            if (text != null)
                text.text = value;
        }
    }
}
