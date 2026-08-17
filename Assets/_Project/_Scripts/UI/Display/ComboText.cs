using DG.Tweening;
using TMPro;
using UnityEngine;

public class ComboText : MonoBehaviour
{
    [SerializeField] private TMP_Text comboText;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private RectTransform content;

    [Header("Animation")]
    [SerializeField] private float showDuration = 0.15f;
    [SerializeField] private float hideDuration = 0.2f;
    [SerializeField] private float punchScale = 0.25f;
    [SerializeField] private float punchDuration = 0.2f;

    private int _combo;
    private Sequence _sequence;

    private void Awake()
    {
        SetDefault();
    }

    public void SetCombo(int combo)
    {
        _combo = Mathf.Max(0, combo);

        if (_combo <= 0)
        {
            Hide();
            return;
        }

        comboText.text = $"COMBO x{_combo}";
        PlayComboAnimation();
    }

    public void AddCombo(int amount = 1)
    {
        SetCombo(_combo + amount);
    }

    public void ResetCombo()
    {
        SetCombo(0);
    }

    private void PlayComboAnimation()
    {
        KillAnimation();

        gameObject.SetActive(true);
        canvasGroup.alpha = 1f;
        content.localScale = Vector3.one;

        _sequence = DOTween.Sequence()
            .SetUpdate(true)
            .Append(content.DOPunchScale(Vector3.one * punchScale, punchDuration, 6, 0.5f));
    }

    private void Hide()
    {
        KillAnimation();

        _sequence = DOTween.Sequence()
            .SetUpdate(true)
            .Append(canvasGroup.DOFade(0f, hideDuration))
            .OnComplete(() => gameObject.SetActive(false));
    }

    private void SetDefault()
    {
        _combo = 0;
        canvasGroup.alpha = 0f;
        content.localScale = Vector3.one;
        gameObject.SetActive(false);
    }

    private void KillAnimation()
    {
        _sequence?.Kill();
        content.DOKill();
        canvasGroup.DOKill();
    }

    private void OnDestroy()
    {
        KillAnimation();
    }
}