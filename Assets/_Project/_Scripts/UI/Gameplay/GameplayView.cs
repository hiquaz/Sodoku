using Meowdoku.Application;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Meowdoku.Gameplay
{
    public class GameplayView : MonoBehaviour
    {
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
        
        public void SetHints(int current, int maximum)
        {
            current = Mathf.Clamp(current, 0, maximum);
            SetText(hintCountText, $"Hint <color=green>{current}/{maximum}</color>");
            if (hintButton != null) hintButton.interactable = current > 0;
        }
        
        private void SetText(TMP_Text text, string value)
        {
            if (text != null)
                text.text = value;
        }
    }
}
