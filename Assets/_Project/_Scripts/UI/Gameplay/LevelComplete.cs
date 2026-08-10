using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Meowdoku.Gameplay
{
    public class LevelComplete : MonoBehaviour
    {
        [SerializeField] private StarDisplay _starDisplay; // Do some star animation
        [SerializeField] private NumberCounterText _scoreText;
        [SerializeField] private GameObject _highScoreIcon;
        [SerializeField] private TMP_Text _timeText;
        [SerializeField] private TMP_Text _highComboText;

        [SerializeField] private Button _homeButton;
        [SerializeField] private Button _replayButton;
        [SerializeField] private Button _nextLevelButton;
        
        
    }
}