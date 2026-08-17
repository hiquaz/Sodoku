using DG.Tweening;
using TMPro;
using UnityEngine;

public class NumberCounterText : MonoBehaviour
{
    [SerializeField] private TMP_Text valueText;

    [Header("Format")]
    [SerializeField] private string prefix = "";
    [SerializeField] private string suffix = "";
    [SerializeField] private bool useThousandsSeparator = true;

    [Header("Animation")]
    [SerializeField] private float duration = 0.3f;
    [SerializeField] private Ease ease = Ease.OutCubic;

    private double _currentValue;
    private Tween _counterTween;

    public double Value => _currentValue;

    public void SetValue(double targetValue)
    {
        SetValue(targetValue, duration);
    }

    public void SetValue(double targetValue, float customDuration)
    {
        _counterTween?.Kill();

        double startValue = _currentValue;

        _counterTween = DOTween.To(
                () => startValue,
                value =>
                {
                    startValue = value;
                    _currentValue = value;
                    UpdateText();
                },
                targetValue,
                customDuration)
            .SetEase(ease)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                _currentValue = targetValue;
                UpdateText();
            });
    }

    public void SetValueImmediate(double value)
    {
        _counterTween?.Kill();

        _currentValue = value;
        UpdateText();
    }

    public void SetPrefix(string value)
    {
        prefix = value;
        UpdateText();
    }

    public void SetSuffix(string value)
    {
        suffix = value;
        UpdateText();
    }

    private void UpdateText()
    {
        string number = useThousandsSeparator
            ? Mathf.RoundToInt((float)_currentValue).ToString("N0")
            : Mathf.RoundToInt((float)_currentValue).ToString();

        valueText.text = $"{prefix}{number}{suffix}";
    }

    private void OnDestroy()
    {
        _counterTween?.Kill();
    }
}