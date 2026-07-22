using UnityEngine;

namespace Meowdoku.Home
{
    public class UIController : MonoBehaviour
    {
        [SerializeField] private GameObject _homePanel;
        [SerializeField] private GameObject _selectLevelPanel;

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
    }
}
