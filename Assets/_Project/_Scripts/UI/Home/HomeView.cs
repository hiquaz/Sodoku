using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Meowdoku.Home
{
    public class HomeView : MonoBehaviour
    {
        [Header("Buttons")]
        [SerializeField] private Button _playButton;
        [SerializeField] private Button _selectLevelButton;
        [SerializeField] private Button _dailyPuzzleButton; // for late
        [Header("Text")] 
        [SerializeField] private TMP_Text _currentLevelText;
        
        private void Start()
        {
            _playButton.onClick.AddListener(OnPlayButtonClick);
            _selectLevelButton.onClick.AddListener(OnSelectLevelButtonClick);
        }

        void OnPlayButtonClick()
        {
            
        }

        void OnSelectLevelButtonClick()
        {
            
        }
    }

}

