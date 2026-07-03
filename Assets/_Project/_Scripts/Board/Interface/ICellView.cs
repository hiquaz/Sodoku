using System;
using Meowdoku.Domain;

public interface ICellView
{
    CellIndex Index { get; }

    void Initialize(CellIndex index);

    void Refresh(CellState state);

    event Action<CellIndex> Clicked;
    event Action<CellIndex> PointerDown;
    event Action<CellIndex> PointerEntered;
    event Action<CellIndex> PointerUp;
}
