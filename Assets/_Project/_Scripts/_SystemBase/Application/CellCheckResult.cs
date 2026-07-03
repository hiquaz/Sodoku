namespace Meowdoku.Application
{
    public enum CellCheckResult
    {
        CorrectCat = 0,
        WrongCell = 1,
        AlreadyRevealedCat = 2,
        OutOfBounds = 3,
        NoSolution = 4
    }
}
