using System;
using System.Collections.Generic;
using Meowdoku.Domain;

public sealed class BoardInputController
{
    private const float DoubleTapSeconds = 0.28f;

    private readonly List<CellIndex> dragCells = new List<CellIndex>();
    private readonly HashSet<CellIndex> dragCellSet = new HashSet<CellIndex>();

    private CellIndex pointerDownCell;
    private CellIndex pendingTapCell;
    private float pendingTapTime;
    private bool isPointerDown;
    private bool isDragging;
    private bool hasPendingTap;
    private bool hasStartedDrag;
    private CrossMarkMode dragMode;

    public event Action<CellIndex> CellTapped;
    public event Action<CellIndex> CellDoubleTapped;
    public event Action<CrossMarkMode> CrossDragStarted;
    public event Action<CellIndex> CrossDragCellEntered;
    public event Action CrossDragCompleted;

    public void OnCellPointerDown(CellIndex index, CellState currentState)
    {
        isPointerDown = true;
        isDragging = false;
        hasStartedDrag = false;
        pointerDownCell = index;
        dragMode = currentState == CellState.Cross
            ? CrossMarkMode.RemoveCross
            : CrossMarkMode.AddCross;

        dragCells.Clear();
        dragCellSet.Clear();
        AddDragCell(index);
    }

    public void OnCellPointerEnter(CellIndex index)
    {
        if (!isPointerDown)
            return;
        if (index == pointerDownCell && dragCells.Count == 1)
            return;

        isDragging = true;
        EnsureDragStarted();

        if (AddDragCell(index))
            CrossDragCellEntered?.Invoke(index);
    }

    public void OnCellPointerUp(CellIndex index, float time)
    {
        if (!isPointerDown)
            return;

        if (!isDragging)
        {
            Reset();
            RegisterTap(index, time);
            return;
        }

        EnsureDragStarted();
        if (AddDragCell(index))
            CrossDragCellEntered?.Invoke(index);

        Reset();
        CrossDragCompleted?.Invoke();
    }

    public void Tick(float time)
    {
        if (!hasPendingTap)
            return;
        if (time - pendingTapTime < DoubleTapSeconds)
            return;

        var cell = pendingTapCell;
        hasPendingTap = false;
        CellTapped?.Invoke(cell);
    }

    public void Cancel()
    {
        hasPendingTap = false;
        Reset();
    }

    private bool AddDragCell(CellIndex index)
    {
        if (!dragCellSet.Add(index))
            return false;

        dragCells.Add(index);
        return true;
    }

    private void EnsureDragStarted()
    {
        if (hasStartedDrag)
            return;

        hasStartedDrag = true;
        CrossDragStarted?.Invoke(dragMode);
        CrossDragCellEntered?.Invoke(pointerDownCell);
    }

    private void RegisterTap(CellIndex index, float time)
    {
        if (hasPendingTap
            && pendingTapCell == index
            && time - pendingTapTime <= DoubleTapSeconds)
        {
            hasPendingTap = false;
            CellDoubleTapped?.Invoke(index);
            return;
        }

        if (hasPendingTap)
            CellTapped?.Invoke(pendingTapCell);

        pendingTapCell = index;
        pendingTapTime = time;
        hasPendingTap = true;
    }

    private void Reset()
    {
        isPointerDown = false;
        isDragging = false;
        pointerDownCell = default;
        dragCells.Clear();
        dragCellSet.Clear();
    }
}
