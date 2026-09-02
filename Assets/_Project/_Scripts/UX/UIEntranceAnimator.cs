using System;
using System.Collections.Generic;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

public class UIEntranceAnimator : MonoBehaviour
{
    public bool playOnEnable = true;

    [Flags]
    public enum AnimationType
    {
        Move = 1,
        Scale = 2,
        Fade = 4
    }

    public enum Direction
    {
        Left,
        Right,
        Top,
        Bottom
    }

    [Serializable]
    public class Entry
    {
        [FoldoutGroup("$Title")]
        [PropertyOrder(-10)]
        public RectTransform target;

        [FoldoutGroup("$Title")]
        public AnimationType animationType;

        [FoldoutGroup("$Title")]
        [ShowIf(nameof(UseMove))]
        public Direction direction;

        [FoldoutGroup("$Title")]
        [ShowIf(nameof(UseMove))]
        public float distance = 300;

        [FoldoutGroup("$Title")]
        public float duration = 0.4f;

        [FoldoutGroup("$Title")]
        public float delay;

        [FoldoutGroup("$Title")]
        public Ease ease = Ease.OutBack;

        [FoldoutGroup("$Title")]
        [ShowIf(nameof(UseScale))]
        public float startScale = .8f;

        [NonSerialized] public Vector2 cachedPosition;
        [NonSerialized] public Vector3 cachedScale;
        [NonSerialized] public CanvasGroup canvasGroup;
        [NonSerialized] public bool initialized;

        public bool UseMove => animationType.HasFlag(AnimationType.Move);
        public bool UseScale => animationType.HasFlag(AnimationType.Scale);
        public bool UseFade => animationType.HasFlag(AnimationType.Fade);

        string Title => target != null ? target.name : "New Entry";
    }

    [ListDrawerSettings(Expanded = true)]
    [SerializeField]
    private List<Entry> entries = new();

    public UnityEvent onPlay;

    private Sequence _sequence;

    private void Awake()
    {
        CacheEntries();
    }

    private void OnEnable()
    {
        if (playOnEnable)
            Play();
    }

    private void CacheEntries()
    {
        foreach (var entry in entries)
        {
            if (entry.target == null || entry.initialized)
                continue;

            if (entry.UseMove)
                entry.cachedPosition = entry.target.anchoredPosition;

            if (entry.UseScale)
                entry.cachedScale = entry.target.localScale;

            if (entry.UseFade)
            {
                entry.canvasGroup = entry.target.GetComponent<CanvasGroup>();

                if (entry.canvasGroup == null)
                    entry.canvasGroup = entry.target.gameObject.AddComponent<CanvasGroup>();
            }

            entry.initialized = true;
        }
    }

    public void Play()
    {
        CacheEntries();

        _sequence?.Kill();

        _sequence = DOTween.Sequence();

        foreach (var entry in entries)
        {
            if (entry.target == null)
                continue;

            entry.target.DOKill();

            if (entry.UseFade)
                entry.canvasGroup.DOKill();

            //------------------------------------------------
            // Move
            //------------------------------------------------

            if (entry.UseMove)
            {
                Vector2 startPos = entry.cachedPosition;

                switch (entry.direction)
                {
                    case Direction.Left:
                        startPos += Vector2.left * entry.distance;
                        break;

                    case Direction.Right:
                        startPos += Vector2.right * entry.distance;
                        break;

                    case Direction.Top:
                        startPos += Vector2.up * entry.distance;
                        break;

                    case Direction.Bottom:
                        startPos += Vector2.down * entry.distance;
                        break;
                }

                entry.target.anchoredPosition = startPos;

                _sequence.Insert(
                    entry.delay,
                    entry.target
                        .DOAnchorPos(entry.cachedPosition, entry.duration)
                        .SetEase(entry.ease));
            }

            //------------------------------------------------
            // Scale
            //------------------------------------------------

            if (entry.UseScale)
            {
                entry.target.localScale = Vector3.one * entry.startScale;

                _sequence.Insert(
                    entry.delay,
                    entry.target
                        .DOScale(entry.cachedScale, entry.duration)
                        .SetEase(entry.ease));
            }

            //------------------------------------------------
            // Fade
            //------------------------------------------------

            if (entry.UseFade)
            {
                entry.canvasGroup.alpha = 0f;

                _sequence.Insert(
                    entry.delay,
                    entry.canvasGroup
                        .DOFade(1f, entry.duration)
                        .SetEase(Ease.OutQuad));
            }
        }

        onPlay?.Invoke();
    }

    public void Stop()
    {
        _sequence?.Kill();
    }
}