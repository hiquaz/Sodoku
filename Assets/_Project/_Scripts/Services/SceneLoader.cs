using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : Singleton<SceneLoader>
{
    public const string HomeScene = "Home";
    public const string SudokuScene = "Sodoku"; // Đổi lại nếu scene của bạn tên Sudoku

    [Header("Loading Settings")]
    [SerializeField, Min(0f)]
    private float _minimumLoadingDuration = 1f;

    [SerializeField]
    private LoadingScreenView _loadingScreen;

    private CancellationTokenSource _loadCancellationTokenSource;

    public bool IsLoading { get; private set; }

    public float LoadingProgress { get; private set; }

    public string CurrentSceneName =>
        SceneManager.GetActiveScene().name;

    public event Action<float> OnProgressChanged;
    public event Action<string> OnLoadStarted;
    public event Action<string> OnLoadCompleted;

    public override void Awake()
    {
        base.Awake();

        if (Instance != this)
            return;

        DontDestroyOnLoad(gameObject);

        if (_loadingScreen != null)
            _loadingScreen.HideInstant();
    }

    public void LoadHome()
    {
        LoadScene(HomeScene).Forget();
    }

    public void LoadSudoku()
    {
        LoadScene(SudokuScene).Forget();
    }

    public void ReloadCurrentScene()
    {
        LoadScene(CurrentSceneName).Forget();
    }

    public void LoadScene(int buildIndex)
    {
        LoadSceneAsync(buildIndex).Forget();
    }

    public UniTask LoadScene(string sceneName)
    {
        return LoadSceneAsync(sceneName);
    }

    public async UniTask LoadSceneAsync(
        string sceneName,
        float? minimumLoadingDuration = null)
    {
        if (string.IsNullOrWhiteSpace(sceneName))
        {
            Debug.LogError("Scene name is null or empty.");
            return;
        }

        if (IsLoading)
            return;

        if (CurrentSceneName == sceneName)
            return;

        AsyncOperation operation;

        try
        {
            operation = SceneManager.LoadSceneAsync(
                sceneName,
                LoadSceneMode.Single);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            return;
        }

        if (operation == null)
        {
            Debug.LogError($"Cannot load scene: {sceneName}");
            return;
        }

        await ProcessLoading(operation, sceneName, minimumLoadingDuration);
    }

    public async UniTask LoadSceneAsync(
        int buildIndex,
        float? minimumLoadingDuration = null)
    {
        if (IsLoading)
            return;

        if (SceneManager.GetActiveScene().buildIndex == buildIndex)
            return;

        AsyncOperation operation;

        try
        {
            operation = SceneManager.LoadSceneAsync(
                buildIndex,
                LoadSceneMode.Single);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            return;
        }

        if (operation == null)
        {
            Debug.LogError($"Cannot load scene at build index: {buildIndex}");
            return;
        }

        string sceneName = SceneUtility
            .GetScenePathByBuildIndex(buildIndex);

        await ProcessLoading(
            operation,
            sceneName,
            minimumLoadingDuration);
    }

    private async UniTask ProcessLoading(
        AsyncOperation operation,
        string sceneName,
        float? minimumLoadingDuration)
    {
        IsLoading = true;
        LoadingProgress = 0f;

        _loadCancellationTokenSource?.Cancel();
        _loadCancellationTokenSource?.Dispose();

        _loadCancellationTokenSource =
            CancellationTokenSource.CreateLinkedTokenSource(
                this.GetCancellationTokenOnDestroy());

        CancellationToken token =
            _loadCancellationTokenSource.Token;

        float minimumDuration =
            minimumLoadingDuration ?? _minimumLoadingDuration;

        float startTime = Time.realtimeSinceStartup;

        OnLoadStarted?.Invoke(sceneName);

        if (_loadingScreen != null)
            await _loadingScreen.Show(token);

        operation.allowSceneActivation = false;

        try
        {
            while (!operation.isDone)
            {
                token.ThrowIfCancellationRequested();

                // Unity load progress thường dừng ở 0.9 trước khi activate scene.
                float sceneProgress =
                    Mathf.Clamp01(operation.progress / 0.9f);

                float elapsedTime =
                    Time.realtimeSinceStartup - startTime;

                float timeProgress = minimumDuration <= 0f
                    ? 1f
                    : Mathf.Clamp01(elapsedTime / minimumDuration);

                LoadingProgress = Mathf.Min(
                    sceneProgress,
                    timeProgress);

                UpdateProgress(LoadingProgress);

                bool sceneReady = operation.progress >= 0.9f;
                bool minimumTimeReached =
                    elapsedTime >= minimumDuration;

                if (sceneReady && minimumTimeReached)
                {
                    LoadingProgress = 1f;
                    UpdateProgress(1f);

                    await UniTask.Yield(
                        PlayerLoopTiming.Update,
                        token);

                    operation.allowSceneActivation = true;
                    break;
                }

                await UniTask.Yield(
                    PlayerLoopTiming.Update,
                    token);
            }

            await operation.ToUniTask(
                cancellationToken: token);

            OnLoadCompleted?.Invoke(sceneName);

            if (_loadingScreen != null)
                await _loadingScreen.Hide(token);
        }
        catch (OperationCanceledException)
        {
            // Object bị destroy hoặc loading bị hủy.
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);

            if (_loadingScreen != null)
                _loadingScreen.HideInstant();
        }
        finally
        {
            IsLoading = false;
            LoadingProgress = 0f;
        }
    }

    private void UpdateProgress(float progress)
    {
        LoadingProgress = Mathf.Clamp01(progress);

        _loadingScreen?.SetProgress(LoadingProgress);
        OnProgressChanged?.Invoke(LoadingProgress);
    }

    public bool IsHomeScene()
    {
        return CurrentSceneName == HomeScene;
    }

    public bool IsSudokuScene()
    {
        return CurrentSceneName == SudokuScene;
    }

    private void OnDestroy()
    {
        _loadCancellationTokenSource?.Cancel();
        _loadCancellationTokenSource?.Dispose();
    }
}