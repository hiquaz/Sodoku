using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class SoundManager : MonoBehaviour
{
    private const string ResourcePath = "Audio/SoundManager";

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private SoundEntry[] sounds;

    private readonly Dictionary<SoundId, SoundEntry> soundLookup = new();
    private readonly Dictionary<SoundId, float> lastPlayTimes = new();
    private UserData userData;

    public static SoundManager Instance { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void CreateInstance()
    {
        if (Instance != null)
            return;

        var prefab = Resources.Load<SoundManager>(ResourcePath);
        if (prefab != null)
            Instantiate(prefab);
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        userData = GameTool.LoadUserData();

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        soundLookup.Clear();
        foreach (var sound in sounds)
            soundLookup[sound.id] = sound;

        ApplySettings(userData);
    }

    public void ApplySettings(UserData settings)
    {
        if (settings == null)
            return;

        userData = settings;
        if (audioSource != null)
            audioSource.volume = Mathf.Clamp01(settings.soundVolume);
    }

    public void Play(SoundId id)
    {
        if (audioSource == null || userData == null || !userData.soundEnabled)
            return;
        if (!soundLookup.TryGetValue(id, out var sound) || sound.clip == null)
            return;

        float now = Time.unscaledTime;
        if (lastPlayTimes.TryGetValue(id, out float lastPlay)
            && now - lastPlay < sound.cooldown)
            return;

        audioSource.PlayOneShot(sound.clip, sound.volume <= 0f ? 1f : sound.volume);
        lastPlayTimes[id] = now;
    }

    public void PlayVoice(AudioClip clip, float volume = 1f)
    {
        if (audioSource == null || clip == null || userData == null || !userData.soundEnabled)
            return;
        audioSource.PlayOneShot(clip, Mathf.Clamp01(volume));
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
