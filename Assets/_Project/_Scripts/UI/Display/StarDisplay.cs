using UnityEngine;

public class StarDisplay : MonoBehaviour
{
    [System.Serializable]
    public struct Star
    {
        public GameObject starHolder;
        public GameObject star;
    }

    [SerializeField] private Star[] _stars;

    private int _activeStar;

    public void SetMaxStars(int maxStars)
    {
        _activeStar = Mathf.Clamp(maxStars, 0, _stars.Length);

        for (int i = 0; i < _stars.Length; i++)
            _stars[i].starHolder.SetActive(i < _activeStar);
    }

    public void SetStar(int star)
    {
        int starCount = Mathf.Clamp(star, 0, _activeStar);

        for (int i = 0; i < _activeStar; i++)
            _stars[i].star.SetActive(i < starCount);
    }
    public void SetDefaultStar(int star)
    {
        int starCount = Mathf.Clamp(star, 0, _stars.Length);
        for (int i = 0; i < _activeStar; i++)
            _stars[i].star.SetActive(i < starCount);
    }
}