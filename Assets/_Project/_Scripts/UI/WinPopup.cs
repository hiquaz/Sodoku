using System;
using System.Collections.Generic;
using Meowdoku.Runtime;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Zenject;

public sealed partial class GameplayPopupView : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject settingPopup;
    [SerializeField] private GameObject completePopup;
    [SerializeField] private GameObject failPopup;

    [Header("Buttons")]
    [SerializeField] private Button openSettingButton;
    [SerializeField] private Button gameplayHomeButton;
    [SerializeField] private Button closeSettingButton;
    [SerializeField] private Button homeButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button nextButton;
    [SerializeField] private Button failRetryButton;
    [SerializeField] private Button[] extraCloseButtons;
    [SerializeField] private Button[] extraHomeButtons;
    [SerializeField] private Button[] extraRestartButtons;
    [SerializeField] private Button[] extraResumeButtons;

    [Header("Labels")]
    [SerializeField] private TMP_Text resultTitleText;
    [SerializeField] private TMP_Text resultScoreText;
    [SerializeField] private TMP_Text resultStarsText;

    public event Action SettingRequested;
    public event Action SettingClosed;
    public event Action HomeRequested;
    public event Action RestartRequested;
    public event Action ResumeRequested;
    public event Action NextLevelRequested;

    private void Awake()
    {
        AutoWireMissingReferences();
        HideAll();
    }

    private void OnEnable()
    {
        AddListeners();
    }

    private void OnDisable()
    {
        RemoveListeners();
    }

    public void ShowSettings()
    {
        SetActive(settingPopup, true);
    }

    public void HideSettings()
    {
        SetActive(settingPopup, false);
    }

    public void ShowComplete(int score, int stars)
    {
        SetActive(failPopup, false);
        SetActive(settingPopup, false);
        SetActive(completePopup, true);
        SetResultText("LEVEL COMPLETE", score, stars);
    }

    public void ShowFail(int score, int stars)
    {
        SetActive(completePopup, false);
        SetActive(settingPopup, false);
        SetActive(failPopup, true);
        SetResultText("LEVEL FAIL", score, stars);
    }

    public void HideAll()
    {
        SetActive(settingPopup, false);
        SetActive(completePopup, false);
        SetActive(failPopup, false);
    }

    private void SetResultText(string title, int score, int stars)
    {
        if (resultTitleText != null)
            resultTitleText.text = title;
        if (resultScoreText != null)
            resultScoreText.text = score.ToString();
        if (resultStarsText != null)
            resultStarsText.text = stars.ToString();
    }

    private void AutoWireMissingReferences()
    {
        if (settingPopup == null)
            settingPopup = FindChild("PopupSetting");
        if (completePopup == null)
            completePopup = FindChild("LevelCompleted") ?? FindChild("WinPopup") ?? FindChild("PopupComplete");
        if (failPopup == null)
            failPopup = FindChild("LevelFailed") ?? FindChild("FailPopup") ?? FindChild("PopupFail");

        openSettingButton = openSettingButton ?? FindButton("ButtonSetting");
        gameplayHomeButton = gameplayHomeButton ?? FindButton("ButtonHome");
        closeSettingButton = closeSettingButton ?? FindButtonIn(settingPopup, "Button_Close");
        homeButton = homeButton ?? FindButtonIn(completePopup, "Button_Home");
        restartButton = restartButton ?? FindButtonIn(completePopup, "Button_Restart");
        resumeButton = resumeButton ?? FindButtonIn(settingPopup, "Button_Resume");
        nextButton = nextButton ?? FindButtonIn(completePopup, "Button_Next")
            ?? FindButtonIn(completePopup, "Button_Resume");
        failRetryButton = failRetryButton ?? FindButtonIn(failPopup, "Button_Resume");
        extraCloseButtons = FindButtonsInPanels("Button_Close", closeSettingButton);
        extraHomeButtons = FindButtonsInPanels("Button_Home", homeButton);
        extraRestartButtons = FindButtonsInPanels("Button_Restart", restartButton);
        extraResumeButtons = FindButtonsInPanels("Button_Resume", resumeButton, nextButton, failRetryButton);

        resultTitleText = resultTitleText ?? FindTextIn(completePopup, "Text_Text");
        resultScoreText = resultScoreText ?? FindTextIn(completePopup, "Text_Value");
        resultStarsText = resultStarsText ?? FindTextIn(completePopup, "Text_Stars_Value");
    }

    private Button FindButton(string objectName)
    {
        var child = FindChild(objectName);
        return child != null ? child.GetComponent<Button>() : null;
    }

    private static Button FindButtonIn(GameObject root, string objectName)
    {
        if (root == null)
            return null;
        var buttons = root.GetComponentsInChildren<Button>(true);
        for (var i = 0; i < buttons.Length; i++)
            if (buttons[i].name == objectName)
                return buttons[i];
        return null;
    }

    private static TMP_Text FindTextIn(GameObject root, string objectName)
    {
        if (root == null)
            return null;
        var texts = root.GetComponentsInChildren<TMP_Text>(true);
        for (var i = 0; i < texts.Length; i++)
            if (texts[i].name == objectName)
                return texts[i];
        return null;
    }

    private Button[] FindButtons(string objectName, Button primary)
        => FindButtons(objectName, primary, null, null);

    private Button[] FindButtons(string objectName, Button primary, Button secondary, Button tertiary)
    {
        var buttons = new List<Button>();
        var transforms = GetComponentsInChildren<Transform>(true);
        for (var i = 0; i < transforms.Length; i++)
        {
            if (transforms[i].name != objectName)
                continue;

            var button = transforms[i].GetComponent<Button>();
            if (button != null && button != primary && button != secondary && button != tertiary)
                buttons.Add(button);
        }

        return buttons.ToArray();
    }

    private Button[] FindButtonsInPanels(
        string objectName,
        Button primary,
        Button secondary = null,
        Button tertiary = null)
    {
        var buttons = new List<Button>();
        AddButtonsFrom(settingPopup, objectName, buttons, primary, secondary, tertiary);
        AddButtonsFrom(completePopup, objectName, buttons, primary, secondary, tertiary);
        AddButtonsFrom(failPopup, objectName, buttons, primary, secondary, tertiary);
        return buttons.ToArray();
    }

    private static void AddButtonsFrom(
        GameObject root,
        string objectName,
        List<Button> buttons,
        Button primary,
        Button secondary,
        Button tertiary)
    {
        if (root == null)
            return;
        var found = root.GetComponentsInChildren<Button>(true);
        for (var i = 0; i < found.Length; i++)
            if (found[i].name == objectName
                && found[i] != primary
                && found[i] != secondary
                && found[i] != tertiary
                && !buttons.Contains(found[i]))
                buttons.Add(found[i]);
    }

    private GameObject FindChild(string objectName)
    {
        var transforms = GetComponentsInChildren<Transform>(true);
        for (var i = 0; i < transforms.Length; i++)
        {
            if (transforms[i].name == objectName)
                return transforms[i].gameObject;
        }

        return GameObject.Find(objectName);
    }

    private void AddListeners()
    {
        AddListener(openSettingButton, OnSettingRequested);
        AddListener(gameplayHomeButton, OnHomeRequested);
        AddListener(closeSettingButton, OnSettingClosed);
        AddListener(homeButton, OnHomeRequested);
        AddListener(restartButton, OnRestartRequested);
        AddListener(resumeButton, OnResumeRequested);
        AddListener(nextButton, OnNextLevelRequested);
        AddListener(failRetryButton, OnRestartRequested);
        AddListeners(extraCloseButtons, OnSettingClosed);
        AddListeners(extraHomeButtons, OnHomeRequested);
        AddListeners(extraRestartButtons, OnRestartRequested);
        AddListeners(extraResumeButtons, OnResumeRequested);
    }

    private void RemoveListeners()
    {
        RemoveListener(openSettingButton, OnSettingRequested);
        RemoveListener(gameplayHomeButton, OnHomeRequested);
        RemoveListener(closeSettingButton, OnSettingClosed);
        RemoveListener(homeButton, OnHomeRequested);
        RemoveListener(restartButton, OnRestartRequested);
        RemoveListener(resumeButton, OnResumeRequested);
        RemoveListener(nextButton, OnNextLevelRequested);
        RemoveListener(failRetryButton, OnRestartRequested);
        RemoveListeners(extraCloseButtons, OnSettingClosed);
        RemoveListeners(extraHomeButtons, OnHomeRequested);
        RemoveListeners(extraRestartButtons, OnRestartRequested);
        RemoveListeners(extraResumeButtons, OnResumeRequested);
    }

    private void OnSettingRequested() => SettingRequested?.Invoke();
    private void OnSettingClosed() => SettingClosed?.Invoke();
    private void OnHomeRequested() => HomeRequested?.Invoke();
    private void OnRestartRequested() => RestartRequested?.Invoke();
    private void OnResumeRequested() => ResumeRequested?.Invoke();
    private void OnNextLevelRequested() => NextLevelRequested?.Invoke();

    private static void AddListener(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button != null)
            button.onClick.AddListener(action);
    }

    private static void AddListeners(Button[] buttons, UnityEngine.Events.UnityAction action)
    {
        if (buttons == null)
            return;

        for (var i = 0; i < buttons.Length; i++)
            AddListener(buttons[i], action);
    }

    private static void RemoveListener(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button != null)
            button.onClick.RemoveListener(action);
    }

    private static void RemoveListeners(Button[] buttons, UnityEngine.Events.UnityAction action)
    {
        if (buttons == null)
            return;

        for (var i = 0; i < buttons.Length; i++)
            RemoveListener(buttons[i], action);
    }

    private static void SetActive(GameObject target, bool active)
    {
        if (target != null)
            target.SetActive(active);
    }
}

