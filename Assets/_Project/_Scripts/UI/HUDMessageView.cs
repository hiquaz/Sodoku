using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public sealed class ComboFeedbackEntry
{
    public string id;
    [Min(1)] public int minCombo = 1;
    public Sprite sprite;
    public AudioClip voice;
}

public sealed class HUDMessageView : MonoBehaviour
{
    [SerializeField] private Image feedbackImage;
    [SerializeField] private CanvasGroup feedbackGroup;
    [SerializeField] private List<ComboFeedbackEntry> comboFeedback = new List<ComboFeedbackEntry>();
    [SerializeField] private Sprite wrongSprite;
    [SerializeField, Min(0f)] private float enterDuration = 0.22f;
    [SerializeField, Min(0f)] private float holdDuration = 0.72f;
    [SerializeField, Min(0f)] private float exitDuration = 0.25f;
    [SerializeField] private float riseDistance = 45f;

    private Coroutine animationRoutine;
    private Vector2 restingPosition;

    private void Awake()
    {
        if (feedbackImage != null)
            restingPosition = feedbackImage.rectTransform.anchoredPosition;
        ClearMessage();
    }

    public void ShowCorrect(int combo)
    {
        var entry = SelectFeedback(Mathf.Max(1, combo));
        if (entry != null) Show(entry.sprite, entry.voice);
    }

    public void ShowWrong() => Show(wrongSprite, null);

    public void ShowMessage(string message)
    {
        if (string.Equals(message, "Correct", StringComparison.OrdinalIgnoreCase)) ShowCorrect(1);
        else if (string.Equals(message, "Chon sai", StringComparison.OrdinalIgnoreCase)) ShowWrong();
        else Debug.Log(message);
    }

    private ComboFeedbackEntry SelectFeedback(int combo)
    {
        var bestTier = 0;
        for (var i = 0; i < comboFeedback.Count; i++)
            if (comboFeedback[i] != null && comboFeedback[i].minCombo <= combo)
                bestTier = Mathf.Max(bestTier, comboFeedback[i].minCombo);

        var candidates = new List<ComboFeedbackEntry>();
        for (var i = 0; i < comboFeedback.Count; i++)
            if (comboFeedback[i] != null && comboFeedback[i].minCombo == bestTier && comboFeedback[i].sprite != null)
                candidates.Add(comboFeedback[i]);
        return candidates.Count == 0 ? null : candidates[UnityEngine.Random.Range(0, candidates.Count)];
    }

    private void Show(Sprite sprite, AudioClip voice)
    {
        if (feedbackImage == null || feedbackGroup == null || sprite == null) return;
        if (animationRoutine != null) StopCoroutine(animationRoutine);
        feedbackImage.sprite = sprite;
        feedbackImage.preserveAspect = true;
        feedbackImage.gameObject.SetActive(true);
        if (voice != null) SoundManager.Instance?.PlayVoice(voice);
        animationRoutine = StartCoroutine(AnimateFeedback());
    }

    private IEnumerator AnimateFeedback()
    {
        var rect = feedbackImage.rectTransform;
        feedbackGroup.alpha = 0f;
        rect.localScale = Vector3.one * 0.55f;
        rect.anchoredPosition = restingPosition - Vector2.up * riseDistance;
        yield return Animate(enterDuration, t =>
        {
            var eased = 1f - Mathf.Pow(1f - t, 3f);
            feedbackGroup.alpha = eased;
            rect.localScale = Vector3.LerpUnclamped(Vector3.one * 0.55f, Vector3.one * 1.08f, eased);
            rect.anchoredPosition = Vector2.LerpUnclamped(restingPosition - Vector2.up * riseDistance, restingPosition, eased);
        });
        yield return Animate(0.1f, t => rect.localScale = Vector3.LerpUnclamped(Vector3.one * 1.08f, Vector3.one, t));
        yield return new WaitForSecondsRealtime(holdDuration);
        yield return Animate(exitDuration, t =>
        {
            feedbackGroup.alpha = 1f - t;
            rect.localScale = Vector3.LerpUnclamped(Vector3.one, Vector3.one * 1.12f, t);
            rect.anchoredPosition = Vector2.LerpUnclamped(restingPosition, restingPosition + Vector2.up * riseDistance, t);
        });
        ClearMessage();
    }

    private static IEnumerator Animate(float duration, Action<float> update)
    {
        if (duration <= 0f) { update(1f); yield break; }
        var elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            update(Mathf.Clamp01(elapsed / duration));
            yield return null;
        }
    }

    private void ClearMessage()
    {
        animationRoutine = null;
        if (feedbackImage != null) feedbackImage.gameObject.SetActive(false);
        if (feedbackGroup != null) feedbackGroup.alpha = 0f;
    }
}
