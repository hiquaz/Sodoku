using System;
using System.Collections;
using Meowdoku.Domain;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CellView : MonoBehaviour, ICellView, IPointerClickHandler, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler, IPointerUpHandler
{
    [Header("Visual")]
    [SerializeField] private Image background;
    [SerializeField] private Image catIcon;
    [SerializeField] private Image crossIcon;
    [SerializeField] private Sprite[] capybaraSprites;

    [Header("Desktop Hover")]
    [SerializeField] private Image hoverOverlay;
    [SerializeField, Range(0f, 1f)] private float hoverAlpha = 0.1f;
    [SerializeField, Min(0f)] private float hoverDuration = 0.1f;

    [Header("Optional")]
    [SerializeField] private TMP_Text debugText;

    [Header("Feedback")]
    [SerializeField] private float pressScale = 0.94f;
    [SerializeField] private float tapPopScale = 1.08f;
    [SerializeField] private float catPopScale = 1.18f;
    [SerializeField] private float feedbackDuration = 0.12f;
    [SerializeField] private float wrongShakeDistance = 10f;
    [SerializeField] private Color wrongFlashColor = new Color(1f, 0.32f, 0.32f);

    private RectTransform rectTransform;
    private Vector3 baseScale;
    private Vector2 baseAnchoredPosition;
    private Color baseBackgroundColor = Color.white;
    private Coroutine scaleRoutine;
    private Transform scaleRoutineTarget;
    private Coroutine wrongRoutine;
    private Coroutine hoverRoutine;
    private bool pointerInside;
    private bool mouseHoverEligible;
    private bool pointerPressed;

    public CellIndex Index { get; private set; }

    public event Action<CellIndex> Clicked;
    public event Action<CellIndex> PointerDown;
    public event Action<CellIndex> PointerEntered;
    public event Action<CellIndex> PointerUp;

    public void Initialize(CellIndex index)
        => Initialize(index, Color.white);

    public void Initialize(CellIndex index, Color backgroundColor)
    {
        Index = index;
        rectTransform = transform as RectTransform;
        baseScale = transform.localScale;
        baseBackgroundColor = backgroundColor;

        if (rectTransform != null)
            baseAnchoredPosition = rectTransform.anchoredPosition;

        if (background != null)
            background.color = backgroundColor;

        SelectCapybaraSprite();

        SetHoverAlphaImmediate(0f);

        if (debugText != null)
            debugText.text = $"{index.X},{index.Y}";

        Refresh(CellState.Empty);
    }

    public void Refresh(CellState state)
    {
        if (catIcon != null)
            catIcon.gameObject.SetActive(state == CellState.Cat);

        if (crossIcon != null)
            crossIcon.gameObject.SetActive(state == CellState.Cross);
    }

    public void PlayTapFeedback(CellState state)
    {
        var target = state == CellState.Cat ? catIcon : crossIcon;
        PlayScaleFeedback(target != null && target.gameObject.activeSelf ? target.transform : transform, tapPopScale);
    }

    public void PlayCatFeedback()
    {
        PlayScaleFeedback(catIcon != null ? catIcon.transform : transform, catPopScale);
    }

    private void SelectCapybaraSprite()
    {
        if (catIcon == null || capybaraSprites == null || capybaraSprites.Length == 0)
            return;

        var start = UnityEngine.Random.Range(0, capybaraSprites.Length);
        for (var offset = 0; offset < capybaraSprites.Length; offset++)
        {
            var sprite = capybaraSprites[(start + offset) % capybaraSprites.Length];
            if (sprite == null)
                continue;
            catIcon.sprite = sprite;
            catIcon.preserveAspect = true;
            return;
        }
    }

    public void PlayWrongFeedback()
    {
        if (wrongRoutine != null)
        {
            StopCoroutine(wrongRoutine);
            if (rectTransform != null)
                rectTransform.anchoredPosition = baseAnchoredPosition;
            if (background != null)
                background.color = baseBackgroundColor;
        }

        if (rectTransform != null)
            baseAnchoredPosition = rectTransform.anchoredPosition;

        wrongRoutine = StartCoroutine(WrongFeedbackRoutine());
    }

    private void OnClicked()
    {
        Clicked?.Invoke(Index);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.dragging)
            return;

        OnClicked();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        pointerPressed = true;
        FadeHover(0f);
        PlayScaleFeedback(transform, pressScale);
        PointerDown?.Invoke(Index);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        pointerInside = true;
        mouseHoverEligible = CanPlayMouseHover();
        if (mouseHoverEligible && !pointerPressed && !eventData.dragging)
            FadeHover(hoverAlpha);

        PointerEntered?.Invoke(Index);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        pointerInside = false;
        mouseHoverEligible = false;
        FadeHover(0f);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        pointerPressed = false;
        FadeHover(pointerInside && mouseHoverEligible ? hoverAlpha : 0f);
        PointerUp?.Invoke(Index);
    }

    private void OnDisable()
    {
        pointerInside = false;
        mouseHoverEligible = false;
        pointerPressed = false;

        if (hoverRoutine != null)
        {
            StopCoroutine(hoverRoutine);
            hoverRoutine = null;
        }

        SetHoverAlphaImmediate(0f);
    }

    private static bool CanPlayMouseHover()
    {
        return SystemInfo.deviceType == DeviceType.Desktop
               || Application.platform == RuntimePlatform.WebGLPlayer;
    }

    private void FadeHover(float targetAlpha)
    {
        if (hoverOverlay == null)
            return;

        if (hoverRoutine != null)
            StopCoroutine(hoverRoutine);

        hoverRoutine = StartCoroutine(HoverFadeRoutine(targetAlpha));
    }

    private IEnumerator HoverFadeRoutine(float targetAlpha)
    {
        var color = hoverOverlay.color;
        var startAlpha = color.a;
        var elapsed = 0f;

        while (elapsed < hoverDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            color.a = Mathf.Lerp(startAlpha, targetAlpha, Mathf.Clamp01(elapsed / hoverDuration));
            hoverOverlay.color = color;
            yield return null;
        }

        color.a = targetAlpha;
        hoverOverlay.color = color;
        hoverRoutine = null;
    }

    private void SetHoverAlphaImmediate(float alpha)
    {
        if (hoverOverlay == null)
            return;

        var color = hoverOverlay.color;
        color.a = alpha;
        hoverOverlay.color = color;
    }

    private void PlayScaleFeedback(Transform target, float peakScale)
    {
        if (target == null)
            return;
        if (scaleRoutine != null)
        {
            StopCoroutine(scaleRoutine);
            ResetScaleTarget(scaleRoutineTarget);
        }

        scaleRoutineTarget = target;
        scaleRoutine = StartCoroutine(ScaleRoutine(target, peakScale));
    }

    private IEnumerator ScaleRoutine(Transform target, float peakScale)
    {
        var startScale = target.localScale;
        var targetBaseScale = target == transform ? baseScale : Vector3.one;
        var peak = targetBaseScale * peakScale;
        var halfDuration = feedbackDuration * 0.5f;

        yield return ScaleBetween(target, startScale, peak, halfDuration);
        yield return ScaleBetween(target, peak, targetBaseScale, halfDuration);

        target.localScale = targetBaseScale;
        scaleRoutine = null;
        scaleRoutineTarget = null;
    }

    private void ResetScaleTarget(Transform target)
    {
        if (target == null)
            return;

        target.localScale = target == transform ? baseScale : Vector3.one;
    }

    private static IEnumerator ScaleBetween(Transform target, Vector3 from, Vector3 to, float duration)
    {
        if (duration <= 0f)
        {
            target.localScale = to;
            yield break;
        }

        var elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            var t = Mathf.Clamp01(elapsed / duration);
            target.localScale = Vector3.LerpUnclamped(from, to, EaseOutBack(t));
            yield return null;
        }
    }

    private IEnumerator WrongFeedbackRoutine()
    {
        var originalColor = background != null ? background.color : baseBackgroundColor;
        var elapsed = 0f;
        var duration = feedbackDuration * 2.2f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            var t = Mathf.Clamp01(elapsed / duration);
            var shake = Mathf.Sin(t * Mathf.PI * 5f) * (1f - t) * wrongShakeDistance;

            if (rectTransform != null)
                rectTransform.anchoredPosition = baseAnchoredPosition + new Vector2(shake, 0f);

            if (background != null)
                background.color = Color.Lerp(wrongFlashColor, originalColor, t);

            yield return null;
        }

        if (rectTransform != null)
            rectTransform.anchoredPosition = baseAnchoredPosition;
        if (background != null)
            background.color = originalColor;

        wrongRoutine = null;
    }

    private static float EaseOutBack(float t)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        var x = t - 1f;
        return 1f + c3 * x * x * x + c1 * x * x;
    }
}
