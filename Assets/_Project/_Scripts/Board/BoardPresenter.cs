using Meowdoku.Application;
using Meowdoku.Domain;
using UnityEngine;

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

    private PuzzleSession session;
    private BoardInputController inputController;

    public void Initialize(PuzzleSession puzzleSession)
    {
        if (puzzleSession == null)
            throw new System.ArgumentNullException(nameof(puzzleSession));
        if (boardView == null)
            throw new System.InvalidOperationException("BoardView reference is missing.");

        if (session != null)
            UnsubscribeInput();

        session = puzzleSession;
        inputController = new BoardInputController();
        boardView.Initialize(session.Level);

        SubscribeInput();

        RefreshBoard();
    }

    private void OnDestroy()
    {
        if (session != null)
            session.CancelCrossBatch();

        UnsubscribeInput();
    }

    public void Undo()
    {
        if (session == null)
            return;

        var result = session.TryUndo();
        if (result == MoveResult.Success)
            RefreshBoard();
    }

    public void Redo()
    {
        if (session == null)
            return;

        var result = session.TryRedo();
        if (result == MoveResult.Success)
            RefreshBoard();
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
        inputController.OnCellPointerDown(index, session.State.GetCell(index.X, index.Y));
    }

    private void OnCellPointerEntered(CellIndex index)
    {
        inputController.OnCellPointerEnter(index);
    }

    private void OnCellPointerUp(CellIndex index)
    {
        inputController.OnCellPointerUp(index, Time.unscaledTime);
    }

    private void OnCellTapped(CellIndex index)
    {
        var result = session.TryToggleCross(index.X, index.Y);

        if (result != MoveResult.Success)
            return;

        RefreshBoard();
        boardView.PlayTapFeedback(index, session.State.GetCell(index.X, index.Y));
        PlayFeedbackSound(tapClip);
    }

    private void OnCellDoubleTapped(CellIndex index)
    {
        var result = session.TryCheckCell(index.X, index.Y);

        if (result == CellCheckResult.CorrectCat
            || result == CellCheckResult.WrongCell
            || result == CellCheckResult.AlreadyRevealedCat)
            RefreshBoard();

        if (result == CellCheckResult.CorrectCat)
        {
            boardView.PlayCatFeedback(index);
            PlayFeedbackSound(catClip);
        }

        if (result == CellCheckResult.AlreadyRevealedCat)
            boardView.PlayCatFeedback(index);

        if (result == CellCheckResult.WrongCell)
        {
            boardView.PlayWrongFeedback(index);
            PlayFeedbackSound(wrongClip);
            ShowMessage("Chon sai");
        }

        if (session.IsWin())
        {
            Debug.Log("WIN");
        }
    }

    private void OnCrossDragStarted(CrossMarkMode mode)
    {
        session.BeginCrossBatch(mode);
    }

    private void OnCrossDragCellEntered(CellIndex index)
    {
        var result = session.TryApplyCrossInActiveBatch(index);

        if (result != MoveResult.Success)
            return;

        RefreshBoard();
        boardView.PlayTapFeedback(index, session.State.GetCell(index.X, index.Y));
        PlayFeedbackSound(tapClip);
    }

    private void OnCrossDragCompleted()
    {
        session.CommitCrossBatch();
    }

    private void RefreshBoard()
    {
        boardView.Refresh(session.State);
    }

    private void ShowMessage(string message)
    {
        if (messageView != null)
        {
            messageView.ShowMessage(message);
            return;
        }

        Debug.Log(message);
    }

    private void PlayFeedbackSound(AudioClip clip)
    {
        if (feedbackAudio == null || clip == null)
            return;

        feedbackAudio.PlayOneShot(clip);
    }
}
