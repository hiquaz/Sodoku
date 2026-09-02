using Coffee.UIExtensions;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;

public class StarDisplay : MonoBehaviour
{
    [System.Serializable]
    public struct Star
    {
        public GameObject starHolder;
        public GameObject star;
        public UIParticle gainFx;
        public UIParticle loseFx;
    }

    [SerializeField] private Star[] _stars;

    [Header("Animation")]
    [SerializeField] private float _startScale = 0.5f;
    [SerializeField] private float _duration = 0.25f;
    [SerializeField] private float _delayBetweenStars = 0.1f;
    [SerializeField] private Ease _gainEase = Ease.OutBack;
    [SerializeField] private Ease _loseEase = Ease.InBack;

    private int _activeStar;
    private int _currentStar;
    private Sequence _sequence;

    private void Awake()
    {
        _activeStar = _stars.Length;
        _currentStar = GetVisibleStarCount();
    }

    public void SetMaxStars(int maxStars)
    {
        _activeStar = Mathf.Clamp(maxStars, 0, _stars.Length);
        _currentStar = Mathf.Min(_currentStar, _activeStar);

        for (int i = 0; i < _stars.Length; i++)
        {
            _stars[i].starHolder.SetActive(i < _activeStar);
            SetStarVisual(i, i < _currentStar);
        }
    }

    public void SetStar(int star, bool animated = false)
    {
        int starCount = Mathf.Clamp(star, 0, _activeStar);
        KillAnimation();
        ApplyVisualState(_currentStar);

        if (!animated || starCount == _currentStar)
        {
            _currentStar = starCount;
            ApplyVisualState(_currentStar);
            return;
        }

        int previousStar = _currentStar;
        _currentStar = starCount;
        _sequence = DOTween.Sequence().SetUpdate(true);

        if (starCount > previousStar)
        {
            for (int i = previousStar; i < starCount; i++)
                AnimateGain(i, (i - previousStar) * _delayBetweenStars);
        }
        else
        {
            for (int i = previousStar - 1; i >= starCount; i--)
                AnimateLose(i, (previousStar - 1 - i) * _delayBetweenStars);
        }
    }

    public void SetDefaultStar(int star)
    {
        KillAnimation();
        _currentStar = Mathf.Clamp(star, 0, _activeStar);
        ApplyVisualState(_currentStar);
    }

    public bool TryGetStarWorldPosition(int index, out Vector3 position)
    {
        if (index >= 0 && index < _stars.Length && _stars[index].starHolder != null)
        {
            position = _stars[index].starHolder.transform.position;
            return true;
        }

        position = default;
        return false;
    }

    [Button]
    public void Test(int star) => SetStar(star, true);

    private void AnimateGain(int index, float delay)
    {
        RectTransform target = GetStarTransform(index);
        if (target == null) return;

        _stars[index].star.SetActive(true);
        target.localScale = Vector3.one * _startScale;
        _sequence.InsertCallback(delay, () =>
        {
            PlayFx(_stars[index].gainFx);
            SoundManager.Instance?.Play(SoundId.StarGain);
        });
        _sequence.Insert(delay, target.DOScale(1f, _duration).SetEase(_gainEase));
    }

    private void AnimateLose(int index, float delay)
    {
        RectTransform target = GetStarTransform(index);
        if (target == null) return;

        _stars[index].star.SetActive(true);
        target.localScale = Vector3.one;
        _sequence.InsertCallback(delay, () => PlayFx(_stars[index].loseFx));
        _sequence.Insert(delay, target.DOScale(_startScale, _duration).SetEase(_loseEase));
        _sequence.InsertCallback(delay + _duration, () =>
        {
            if (index >= _currentStar) _stars[index].star.SetActive(false);
            target.localScale = Vector3.one;
        });
    }

    private void ApplyVisualState(int starCount)
    {
        for (int i = 0; i < _stars.Length; i++)
            SetStarVisual(i, i < starCount && i < _activeStar);
    }

    private void SetStarVisual(int index, bool visible)
    {
        if (_stars[index].star == null) return;

        _stars[index].star.SetActive(visible);
        RectTransform target = GetStarTransform(index);
        if (target != null) target.localScale = Vector3.one;
    }

    private RectTransform GetStarTransform(int index)
    {
        return _stars[index].star != null ? _stars[index].star.transform as RectTransform : null;
    }

    private int GetVisibleStarCount()
    {
        int count = 0;
        while (count < _stars.Length && _stars[count].star != null && _stars[count].star.activeSelf) count++;
        return count;
    }

    private static void PlayFx(UIParticle fx)
    {
        if (fx == null) return;

        fx.Stop();
        fx.Play();
    }

    private void KillAnimation()
    {
        _sequence?.Kill();
        _sequence = null;
        foreach (Star star in _stars) star.star?.transform.DOKill();
    }

    private void OnDestroy() => KillAnimation();
}
