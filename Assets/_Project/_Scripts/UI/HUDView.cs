using Meowdoku.Application;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class HUDView : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text comboText;
    [SerializeField] private TMP_Text starsText;
    [SerializeField] private TMP_Text mistakesText;
    [SerializeField] private TMP_Text catsText;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private Slider comboTimerSlider;
    [SerializeField] private Image comboTimerFill;
    [SerializeField] private Slider starProgressSlider;
    [SerializeField] private TMP_Text starThresholdText;

    private void Awake()
    {
        AutoWireMissingReferences();
    }

    public void Refresh(GameplayScoreState state)
    {
        if (state == null)
            return;

        SetText(scoreText, state.Score.ToString());
        SetText(comboText, $"x{state.Combo}");
        SetText(starsText, state.Stars.ToString());
        SetText(mistakesText, $"{state.Mistakes}/3");
        SetText(catsText, $"{state.CatsFound}/{state.TotalCats}");
        SetText(timeText, FormatTime(state.ElapsedSeconds));
        if (comboTimerSlider != null)
            comboTimerSlider.value = state.ComboNormalized;
        if (comboTimerFill != null)
            comboTimerFill.fillAmount = state.ComboNormalized;
        if (starProgressSlider != null)
            starProgressSlider.value = state.StarProgressNormalized;
        SetText(starThresholdText,
            $"1 STAR {state.OneStarScore}   2 STARS {state.TwoStarScore}   3 STARS {state.ThreeStarScore}");
    }

    private static void SetText(TMP_Text text, string value)
    {
        if (text != null)
            text.text = value;
    }

    private void AutoWireMissingReferences()
    {
        scoreText = scoreText ?? FindText("ScoreText");
        comboText = comboText ?? FindText("ComboText");
        starsText = starsText ?? FindText("StarsText");
        mistakesText = mistakesText ?? FindText("AmountText");
        catsText = catsText ?? FindText("Text_Cats");
        timeText = timeText ?? FindText("GameplayTimeText");
        comboTimerSlider = comboTimerSlider ?? FindComponentByName<Slider>("ComboTimerSlider");
        comboTimerFill = comboTimerFill ?? FindComponentByName<Image>("ComboTimerFill");
        starProgressSlider = starProgressSlider ?? FindComponentByName<Slider>("Slider03_Orange");
        starThresholdText = starThresholdText ?? FindText("StarThresholdText");
    }

    private T FindComponentByName<T>(string objectName) where T : Component
    {
        var components = FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (var i = 0; i < components.Length; i++)
            if (components[i].name == objectName)
                return components[i];
        return null;
    }

    private static string FormatTime(float seconds)
    {
        var total = Mathf.Max(0, Mathf.FloorToInt(seconds));
        return $"{total / 60:00}:{total % 60:00}";
    }

    private TMP_Text FindText(string objectName)
    {
        var texts = GetComponentsInChildren<TMP_Text>(true);
        for (var i = 0; i < texts.Length; i++)
        {
            if (texts[i].name == objectName)
                return texts[i];
        }

        var allTexts = FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (var i = 0; i < allTexts.Length; i++)
        {
            if (allTexts[i].name == objectName)
                return allTexts[i];
        }

        return null;
    }
}
