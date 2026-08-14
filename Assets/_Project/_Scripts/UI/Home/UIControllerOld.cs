using UnityEngine;

namespace Meowdoku.Home
{
    public class UIControllerOld : MonoBehaviour
    {
        [SerializeField] private GameObject _homePanel;
        [SerializeField] private GameObject _selectLevelPanel;

        private void Awake()
        {
            _homePanel = _homePanel ?? FindObject("Home");
            _selectLevelPanel = _selectLevelPanel ?? FindObject("SelectLevel");
        }

        public void ShowHome()
        {
            SetActive(_homePanel, true);
            SetActive(_selectLevelPanel, false);
        }

        public void ShowSelectLevel()
        {
            SetActive(_homePanel, false);
            SetActive(_selectLevelPanel, true);
        }

        private static void SetActive(GameObject target, bool active)
        {
            if (target != null)
                target.SetActive(active);
        }

        private static GameObject FindObject(string objectName)
        {
            var transforms = FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (var i = 0; i < transforms.Length; i++)
                if (transforms[i].name == objectName)
                    return transforms[i].gameObject;
            return null;
        }
    }
}
