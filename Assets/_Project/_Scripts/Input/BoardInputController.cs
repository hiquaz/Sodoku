using System;
using System.Collections.Generic;
using Meowdoku.Domain;

public sealed class BoardInputController
{
    private const float DoubleTapSeconds = 0.28f;

    private readonly List<CellIndex> dragCells = new List<CellIndex>();
    private readonly HashSet<CellIndex> dragCellSet = new HashSet<CellIndex>();

    private CellIndex pointerDownCell;
    private CellIndex lastTapCell;
    private float lastTapTime;
    private bool isPointerDown;
    private bool isDragging;
    private bool hasLastTap;
    private bool hasStartedDrag;
    private bool suppressPointerUp;
    private CrossMarkMode dragMode;

    public event Action<CellIndex> CellTapped;
    public event Action<CellIndex> CellDoubleTapped;
    public event Action<CrossMarkMode> CrossDragStarted;
    public event Action<CellIndex> CrossDragCellEntered;
    public event Action CrossDragCompleted;

    public void OnCellPointerDown(CellIndex index, CellState currentState, float time)
    {
        if (hasLastTap
            && lastTapCell == index
            && time - lastTapTime <= DoubleTapSeconds)
        {
            hasLastTap = false;
            suppressPointerUp = true;
            CellDoubleTapped?.Invoke(index);
            return;
        }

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
        if (suppressPointerUp)
        {
            suppressPointerUp = false;
            Reset();
            return;
        }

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

    public void Cancel()
    {
        hasLastTap = false;
        suppressPointerUp = false;
        Reset();
    }

    public void Tick(float time)
    {
        if (hasLastTap && time - lastTapTime > DoubleTapSeconds)
            hasLastTap = false;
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
        hasLastTap = false;
        CrossDragStarted?.Invoke(dragMode);
        CrossDragCellEntered?.Invoke(pointerDownCell);
    }

    private void RegisterTap(CellIndex index, float time)
    {
        lastTapCell = index;
        lastTapTime = time;
        hasLastTap = true;
        CellTapped?.Invoke(index);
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
