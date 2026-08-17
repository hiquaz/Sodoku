using Meowdoku.Application;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Meowdoku.Gameplay
{
    public class GameplayView : MonoBehaviour
    {
        public TMP_Text levelText;
        public TMP_Text scoreText;
        public StarDisplay lifeCounter;
        
        public StarDisplay starCounter;
        public Slider scoreSlider;
        
        public ComboText comboText;
        public Slider comboSlider;
        
        public TMP_Text hintCountText;
        
        public Button settingButton;
        public Button homeButton;
        public Button hintButton;
        
        public void Refresh(GameplayScoreState state)
        {
            if (state == null)
                return;

            SetText(scoreText, state.Score.ToString());
            // SetText(comboText, $"x{state.Combo}");
            // SetText(starsText, state.Stars.ToString());
            // SetText(mistakesText, $"{state.Mistakes}/3");
            // SetText(catsText, $"{state.CatsFound}/{state.TotalCats}");
            // SetText(timeText, FormatTime(state.ElapsedSeconds));
            // if (comboTimerSlider != null)
            //     comboTimerSlider.value = state.ComboNormalized;
            // if (comboTimerFill != null)
            //     comboTimerFill.fillAmount = state.ComboNormalized;
            // if (starProgressSlider != null)
            //     starProgressSlider.value = state.StarProgressNormalized;
            // SetText(starThresholdText,
            //     $"1 STAR {state.OneStarScore}   2 STARS {state.TwoStarScore}   3 STARS {state.ThreeStarScore}");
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