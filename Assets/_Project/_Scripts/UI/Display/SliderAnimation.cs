using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class SliderAnimation : MonoBehaviour
{
    [SerializeField] private Slider _slider;

    [Header("Animation")]
    [SerializeField] private float _duration = 0.4f;
    [SerializeField] private Ease _ease = Ease.OutCubic;

    private Tween _valueTween;

    public RectTransform TrackRect
    {
        get
        {
            if (_slider == null)
                return null;

            return _slider.fillRect != null
                ? _slider.fillRect.parent as RectTransform
                : _slider.transform as RectTransform;
        }
    }

    public void SetValue(float value, bool animated = true)
    {
        value = Mathf.Clamp01(value);

        _valueTween?.Kill();

        if (!animated)
        {
            _slider.value = value;
            return;
        }

        _valueTween = _slider.DOValue(value, _duration)
            .SetEase(_ease)
            .SetUpdate(true);
    }

    private void OnDestroy()
    {
        _valueTween?.Kill();
    }
}
