using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class SettingPopup : Popup
{
    [SerializeField] private SettingButton _soundButton;
    [SerializeField] private SettingButton _musicButton;
    
    [SerializeField] private Button _closeButton;

    [Inject(Optional = true)] private UserData _userData;

    protected override void Awake()
    {
        base.Awake();

        if (_userData == null)
            _userData = GameTool.LoadUserData();

        _closeButton?.onClick.AddListener(ClosePopup);
        _soundButton?.AddEventOnClick(ToggleSound);
        _musicButton?.AddEventOnClick(ToggleMusic);
        RefreshButtons();
    }

    public override void OpenPopup()
    {
        RefreshButtons();
        base.OpenPopup();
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

        if (_soundButton != null && _soundButton.settingBtn != null)
            _soundButton.settingBtn.onClick.RemoveListener(ToggleSound);
        if (_musicButton != null && _musicButton.settingBtn != null)
            _musicButton.settingBtn.onClick.RemoveListener(ToggleMusic);

        base.OnDestroy();
    }
}
