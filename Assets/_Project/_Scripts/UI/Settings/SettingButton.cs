using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class SettingButton : MonoBehaviour
{
    public Button settingBtn;
    private bool isAnimRunning;

    [SerializeField] private Ease easeType;

    [SerializeField] private TMP_Text onText;
    [SerializeField] private TMP_Text offText;
    [SerializeField] private Color offTextColor;
    [SerializeField] private Color onTextColor;
    
    
    [SerializeField] private Color offColor;
    [SerializeField] private Color onColor;

    [SerializeField] private RectTransform iconMove;
    [SerializeField] private float offset = 70f;
    [SerializeField] private float duration = 0.5f;

    public bool IsAnimRunning
    {
        get => isAnimRunning;
        set => isAnimRunning = value;
    }

    private void Start()
    {
        IsAnimRunning = false;
    }

    public void AddEventOnClick(UnityAction action)
    {
        settingBtn.onClick.RemoveListener(action);
        settingBtn.onClick.AddListener(action);
    }

    public void SetState(bool isOn)
    {
        StopTween();
        IsAnimRunning = false;

        if (isOn)
        {
            settingBtn.image.color = onColor;
            iconMove.anchoredPosition = new Vector2(offset, 0);
            onText.color = onTextColor;
            offText.color = new Color(1, 1, 1, 0);
        }
        else
        {
            settingBtn.image.color = offColor;
            iconMove.anchoredPosition = new Vector2(-offset, 0);
            offText.color = offTextColor;
            onText.color = new Color(1, 1, 1, 0);
        }
    }

    public void TurnOn()
    {
        if (!IsAnimRunning)
        {
            IsAnimRunning = true;
            onText.DOColor(onTextColor, duration);
            offText.color = new Color(1, 1, 1, 0);
            settingBtn.image.DOColor(onColor, duration).SetUpdate(true);
            iconMove.DOAnchorPosX(offset, duration).SetEase(easeType).OnComplete(() => { IsAnimRunning = false; })
                .SetUpdate(true);
        }
    }

    public void TurnOff()
    {
        if (!IsAnimRunning)
        {
            IsAnimRunning = true;
            offText.DOColor(offTextColor, duration);
            onText.color = new Color(1, 1, 1, 0);
            settingBtn.image.DOColor(offColor, duration).SetUpdate(true);
            iconMove.DOAnchorPosX(-offset, duration).SetEase(easeType).OnComplete(() => { IsAnimRunning = false; })
                .SetUpdate(true);
        }
    }

    public void StopTween()
    {
        iconMove?.DOKill();
        settingBtn?.image?.DOKill();
        onText?.DOKill();
        offText?.DOKill();
    }

    private void OnDisable()
    {
        StopTween();
        IsAnimRunning = false;
    }
}
