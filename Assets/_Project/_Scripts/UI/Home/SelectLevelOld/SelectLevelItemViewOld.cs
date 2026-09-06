using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Meowdoku.Home
{
    public class SelectLevelItemViewOld : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private Image _frame;
        [SerializeField] private TMP_Text _levelText;
        [SerializeField] private StarGroup _starGroup;
        [SerializeField] private GameObject _lockIcon;
        [SerializeField] private GameObject _currentFrame;
        [SerializeField] private Material _grayScale;
        private int _levelIndex;
        private bool _isLocked;
        private Action<int> _clicked;

        private void Awake()
        {
            _levelText = _levelText ?? GetComponentInChildren<TMP_Text>(true);
            _starGroup = _starGroup ?? GetComponentInChildren<StarGroup>(true);
            _lockIcon = _lockIcon ?? FindChild("Lock");
            _currentFrame = _currentFrame ?? FindChild("Current");
        }

        public void Setup(
            int levelIndex,
            bool isLocked,
            bool isCurrent,
            int stars,
            Action<int> clicked)
        {
            _levelIndex = levelIndex;
            _isLocked = isLocked;
            _clicked = clicked;

            if (_levelText != null)
                _levelText.text = (levelIndex + 1).ToString();

            if (_starGroup != null)
            {
                _starGroup.SetStar(stars);
                _starGroup.gameObject.SetActive(!isLocked);
            }

            if (_frame != null)
                _frame.material = isLocked ? _grayScale : null;

            SetActive(_lockIcon, isLocked);
            SetActive(_currentFrame, isCurrent);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (_isLocked)
                return;

            _clicked?.Invoke(_levelIndex);
        }

        private static void SetActive(GameObject target, bool active)
        {
            if (target != null)
                target.SetActive(active);
        }

        private GameObject FindChild(string objectName)
        {
            var transforms = GetComponentsInChildren<Transform>(true);
            for (var i = 0; i < transforms.Length; i++)
                if (transforms[i].name == objectName)
                    return transforms[i].gameObject;
            return null;
        }
    }
}
