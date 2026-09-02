using UnityEngine;

[DisallowMultipleComponent]
public sealed class BackgroundMusic : MonoBehaviour
{
    private const string ResourcePath = "Audio/BackgroundMusic";

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip musicClip;

    private UserData userData;
    public static BackgroundMusic Instance { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void CreateInstance()
    {
        if (Instance != null)
            return;

        var prefab = Resources.Load<BackgroundMusic>(ResourcePath);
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

        if (audioSource != null && musicClip != null)
        {
            audioSource.clip = musicClip;
            audioSource.loop = true;
            if (!audioSource.isPlaying)
                audioSource.Play();
        }

        ApplySettings(userData);
    }

    public void ApplySettings(UserData settings)
    {
        if (settings == null)
            return;

        userData = settings;
        if (audioSource != null)
        {
            audioSource.mute = !settings.musicEnabled;
            audioSource.volume = Mathf.Clamp01(settings.musicVolume);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
