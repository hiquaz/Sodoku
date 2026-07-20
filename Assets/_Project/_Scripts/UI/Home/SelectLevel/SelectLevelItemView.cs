using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Meowdoku.Home
{
    public class SelectLevelItemView : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private TMP_Text _levelText;
        [SerializeField] private StarGroup _starGroup;
        [SerializeField] private GameObject _lockIcon;
        [SerializeField] private GameObject _currentFrame;
        
        public void OnPointerClick(PointerEventData eventData)
        {
            
        }
    }
}