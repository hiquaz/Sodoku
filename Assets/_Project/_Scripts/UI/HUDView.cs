using Meowdoku.Runtime;
using TMPro;
using UnityEngine;

public sealed class HUDView : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text comboText;
    [SerializeField] private TMP_Text starsText;
    [SerializeField] private TMP_Text mistakesText;
    [SerializeField] private TMP_Text catsText;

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
    }

    private static void SetText(TMP_Text text, string value)
    {
        if (text != null)
            text.text = value;
    }

    private void AutoWireMissingReferences()
    {
        scoreText = scoreText ?? FindText("Text_Score");
        comboText = comboText ?? FindText("Text_Combo_Value") ?? FindText("Text_Combo");
        starsText = starsText ?? FindText("Complete_Star") ?? FindText("Star");
        mistakesText = mistakesText ?? FindText("Text_Mistakes");
        catsText = catsText ?? FindText("Text_Cats");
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
