using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class SoundObject : MonoBehaviour
{
    [SerializeField] private bool playOnStart;
    [SerializeField] private float delay = 0;
    [SerializeField] private SoundId soundId = SoundId.UiClick;

    private void Start()
    {
        if (playOnStart)
        {
            PlayWithDelay(delay);
        }
    }

    public void Play()
    {
        SoundManager.Instance?.Play(soundId);
    }

    public void PlayWithDelay(float delay)
    {
        if (delay <= 0f)
        {
            Play();
            return;
        }

        StartCoroutine(PlayAfterDelay(delay));
    }

    private IEnumerator PlayAfterDelay(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        Play();
    }
}
