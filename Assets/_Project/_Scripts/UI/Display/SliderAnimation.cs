using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class SliderAnimation : MonoBehaviour
{
    [SerializeField] private Slider _slider;
    [SerializeField] private RectTransform _content;

    [Header("Animation")]
    [SerializeField] private float _duration = 0.4f;
    [SerializeField] private Ease _ease = Ease.OutCubic;
    [SerializeField] private float _punchScale = 0.05f;

    private Tween _valueTween;
    private Tween _punchTween;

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
            .SetUpdate(true)
            .OnComplete(() => PlayPunch());
    }

    private void PlayPunch()
    {
        if (_content == null) return;

        _punchTween?.Kill();
        _content.localScale = Vector3.one;

        _punchTween = _content
            .DOPunchScale(Vector3.one * _punchScale, 0.18f, 5, 0.5f)
            .SetUpdate(true);
    }

    private void OnDestroy()
    {
        _valueTween?.Kill();
        _punchTween?.Kill();
    }
}