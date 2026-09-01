using System;
using Meowdoku.Domain;
using UnityEngine;
using Zenject;

public class BoardPresenter : MonoBehaviour
{
    [SerializeField]
    private BoardView boardView;
    [SerializeField]
    private HUDMessageView messageView;
    [SerializeField]
    private AudioSource feedbackAudio;
    [SerializeField]
    private AudioClip tapClip;
    [SerializeField]
    private AudioClip wrongClip;
    [SerializeField]
    private AudioClip catClip;

    private BoardInputController inputController;
    private BoardState currentState;

    [Inject(Optional = true)] private UserData userData;

    public bool InputEnabled { get; set; } = true;

    public event Action<CellIndex> CellTapped;
    public event Action<CellIndex> CellDoubleTapped;
    public event Action<CrossMarkMode> CrossDragStarted;
    public event Action<CellIndex> CrossDragCellEntered;
    public event Action CrossDragCompleted;
    public event Action UndoRequested;
    public event Action RedoRequested;

    public void Initialize(LevelData levelData)
    {
        if (levelData == null)
            throw new ArgumentNullException(nameof(levelData));
        if (boardView == null)
            throw new InvalidOperationException("BoardView reference is missing.");

        if (inputController != null)
            UnsubscribeInput();

        currentState = null;
        inputController = new BoardInputController();
        boardView.Initialize(levelData);

        SubscribeInput();
    }

    private void OnDestroy()
    {
        UnsubscribeInput();
    }

    private void Update()
    {
        if (InputEnabled)
            inputController?.Tick(Time.unscaledTime);
    }

    [ContextMenu("Undo")]
    public void Undo()
    {
        UndoRequested?.Invoke();
    }

    [ContextMenu("Redo")]
    public void Redo()
    {
        RedoRequested?.Invoke();
    }

    public void Refresh(BoardState boardState)
    {
        if (boardState == null)
            throw new ArgumentNullException(nameof(boardState));

        currentState = boardState;
        boardView.Refresh(boardState);
    }

    public void PlayTapFeedback(CellIndex index)
    {
        if (currentState == null)
            return;

        boardView.PlayTapFeedback(index, currentState.GetCell(index.X, index.Y));
        PlayFeedbackSound(tapClip);
    }

    public void PlayCatFeedback(CellIndex index)
    {
        boardView.PlayCatFeedback(index);
        PlayFeedbackSound(catClip);
    }

    public void PlayAlreadyRevealedCatFeedback(CellIndex index)
    {
        boardView.PlayCatFeedback(index);
    }

    public void PlayWrongFeedback(CellIndex index)
    {
        boardView.PlayWrongFeedback(index);
        PlayFeedbackSound(wrongClip);
    }

    public void ShowMessage(string message)
    {
        if (messageView != null)
        {
            messageView.ShowMessage(message);
            return;
        }

        Debug.Log(message);
    }

    private void SubscribeInput()
    {
        boardView.CellPointerDown += OnCellPointerDown;
        boardView.CellPointerEntered += OnCellPointerEntered;
        boardView.CellPointerUp += OnCellPointerUp;

        inputController.CellTapped += OnCellTapped;
        inputController.CellDoubleTapped += OnCellDoubleTapped;
        inputController.CrossDragStarted += OnCrossDragStarted;
        inputController.CrossDragCellEntered += OnCrossDragCellEntered;
        inputController.CrossDragCompleted += OnCrossDragCompleted;
    }

    private void UnsubscribeInput()
    {
        if (boardView != null)
        {
            boardView.CellPointerDown -= OnCellPointerDown;
            boardView.CellPointerEntered -= OnCellPointerEntered;
            boardView.CellPointerUp -= OnCellPointerUp;
        }

        if (inputController != null)
        {
            inputController.CellTapped -= OnCellTapped;
            inputController.CellDoubleTapped -= OnCellDoubleTapped;
            inputController.CrossDragStarted -= OnCrossDragStarted;
            inputController.CrossDragCellEntered -= OnCrossDragCellEntered;
            inputController.CrossDragCompleted -= OnCrossDragCompleted;
            inputController.Cancel();
        }
    }

    private void OnCellPointerDown(CellIndex index)
    {
        if (!InputEnabled)
            return;
        if (currentState == null)
            return;

        inputController.OnCellPointerDown(
            index,
            currentState.GetCell(index.X, index.Y),
            Time.unscaledTime);
    }

    private void OnCellPointerEntered(CellIndex index)
    {
        if (!InputEnabled)
            return;

        inputController.OnCellPointerEnter(index);
    }

    private void OnCellPointerUp(CellIndex index)
    {
        if (!InputEnabled)
            return;

        inputController.OnCellPointerUp(index, Time.unscaledTime);
    }

    private void OnCellTapped(CellIndex index)
    {
        CellTapped?.Invoke(index);
    }

    private void OnCellDoubleTapped(CellIndex index)
    {
        CellDoubleTapped?.Invoke(index);
    }

    private void OnCrossDragStarted(CrossMarkMode mode)
    {
        CrossDragStarted?.Invoke(mode);
    }

    private void OnCrossDragCellEntered(CellIndex index)
    {
        CrossDragCellEntered?.Invoke(index);
    }

    private void OnCrossDragCompleted()
    {
        CrossDragCompleted?.Invoke();
    }

    private void PlayFeedbackSound(AudioClip clip)
    {
        if (feedbackAudio == null || clip == null || (userData != null && !userData.soundEnabled))
            return;

        feedbackAudio.PlayOneShot(clip);
    }
}
