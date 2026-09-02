using System.Collections;
using Meowdoku.Runtime;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class SplashController : MonoBehaviour
{
    [Header("Loading UI")]
    [SerializeField] private SliderAnimation _loadingSlider;
    [SerializeField] private TMP_Text _loadingText;
    [SerializeField] private string _loadingLabel = "LOADING...";

    [Header("Timing")]
    [SerializeField, Min(0f)] private float _minimumDisplaySeconds = 2f;
    [SerializeField, Min(0f)] private float _completionHoldSeconds = 0.2f;

    private IEnumerator Start()
    {
        Application.targetFrameRate = 60;
        SetProgress(0f);

        AsyncOperation operation = SceneManager.LoadSceneAsync(
            SceneNames.Home,
            LoadSceneMode.Single);

        if (operation == null)
        {
            Debug.LogError($"Cannot load scene: {SceneNames.Home}");
            yield break;
        }

        operation.allowSceneActivation = false;

        float elapsed = 0f;
        while (operation.progress < 0.9f || elapsed < _minimumDisplaySeconds)
        {
            elapsed += Time.unscaledDeltaTime;

            float sceneProgress = Mathf.Clamp01(operation.progress / 0.9f);
            float timeProgress = _minimumDisplaySeconds <= 0f
                ? 1f
                : Mathf.Clamp01(elapsed / _minimumDisplaySeconds);

            SetProgress(Mathf.Min(sceneProgress, timeProgress));
            yield return null;
        }

        SetProgress(1f);

        if (_completionHoldSeconds > 0f)
            yield return new WaitForSecondsRealtime(_completionHoldSeconds);

        operation.allowSceneActivation = true;
    }

    private void SetProgress(float progress)
    {
        progress = Mathf.Clamp01(progress);
        _loadingSlider?.SetValue(progress, false);

        if (_loadingText != null)
            _loadingText.text = $"{_loadingLabel} {Mathf.RoundToInt(progress * 100f)}%";
    }
}