public sealed partial class HomeView : MonoBehaviour
{
    [SerializeField] private Button continueButton;
    [SerializeField] private Button playButton;
    [SerializeField] private Button settingButton;
    [SerializeField] private Button closeSettingButton;
    [SerializeField] private GameObject settingPopup;

    public event Action ContinueRequested;
    public event Action PlayRequested;
    public event Action SettingRequested;
    public event Action SettingClosed;

    private void Awake()
    {
        AutoWireMissingReferences();
        SetSettingsVisible(false);
    }

    private void OnEnable()
    {
        AddListener(continueButton, OnContinueRequested);
        AddListener(playButton, OnPlayRequested);
        AddListener(settingButton, OnSettingRequested);
        AddListener(closeSettingButton, OnSettingClosed);
    }

    private void OnDisable()
    {
        RemoveListener(continueButton, OnContinueRequested);
        RemoveListener(playButton, OnPlayRequested);
        RemoveListener(settingButton, OnSettingRequested);
        RemoveListener(closeSettingButton, OnSettingClosed);
    }

    public void SetContinueInteractable(bool interactable)
    {
        if (continueButton != null)
            continueButton.interactable = interactable;
    }

    public void SetSettingsVisible(bool visible)
    {
        if (settingPopup != null)
            settingPopup.SetActive(visible);
    }

