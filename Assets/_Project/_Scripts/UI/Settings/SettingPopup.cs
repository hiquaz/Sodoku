using UnityEngine;
using UnityEngine.UI;

public class SettingPopup : Popup
{
    [SerializeField] private SettingButton _soundButton;
    [SerializeField] private SettingButton _musicButton;
    
    [SerializeField] private Button _closeButton;

    private void Start()
    {
        _closeButton.onClick.AddListener(ClosePopup);
    }
}