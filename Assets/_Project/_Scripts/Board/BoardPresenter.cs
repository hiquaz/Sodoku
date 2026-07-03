using Meowdoku.Application;
using Meowdoku.Domain;
using UnityEngine;

public class BoardPresenter : MonoBehaviour
{
    [SerializeField]
    private BoardView boardView;

    private PuzzleSession session;

    public void Initialize(PuzzleSession puzzleSession)
    {
        if (puzzleSession == null)
            throw new System.ArgumentNullException(nameof(puzzleSession));
        if (boardView == null)
            throw new System.InvalidOperationException("BoardView reference is missing.");

        if (session != null)
            boardView.CellClicked -= OnCellClicked;

        session = puzzleSession;
        boardView.Initialize(session.Level);

        boardView.CellClicked += OnCellClicked;

        RefreshBoard();
    }

    private void OnDestroy()
    {
        if (boardView != null)
            boardView.CellClicked -= OnCellClicked;
    }

    private void OnCellClicked(CellIndex index)
    {
        var result = session.TryPlaceCat(index.X, index.Y);

        if (result != MoveResult.Success)
            return;

        RefreshBoard();

        if (session.IsWin())
        {
            Debug.Log("WIN");
        }
    }

    private void RefreshBoard()
    {
        boardView.Refresh(session.State);
    }
}
