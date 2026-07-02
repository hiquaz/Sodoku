using System;
using Meowdoku.Domain;
using UnityEngine;
using UnityEngine.UI;

public class BoardView : MonoBehaviour
{
    [SerializeField] private CellView cellPrefab;
    [SerializeField] private RectTransform boardRoot;
    [SerializeField] private GridLayoutGroup grid;

    private CellView[,] cells;

    public event Action<CellIndex> CellClicked;

    public void Initialize(LevelData levelData)
    {
        Clear();

        cells = new CellView[levelData.Height, levelData.Width];

        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = levelData.Width;

        for (int y = 0; y < levelData.Height; y++)
        {
            for (int x = 0; x < levelData.Width; x++)
            {
                var cell = Instantiate(cellPrefab, boardRoot);

                var index = new CellIndex(x, y);

                cell.Initialize(index);

                cell.Clicked += OnCellClicked;

                cells[y, x] = cell;
            }
        }
    }

    public void Refresh(BoardState boardState)
    {
        for (int y = 0; y < boardState.Height; y++)
        {
            for (int x = 0; x < boardState.Width; x++)
            {
                cells[y, x].Refresh(boardState.GetCell(x, y));
            }
        }
    }

    private void OnCellClicked(CellIndex index)
    {
        CellClicked?.Invoke(index);
    }

    private void Clear()
    {
        if (cells != null)
        {
            foreach (var cell in cells)
            {
                if (cell == null)
                    continue;

                cell.Clicked -= OnCellClicked;

                Destroy(cell.gameObject);
            }
        }

        cells = null;
    }

    private void OnDestroy()
    {
        Clear();
    }
}