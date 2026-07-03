using System;
using Meowdoku.Domain;
using UnityEngine;
using UnityEngine.UI;

public class BoardView : MonoBehaviour
{
    [SerializeField] private CellView cellPrefab;
    [SerializeField] private RectTransform boardRoot;
    [SerializeField] private GridLayoutGroup grid;

    private CellView[] cells;
    private int width;
    private int height;

    public event Action<CellIndex> CellClicked;

    public void Initialize(LevelData levelData)
    {
        if (levelData == null)
            throw new ArgumentNullException(nameof(levelData));

        Clear();

        width = levelData.Width;
        height = levelData.Height;
        cells = new CellView[width * height];

        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = width;

        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                var cell = Instantiate(cellPrefab, boardRoot);

                var index = new CellIndex(x, y);

                cell.Initialize(index);

                cell.Clicked += OnCellClicked;

                cells[index.ToFlatIndex(width)] = cell;
            }
        }
    }

    public void Refresh(BoardState boardState)
    {
        if (boardState == null)
            throw new ArgumentNullException(nameof(boardState));
        if (cells == null)
            throw new InvalidOperationException("BoardView must be initialized before refresh.");
        if (boardState.Width != width || boardState.Height != height)
            throw new ArgumentException("BoardState dimensions do not match the initialized board.");

        for (var y = 0; y < boardState.Height; y++)
        {
            for (var x = 0; x < boardState.Width; x++)
            {
                cells[y * width + x].Refresh(boardState.GetCell(x, y));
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
        width = 0;
        height = 0;
    }

    private void OnDestroy()
    {
        Clear();
    }
}
