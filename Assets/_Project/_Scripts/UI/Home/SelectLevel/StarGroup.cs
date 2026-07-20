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
        for (int i = 0; i < _stars.Length; i++)
        {
            _stars[i].enableStar.SetActive(i < star);
            //_stars[i].disableStar.SetActive(i < star);
        }
    }
}