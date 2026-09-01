using UnityEngine;

namespace Meowdoku.Home
{
    public class UIController : MonoBehaviour
    {
        public HomeView homeView;
        public SelectLevel selectLevel;
        public SettingPopup settingPopup;

        public void ShowHome()
        {
            //SetActive(homeView, true);
            // SetActive(selectLevel, false);
            //homeView.gameObject.SetActive(true);
            //selectLevel?.SetDefault();
        }

        public void ShowSelectLevel()
        {
            //SetActive(homeView, false);
            // SetActive(selectLevel, true);
            selectLevel?.OpenPopup();
        }

        private static void SetActive(Component component, bool active)
        {
            if (component != null)
                component.gameObject.SetActive(active);
        }
    }
}
