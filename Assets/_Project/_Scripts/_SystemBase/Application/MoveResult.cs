namespace Meowdoku.Application
{
    public enum MoveResult
    {
        Success = 0,
        OutOfBounds = 1,
        CellAlreadyHasCat = 2,
        CannotMarkCrossOnCat = 3,
        InvalidPlacement = 4,
        NothingToUndo = 5,
        NothingToRedo = 6,
        NothingChanged = 7
    }

}

