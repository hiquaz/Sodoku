using Meowdoku.Application;
using Meowdoku.Domain;
using Meowdoku.Domain.Rules;
using NUnit.Framework;

namespace Meowdoku.Tests
{
    public class PuzzleSessionTests
{
    [Test]
    public void TryPlaceCat_Succeeds_OnEmptyCell()
    {
        var level = CreateLevel(3, 3);
        var session = PuzzleSessionFactory.Create(level);

        var result = session.TryPlaceCat(1, 1);

        Assert.That(result, Is.EqualTo(MoveResult.Success));
        Assert.That(session.State.GetCell(1, 1), Is.EqualTo(CellState.Cat));
    }

    [Test]
    public void TryPlaceCat_Rejects_WhenRowAlreadyHasCat()
    {
        var level = CreateLevel(3, 3);
        var session = PuzzleSessionFactory.Create(level);

        session.TryPlaceCat(0, 0);
        var result = session.TryPlaceCat(2, 0);

        Assert.That(result, Is.EqualTo(MoveResult.InvalidPlacement));
        Assert.That(session.State.GetCell(2, 0), Is.EqualTo(CellState.Empty));
    }

    [Test]
    public void TryPlaceCat_OverwritesCross()
    {
        var level = CreateLevel(3, 3);
        var session = PuzzleSessionFactory.Create(level);

        session.TryToggleCross(1, 2);
        var result = session.TryPlaceCat(1, 2);

        Assert.That(result, Is.EqualTo(MoveResult.Success));
        Assert.That(session.State.GetCell(1, 2), Is.EqualTo(CellState.Cat));
    }

    [Test]
    public void TryToggleCross_TogglesEmptyAndCross()
    {
        var level = CreateLevel(3, 3);
        var session = PuzzleSessionFactory.Create(level);

        Assert.That(session.TryToggleCross(0, 1), Is.EqualTo(MoveResult.Success));
        Assert.That(session.State.GetCell(0, 1), Is.EqualTo(CellState.Cross));

        Assert.That(session.TryToggleCross(0, 1), Is.EqualTo(MoveResult.Success));
        Assert.That(session.State.GetCell(0, 1), Is.EqualTo(CellState.Empty));
    }

    [Test]
    public void TryToggleCross_Rejects_OnCatCell()
    {
        var level = CreateLevel(3, 3);
        var session = PuzzleSessionFactory.Create(level);

        session.TryPlaceCat(2, 2);

        Assert.That(session.TryToggleCross(2, 2), Is.EqualTo(MoveResult.CannotMarkCrossOnCat));
    }

    [Test]
    public void TryUndo_RestoresPreviousState()
    {
        var level = CreateLevel(3, 3);
        var session = PuzzleSessionFactory.Create(level);

        session.TryPlaceCat(0, 0);
        session.TryUndo();

        Assert.That(session.State.GetCell(0, 0), Is.EqualTo(CellState.Empty));
        Assert.That(session.History.CanRedo, Is.True);
    }

    [Test]
    public void TryRedo_ReappliesUndoneCommand()
    {
        var level = CreateLevel(3, 3);
        var session = PuzzleSessionFactory.Create(level);

        session.TryPlaceCat(0, 0);
        session.TryUndo();
        session.TryRedo();

        Assert.That(session.State.GetCell(0, 0), Is.EqualTo(CellState.Cat));
    }

    [Test]
    public void EvaluateRules_ReportsDuplicateInRow()
    {
        var level = CreateLevel(3, 3);
        var state = new BoardState(3, 3);
        state.SetCell(0, 0, CellState.Cat);
        state.SetCell(2, 0, CellState.Cat);

        var rule = new RowRule();
        var result = rule.Evaluate(level, state);

        Assert.That(result.HasErrors, Is.True);
        Assert.That(result.Violations, Has.Count.GreaterThan(0));
        Assert.That(result.Violations[0].Kind, Is.EqualTo(ViolationKind.DuplicateInRow));
    }

    [Test]
    public void IsWin_ReturnsTrue_WhenEachRowHasExactlyOneCat()
    {
        var level = CreateLevel(3, 3);
        var session = PuzzleSessionFactory.Create(level);

        session.TryPlaceCat(0, 0);
        session.TryPlaceCat(1, 1);
        session.TryPlaceCat(2, 2);

        Assert.That(session.IsWin(), Is.True);
    }

    [Test]
    public void TryPlaceCat_ReturnsOutOfBounds_OutsideLevel()
    {
        var level = CreateLevel(3, 3);
        var session = PuzzleSessionFactory.Create(level);

        Assert.That(session.TryPlaceCat(-1, 0), Is.EqualTo(MoveResult.OutOfBounds));
        Assert.That(session.TryPlaceCat(3, 0), Is.EqualTo(MoveResult.OutOfBounds));
    }

    private static LevelData CreateLevel(int width, int height)
    {
        var regionIds = new int[width * height];
        for (var i = 0; i < regionIds.Length; i++)
            regionIds[i] = i;

        return new LevelData(width, height, regionIds);
    }
}

}

