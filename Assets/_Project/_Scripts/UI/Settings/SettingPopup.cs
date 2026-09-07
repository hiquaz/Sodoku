using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class SettingPopup : Popup
{
    [SerializeField] private SettingButton _soundButton;
    [SerializeField] private SettingButton _musicButton;
    
    [SerializeField] private Button _closeButton;
    [SerializeField] private Button _feedbackButton;

    [SerializeField] private TMP_Text _versionText;

    [SerializeField] private string _feedbackLink =
        "https://docs.google.com/forms/d/e/1FAIpQLSeJVcVB6YO3AhOnYnNjY7Ij4Jb-NWuABGcUoe6i42dkNIDNIg/viewform?usp=publish-editor";

    [Inject(Optional = true)] private UserData _userData;

    protected override void Awake()
    {
        base.Awake();

        if (_userData == null)
            _userData = GameTool.LoadUserData();

        _closeButton?.onClick.AddListener(ClosePopup);
        _feedbackButton?.onClick.AddListener(OpenFeedback);
        _soundButton?.AddEventOnClick(ToggleSound);
        _musicButton?.AddEventOnClick(ToggleMusic);
        RefreshButtons();
        RefreshVersion();
    }

    public override void OpenPopup()
    {
        RefreshButtons();
        RefreshVersion();
        base.OpenPopup();
    }

    private void RefreshVersion()
    {
        if (_versionText != null)
            _versionText.text = $"Version {Application.version}";
    }

    private void ToggleSound()
    {
        if (_userData == null || _soundButton == null || _soundButton.IsAnimRunning)
            return;

        _userData.soundEnabled = !_userData.soundEnabled;
        AnimateButton(_soundButton, _userData.soundEnabled);
        GameTool.SaveUserData(_userData);
        SoundManager.Instance?.ApplySettings(_userData);
    }

    private void ToggleMusic()
    {
        if (_userData == null || _musicButton == null || _musicButton.IsAnimRunning)
            return;

        _userData.musicEnabled = !_userData.musicEnabled;
        AnimateButton(_musicButton, _userData.musicEnabled);
        GameTool.SaveUserData(_userData);
        BackgroundMusic.Instance?.ApplySettings(_userData);
    }

    private void RefreshButtons()
    {
        if (_userData == null)
            return;

        _soundButton?.SetState(_userData.soundEnabled);
        _musicButton?.SetState(_userData.musicEnabled);
    }

    private void OpenFeedback()
    {
        if (!System.Uri.TryCreate(_feedbackLink, System.UriKind.Absolute, out var uri)
            || (uri.Scheme != System.Uri.UriSchemeHttp && uri.Scheme != System.Uri.UriSchemeHttps))
        {
            Debug.LogWarning("SettingPopup feedback link is empty or invalid.", this);
            return;
        }

        Application.OpenURL(uri.AbsoluteUri);
    }

    private static void AnimateButton(SettingButton settingButton, bool isOn)
    {
        if (isOn)
            settingButton.TurnOn();
        else
            settingButton.TurnOff();
    }

    protected override void OnDestroy()
    {
        _closeButton?.onClick.RemoveListener(ClosePopup);
        _feedbackButton?.onClick.RemoveListener(OpenFeedback);

        if (_soundButton != null && _soundButton.settingBtn != null)
            _soundButton.settingBtn.onClick.RemoveListener(ToggleSound);
        if (_musicButton != null && _musicButton.settingBtn != null)
            _musicButton.settingBtn.onClick.RemoveListener(ToggleMusic);

        base.OnDestroy();
    }
}
