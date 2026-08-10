using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Meowdoku.Gameplay
{
    public class GameplayView : MonoBehaviour
    {
        public TMP_Text scoreText;
        public StarDisplay lifeCounter;
        public Button settingButton;
        public Button homeButton;
        
        public StarDisplay starCounter;
        public Slider scoreSlider;
        
        public ComboText comboText;
        public Slider comboSlider;
        
        public Button hintButton;
        public TMP_Text hintCountText;
    }
}