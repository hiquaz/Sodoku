using System;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;

public class Popup : MonoBehaviour
{
    public Action OnOpenPopup;
    public Action OnClosePopup;

    [SerializeField] protected CanvasGroup canvas;
    [SerializeField] protected RectTransform popup;

    [Header("Animation")]
    [SerializeField] private float openDuration = 0.28f;
    [SerializeField] private float closeDuration = 0.18f;
    [SerializeField] private float startScale = 0.85f;
    [SerializeField] private float startOffsetY = -30f;
    [SerializeField] private Ease openEase = Ease.OutBack;
    [SerializeField] private Ease closeEase = Ease.InQuad;

    public bool IsOpening { get; private set; }
    public bool IsProcessing { get; private set; }

    private Sequence _animation;
    private Vector2 _defaultPosition;

    protected virtual void Awake()
    {
        _defaultPosition = popup.anchoredPosition;
    }

    [Button]
    public virtual void OpenPopup()
    {
        if (IsProcessing || IsOpening) return;

        KillAnimation();

        IsOpening = true;
        IsProcessing = true;

        canvas.gameObject.SetActive(true);
        popup.gameObject.SetActive(true);

        canvas.alpha = 0f;
        canvas.blocksRaycasts = false;

        popup.localScale = Vector3.one * startScale;
        popup.anchoredPosition = _defaultPosition + Vector2.up * startOffsetY;

        _animation = DOTween.Sequence()
            .SetUpdate(true)
            .Join(canvas.DOFade(1f, openDuration * 0.7f))
            .Join(popup.DOScale(1f, openDuration).SetEase(openEase))
            .Join(popup.DOAnchorPos(_defaultPosition, openDuration).SetEase(Ease.OutCubic))
            .OnComplete(() =>
            {
                IsProcessing = false;
                canvas.blocksRaycasts = true;
            });

        OnOpenPopup?.Invoke();
    }
    [Button]
    public virtual void ClosePopup()
    {
        if (IsProcessing || !IsOpening) return;

        KillAnimation();

        IsProcessing = true;
        canvas.blocksRaycasts = false;

        _animation = DOTween.Sequence()
            .SetUpdate(true)
            .Join(canvas.DOFade(0f, closeDuration))
            .Join(popup.DOScale(0.9f, closeDuration).SetEase(closeEase))
            .Join(popup.DOAnchorPos(_defaultPosition + Vector2.up * startOffsetY * 0.5f, closeDuration))
            .OnComplete(() =>
            {
                canvas.gameObject.SetActive(false);

                IsOpening = false;
                IsProcessing = false;

                ResetTransform();
            });

        OnClosePopup?.Invoke();
    }

    public virtual void SetDefault()
    {
        KillAnimation();

        canvas.alpha = 0f;
        canvas.blocksRaycasts = false;
        canvas.gameObject.SetActive(false);

        IsOpening = false;
        IsProcessing = false;

        ResetTransform();
    }

    private void ResetTransform()
    {
        popup.localScale = Vector3.one;
        popup.anchoredPosition = _defaultPosition;
    }

    private void KillAnimation()
    {
        _animation?.Kill();
        _animation = null;

        canvas.DOKill();
        popup.DOKill();
    }

    protected virtual void OnDestroy()
    {
        KillAnimation();
    }

    protected virtual void Reset()
    {
        canvas = GetComponentInChildren<CanvasGroup>();

        RectTransform[] rects = GetComponentsInChildren<RectTransform>(true);

        foreach (RectTransform rect in rects)
        {
            if (rect.name != "Popup") continue;

            popup = rect;
            break;
        }
    }

    public virtual void OnFocus()
    {
    }
}