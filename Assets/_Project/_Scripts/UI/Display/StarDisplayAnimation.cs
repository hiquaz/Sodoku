using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;

public class StarDisplayAnimation : MonoBehaviour
{
    [SerializeField] private RectTransform[] _stars;

    [Header("Animation")]
    [SerializeField] private float _startScale = 0.5f;
    [SerializeField] private float _duration = 0.25f;
    [SerializeField] private float _delayBetweenStars = 0.1f;
    [SerializeField] private Ease _ease = Ease.OutBack;

    [Header("FX")]
    [SerializeField] private ParticleSystem[] _starFx;

    private Sequence _sequence;

    [Button]
    public void Play(int starCount)
    {
        Kill();

        starCount = Mathf.Clamp(starCount, 0, _stars.Length);

        _sequence = DOTween.Sequence();

        for (int i = 0; i < starCount; i++)
        {
            RectTransform star = _stars[i];
            star.localScale = Vector3.one * _startScale;

            int index = i;

            _sequence.Insert(
                i * _delayBetweenStars,
                star.DOScale(1f, _duration).SetEase(_ease)
            );

            if (_starFx != null && index < _starFx.Length && _starFx[index] != null)
            {
                _sequence.InsertCallback(
                    i * _delayBetweenStars,
                    () => _starFx[index].Play()
                );
            }
        }

        _sequence.SetUpdate(true);
    }

    public void PlayStar(int index)
    {
        if (index < 0 || index >= _stars.Length) return;

        RectTransform star = _stars[index];

        star.DOKill();
        star.localScale = Vector3.one * _startScale;

        star.DOScale(1f, _duration)
            .SetEase(_ease)
            .SetUpdate(true);

        if (_starFx != null && index < _starFx.Length)
            _starFx[index]?.Play();
    }

    private void Kill()
    {
        _sequence?.Kill();

        foreach (RectTransform star in _stars)
            star?.DOKill();
    }

    private void OnDestroy()
    {
        Kill();
    }
}