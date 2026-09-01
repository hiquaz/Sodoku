using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoadingScreenView : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [SerializeField]
    private Slider _progressSlider;

    [SerializeField]
    private TMP_Text _progressText;

    [Header("Animation")]
    [SerializeField, Min(0f)]
    private float _fadeDuration = 0.2f;

    private void Awake()
    {
        if (_canvasGroup == null)
            _canvasGroup = GetComponent<CanvasGroup>();
    }

    public async UniTask Show(CancellationToken token)
    {
        SetVisualActive(true);
        SetProgress(0f);

        if (_canvasGroup == null)
            return;

        _canvasGroup.blocksRaycasts = true;
        _canvasGroup.interactable = true;

        await Fade(
            _canvasGroup.alpha,
            1f,
            token);
    }

    public async UniTask Hide(CancellationToken token)
    {
        if (_canvasGroup != null)
        {
            await Fade(
                _canvasGroup.alpha,
                0f,
                token);

            _canvasGroup.blocksRaycasts = false;
            _canvasGroup.interactable = false;
        }

        SetVisualActive(false);
    }

    public void HideInstant()
    {
        if (_canvasGroup != null)
        {
            _canvasGroup.alpha = 0f;
            _canvasGroup.blocksRaycasts = false;
            _canvasGroup.interactable = false;
        }

        SetVisualActive(false);
    }

    public void SetProgress(float progress)
    {
        progress = Mathf.Clamp01(progress);

        if (_progressSlider != null)
            _progressSlider.normalizedValue = progress;

        if (_progressText != null)
            _progressText.text =
                $"{Mathf.RoundToInt(progress * 100f)}%";
    }

    private async UniTask Fade(
        float from,
        float to,
        CancellationToken token)
    {
        if (_fadeDuration <= 0f)
        {
            _canvasGroup.alpha = to;
            return;
        }

        float elapsed = 0f;

        while (elapsed < _fadeDuration)
        {
            token.ThrowIfCancellationRequested();

            elapsed += Time.unscaledDeltaTime;

            float normalizedTime =
                Mathf.Clamp01(elapsed / _fadeDuration);

            _canvasGroup.alpha =
                Mathf.Lerp(from, to, normalizedTime);

            await UniTask.Yield(
                PlayerLoopTiming.Update,
                token);
        }

        _canvasGroup.alpha = to;
    }

    private void SetVisualActive(bool active)
    {
        GameObject visualRoot = _canvasGroup != null
            ? _canvasGroup.gameObject
            : gameObject;

        // SceneLoader có thể nằm cùng GameObject với view, vì vậy chỉ tắt phần visual.
        visualRoot.SetActive(active);
    }
}
