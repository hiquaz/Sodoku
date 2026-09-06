using System;
using Meowdoku.Domain;
using UnityEngine;
using Zenject;
using System.Collections.Generic;

public class BoardPresenter : MonoBehaviour
{
    [SerializeField]
    private BoardView boardView;
    [SerializeField]
    private HUDMessageView messageView;
    private BoardInputController inputController;
    private BoardState currentState;

    public bool InputEnabled { get; set; } = true;
    public Func<CellIndex, bool> InputFilter { get; set; }
    public bool SuppressSingleTap { get; set; }

    public void CancelInput()
    {
        inputController?.Cancel();
    }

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
        SoundManager.Instance?.Play(SoundId.CellMark);
    }

    public void PlayCatFeedback(CellIndex index)
    {
        boardView.PlayCatFeedback(index);
        SoundManager.Instance?.Play(SoundId.Correct);
    }

    public void PlayAlreadyRevealedCatFeedback(CellIndex index)
    {
        boardView.PlayCatFeedback(index);
    }

    public void PlayWrongFeedback(CellIndex index)
    {
        boardView.PlayWrongFeedback(index);
        SoundManager.Instance?.Play(SoundId.Wrong);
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

    public void ShowCorrectFeedback(int combo)
    {
        if (messageView != null) messageView.ShowCorrect(combo);
    }

    public void ShowWrongFeedback()
    {
        if (messageView != null) messageView.ShowWrong();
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
        if (InputFilter != null && !InputFilter(index))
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
        if (InputFilter != null && !InputFilter(index))
            return;

        inputController.OnCellPointerEnter(index);
    }

    private void OnCellPointerUp(CellIndex index)
    {
        if (!InputEnabled)
            return;
        if (InputFilter != null && !InputFilter(index))
        {
            inputController.Cancel();
            return;
        }

        inputController.OnCellPointerUp(index, Time.unscaledTime);
    }

    private void OnCellTapped(CellIndex index)
    {
        if (SuppressSingleTap)
            return;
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

}