    private void AutoWireMissingReferences()
    {
        continueButton = continueButton ?? FindButton("ButtonContinue");
        playButton = playButton ?? FindButton("ButtonPlay");
        settingButton = settingButton ?? FindButton("ButtonSetting");
        closeSettingButton = closeSettingButton ?? FindButton("Button_Close");
        settingPopup = settingPopup ?? FindChild("PopupSetting");
    }

    private Button FindButton(string objectName)
    {
        var child = FindChild(objectName);
        return child != null ? child.GetComponent<Button>() : null;
    }

    private GameObject FindChild(string objectName)
    {
        var transforms = GetComponentsInChildren<Transform>(true);
        for (var i = 0; i < transforms.Length; i++)
        {
            if (transforms[i].name == objectName)
                return transforms[i].gameObject;
        }

        return GameObject.Find(objectName);
    }

    private void OnContinueRequested() => ContinueRequested?.Invoke();
    private void OnPlayRequested() => PlayRequested?.Invoke();
    private void OnSettingRequested() => SettingRequested?.Invoke();
    private void OnSettingClosed() => SettingClosed?.Invoke();

    private static void AddListener(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button != null)
            button.onClick.AddListener(action);
    }

    private static void RemoveListener(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button != null)
            button.onClick.RemoveListener(action);
    }
}

public sealed partial class HomeController : MonoBehaviour
{
    [SerializeField] private HomeView homeView;
    [SerializeField] private int defaultPlayLevelIndex;

    private UserData userData;
    private ILevelSelectionService levelSelectionService;

    [Inject]
    public void Construct(UserData data, ILevelSelectionService selectionService)
    {
        userData = data;
        levelSelectionService = selectionService;
    }

    private void Awake()
    {
        if (homeView == null)
            homeView = GetComponentInChildren<HomeView>(true);

        EnsureServices();
    }

    private void OnEnable()
    {
        if (homeView == null)
            return;

        homeView.ContinueRequested += ContinueCurrentLevel;
        homeView.PlayRequested += PlayDefaultLevel;
        homeView.SettingRequested += ShowSettings;
        homeView.SettingClosed += HideSettings;
    }

    private void Start()
    {
        if (homeView != null)
            homeView.SetContinueInteractable(levelSelectionService.LevelCount > 0);
    }

    private void OnDisable()
    {
        if (homeView == null)
            return;

        homeView.ContinueRequested -= ContinueCurrentLevel;
        homeView.PlayRequested -= PlayDefaultLevel;
        homeView.SettingRequested -= ShowSettings;
        homeView.SettingClosed -= HideSettings;
    }

    public void ContinueCurrentLevel()
    {
        EnsureServices();
        SceneManager.LoadScene(SceneNames.Gameplay);
    }

    public void PlayDefaultLevel()
    {
        PlayLevel(defaultPlayLevelIndex);
    }

    public void PlayLevel(int levelIndex)
    {
        EnsureServices();
        levelSelectionService.SelectLevel(levelIndex);
        SceneManager.LoadScene(SceneNames.Gameplay);
    }

    public void ShowSettings()
    {
        if (homeView != null)
            homeView.SetSettingsVisible(true);
    }

    public void HideSettings()
    {
        if (homeView != null)
            homeView.SetSettingsVisible(false);
    }

    private void EnsureServices()
    {
        if (userData == null)
            userData = GameTool.LoadUserData();
        if (levelSelectionService == null)
            levelSelectionService = new LevelSelectionService(userData);
    }
}
