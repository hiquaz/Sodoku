using System.Collections;
using Meowdoku.Runtime;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class SplashController : MonoBehaviour
{
    [SerializeField, Min(0f)] private float minimumDisplaySeconds = 0.75f;

    private IEnumerator Start()
    {
        yield return new WaitForSecondsRealtime(minimumDisplaySeconds);

        SceneManager.LoadScene(SceneNames.Home);
    }
}
