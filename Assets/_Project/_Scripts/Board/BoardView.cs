using System;
using Meowdoku.Domain;
using UnityEngine;
using UnityEngine.UI;

public class BoardView : MonoBehaviour
{
    private static readonly Color[] RegionColors =
    {
        new Color(0.93f, 0.30f, 0.28f),
        new Color(0.26f, 0.55f, 0.96f),
        new Color(0.24f, 0.72f, 0.42f),
        new Color(0.96f, 0.73f, 0.22f),
        new Color(0.66f, 0.42f, 0.93f),
        new Color(0.16f, 0.75f, 0.76f),
        new Color(0.95f, 0.49f, 0.20f),
        new Color(0.92f, 0.38f, 0.67f),
        new Color(0.55f, 0.70f, 0.27f),
        new Color(0.55f, 0.55f, 0.60f)
    };

    [SerializeField] private CellView cellPrefab;
    [SerializeField] private RectTransform boardRoot;
    [SerializeField] private GridLayoutGroup grid;

    private CellView[] cells;
    private int width;
    private int height;

    public event Action<CellIndex> CellClicked;
    public event Action<CellIndex> CellPointerDown;
    public event Action<CellIndex> CellPointerEntered;
    public event Action<CellIndex> CellPointerUp;

    public int Width => width;
    public int Height => height;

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
        UpdateCellSize();

        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                var cell = Instantiate(cellPrefab, boardRoot);

                var index = new CellIndex(x, y);

                cell.Initialize(index, GetRegionColor(levelData.GetRegionId(x, y)));

                cell.Clicked += OnCellClicked;
                cell.PointerDown += OnCellPointerDown;
                cell.PointerEntered += OnCellPointerEntered;
                cell.PointerUp += OnCellPointerUp;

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

    public void PlayTapFeedback(CellIndex index, CellState state)
    {
        var cell = GetCell(index);
        if (cell != null)
            cell.PlayTapFeedback(state);
    }

    public void PlayCatFeedback(CellIndex index)
    {
        var cell = GetCell(index);
        if (cell != null)
            cell.PlayCatFeedback();
    }

    public void PlayWrongFeedback(CellIndex index)
    {
        var cell = GetCell(index);
        if (cell != null)
            cell.PlayWrongFeedback();
    }

    private void OnCellClicked(CellIndex index)
    {
        CellClicked?.Invoke(index);
    }

    public CellView GetCell(CellIndex index)
    {
        if (cells == null)
            return null;
        if (index.X < 0 || index.X >= width || index.Y < 0 || index.Y >= height)
            return null;

        return cells[index.ToFlatIndex(width)];
    }

    public RectTransform GetCellRect(CellIndex index)
    {
        var cell = GetCell(index);
        return cell != null ? cell.transform as RectTransform : null;
    }

    private void OnCellPointerDown(CellIndex index)
    {
        CellPointerDown?.Invoke(index);
    }

    private void OnCellPointerEntered(CellIndex index)
    {
        CellPointerEntered?.Invoke(index);
    }

    private void OnCellPointerUp(CellIndex index)
    {
        CellPointerUp?.Invoke(index);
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
                cell.PointerDown -= OnCellPointerDown;
                cell.PointerEntered -= OnCellPointerEntered;
                cell.PointerUp -= OnCellPointerUp;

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

    private void OnRectTransformDimensionsChange()
    {
        UpdateCellSize();
    }

    private void UpdateCellSize()
    {
        if (boardRoot == null || grid == null || width <= 0 || height <= 0)
            return;

        var rect = boardRoot.rect;
        var availableWidth = rect.width
                             - grid.padding.horizontal
                             - grid.spacing.x * (width - 1);
        var availableHeight = rect.height
                              - grid.padding.vertical
                              - grid.spacing.y * (height - 1);

        var cellSize = Mathf.Max(0f, Mathf.Min(
            availableWidth / width,
            availableHeight / height));

        grid.cellSize = new Vector2(cellSize, cellSize);
    }

    private static Color GetRegionColor(int regionId)
    {
        var color = RegionColors[Mathf.Abs(regionId) % RegionColors.Length];
        return Color.Lerp(color, Color.white, 0.18f);
    }
}
