using UnityEngine;

public class StarGroup : MonoBehaviour
{
    [SerializeField] private Star[] _stars;
    [System.Serializable]
    public struct Star
    {
        public GameObject enableStar;
        public GameObject disableStar;
    }

    public void SetStar(int star)
    {
        star = Mathf.Clamp(star, 0, _stars.Length);

        for (int i = 0; i < _stars.Length; i++)
        {
            if (_stars[i].enableStar != null)
                _stars[i].enableStar.SetActive(i < star);

            if (_stars[i].disableStar != null)
                _stars[i].disableStar.SetActive(i >= star);
        }
    }
}
