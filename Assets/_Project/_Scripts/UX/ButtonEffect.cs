using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(Button))]
public sealed class ButtonEffect : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerDownHandler,
    IPointerUpHandler,
    ISubmitHandler
{
    [Header("References")]
    [SerializeField] private Button button;
    [SerializeField] private RectTransform effectTarget;

    [Header("Click / Tap")]
    [SerializeField, Min(0f)] private float pressedScale = 0.9f;
    [SerializeField, Min(0f)] private float pressDuration = 0.08f;
    [SerializeField, Min(0f)] private float releaseDuration = 0.16f;
    [SerializeField] private Ease pressEase = Ease.OutQuad;
    [SerializeField] private Ease releaseEase = Ease.OutBack;

    [Header("Desktop Hover")]
    [SerializeField] private bool enableDesktopHover = true;
    [SerializeField, Min(0f)] private float hoverScale = 1.05f;
    [SerializeField, Min(0f)] private float hoverDuration = 0.14f;
    [SerializeField] private Ease hoverEase = Ease.OutQuad;

    private Vector3 _defaultScale = Vector3.one;
    private Tween _scaleTween;
    private bool _isPointerOver;
    private bool _isPointerDown;

    private bool CanInteract => button != null && button.IsActive() && button.IsInteractable();
    private bool CanHover => enableDesktopHover
                             && (SystemInfo.deviceType == DeviceType.Desktop
                                 || Application.platform == RuntimePlatform.WebGLPlayer);

    private void Reset()
    {
        button = GetComponent<Button>();
        effectTarget = transform as RectTransform;
    }

    private void Awake()
    {
        if (button == null)
            button = GetComponent<Button>();

        if (effectTarget == null)
            effectTarget = transform as RectTransform;

        button?.onClick.AddListener(PlayClickSound);

        // if (effectTarget != null)
        //     _defaultScale = effectTarget.localScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _isPointerOver = true;
        if (CanHover && CanInteract && !_isPointerDown)
        {
            AnimateTo(hoverScale, hoverDuration, hoverEase);
            SoundManager.Instance?.Play(SoundId.UiHover);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _isPointerOver = false;
        if (!_isPointerDown)
            AnimateTo(1f, hoverDuration, hoverEase);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left || !CanInteract)
            return;

        _isPointerDown = true;
        AnimateTo(pressedScale, pressDuration, pressEase);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left || !_isPointerDown)
            return;

        _isPointerDown = false;
        float targetScale = CanHover && _isPointerOver && CanInteract ? hoverScale : 1f;
        AnimateTo(targetScale, releaseDuration, releaseEase);
    }

    public void OnSubmit(BaseEventData eventData) => PlayClickEffect();

    /// <summary>Plays the click bounce for keyboard, controller, or scripted button clicks.</summary>
    public void PlayClickEffect()
    {
        if (!CanInteract || effectTarget == null)
            return;

        KillTween();
        effectTarget.localScale = _defaultScale * pressedScale;

        float targetScale = CanHover && _isPointerOver ? hoverScale : 1f;
        _scaleTween = effectTarget
            .DOScale(_defaultScale * targetScale, releaseDuration)
            .SetEase(releaseEase)
            .SetUpdate(true)
            .SetLink(gameObject)
            .OnKill(() => _scaleTween = null);
    }

    private void AnimateTo(float scaleMultiplier, float duration, Ease ease)
    {
        if (effectTarget == null)
            return;

        KillTween();
        _scaleTween = effectTarget
            .DOScale(_defaultScale * scaleMultiplier, duration)
            .SetEase(ease)
            .SetUpdate(true)
            .SetLink(gameObject)
            .OnKill(() => _scaleTween = null);
    }

    private void KillTween()
    {
        _scaleTween?.Kill();
        _scaleTween = null;
    }

    private void OnDisable()
    {
        KillTween();
        _isPointerOver = false;
        _isPointerDown = false;

        if (effectTarget != null)
            effectTarget.localScale = _defaultScale;
    }

    private static void PlayClickSound() => SoundManager.Instance?.Play(SoundId.UiClick);

    private void OnDestroy()
    {
        button?.onClick.RemoveListener(PlayClickSound);
        KillTween();
    }
}
