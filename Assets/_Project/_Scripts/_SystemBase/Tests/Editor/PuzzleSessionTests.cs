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
    public void TrySetCrossBatch_AddsCrosses_AndUndoesAsSingleCommand()
    {
        var level = CreateLevel(3, 3);
        var session = PuzzleSessionFactory.Create(level);

        var result = session.TrySetCrossBatch(new[]
        {
            new CellIndex(0, 0),
            new CellIndex(1, 0),
            new CellIndex(2, 0)
        }, CrossMarkMode.AddCross);

        Assert.That(result, Is.EqualTo(MoveResult.Success));
        Assert.That(session.State.GetCell(0, 0), Is.EqualTo(CellState.Cross));
        Assert.That(session.State.GetCell(1, 0), Is.EqualTo(CellState.Cross));
        Assert.That(session.State.GetCell(2, 0), Is.EqualTo(CellState.Cross));

        session.TryUndo();

        Assert.That(session.State.GetCell(0, 0), Is.EqualTo(CellState.Empty));
        Assert.That(session.State.GetCell(1, 0), Is.EqualTo(CellState.Empty));
        Assert.That(session.State.GetCell(2, 0), Is.EqualTo(CellState.Empty));
    }

    [Test]
    public void TrySetCrossBatch_RemovesCrosses()
    {
        var level = CreateLevel(3, 3);
        var session = PuzzleSessionFactory.Create(level);

        session.TrySetCrossBatch(new[]
        {
            new CellIndex(0, 0),
            new CellIndex(1, 0)
        }, CrossMarkMode.AddCross);

        var result = session.TrySetCrossBatch(new[]
        {
            new CellIndex(0, 0),
            new CellIndex(1, 0)
        }, CrossMarkMode.RemoveCross);

        Assert.That(result, Is.EqualTo(MoveResult.Success));
        Assert.That(session.State.GetCell(0, 0), Is.EqualTo(CellState.Empty));
        Assert.That(session.State.GetCell(1, 0), Is.EqualTo(CellState.Empty));
    }

    [Test]
    public void CrossBatchTransaction_AppliesImmediately_AndCommitsSingleUndo()
    {
        var level = CreateLevel(3, 3);
        var session = PuzzleSessionFactory.Create(level);

        session.BeginCrossBatch(CrossMarkMode.AddCross);

        Assert.That(session.TryApplyCrossInActiveBatch(new CellIndex(0, 0)), Is.EqualTo(MoveResult.Success));
        Assert.That(session.State.GetCell(0, 0), Is.EqualTo(CellState.Cross));

        Assert.That(session.TryApplyCrossInActiveBatch(new CellIndex(1, 0)), Is.EqualTo(MoveResult.Success));
        Assert.That(session.State.GetCell(1, 0), Is.EqualTo(CellState.Cross));

        Assert.That(session.CommitCrossBatch(), Is.EqualTo(MoveResult.Success));

        session.TryUndo();

        Assert.That(session.State.GetCell(0, 0), Is.EqualTo(CellState.Empty));
        Assert.That(session.State.GetCell(1, 0), Is.EqualTo(CellState.Empty));
    }

    [Test]
    public void TryCheckCell_RevealsCat_WhenCellIsInSolution()
    {
        var level = CreateLevel(3, 3);
        var solution = new LevelSolution(3, 3, new[] { new CellIndex(1, 1) });
        var session = PuzzleSessionFactory.Create(new PuzzleDefinition(level, solution));

        var result = session.TryCheckCell(1, 1);

        Assert.That(result, Is.EqualTo(CellCheckResult.CorrectCat));
        Assert.That(session.State.GetCell(1, 1), Is.EqualTo(CellState.Cat));
    }

    [Test]
    public void TryCheckCell_MarksCross_WhenCellIsNotInSolution()
    {
        var level = CreateLevel(3, 3);
        var solution = new LevelSolution(3, 3, new[] { new CellIndex(1, 1) });
        var session = PuzzleSessionFactory.Create(new PuzzleDefinition(level, solution));

        var result = session.TryCheckCell(0, 0);

        Assert.That(result, Is.EqualTo(CellCheckResult.WrongCell));
        Assert.That(session.State.GetCell(0, 0), Is.EqualTo(CellState.Cross));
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
    public void RowRule_DoesNotRequireEveryRowToHaveCat()
    {
        var level = CreateLevel(3, 3);
        var state = new BoardState(3, 3);

        var result = new RowRule().Evaluate(level, state);

        Assert.That(result.Violations, Is.Empty);
    }

    [Test]
    public void ColumnRule_DoesNotRequireEveryColumnToHaveCat()
    {
        var level = CreateLevel(3, 3);
        var state = new BoardState(3, 3);

        var result = new ColumnRule().Evaluate(level, state);

        Assert.That(result.Violations, Is.Empty);
    }

    [Test]
    public void IsWin_ReturnsTrue_WhenDefaultRulesAreSatisfied()
    {
        var level = CreateLevel(4, 4);
        var session = PuzzleSessionFactory.Create(level);

        session.TryPlaceCat(1, 0);
        session.TryPlaceCat(3, 1);
        session.TryPlaceCat(0, 2);
        session.TryPlaceCat(2, 3);

        Assert.That(session.IsWin(), Is.True);
    }

    [Test]
    public void IsWin_UsesStoredSolution_WhenPuzzleDefinitionIsProvided()
    {
        var level = CreateLevel(4, 4);
        var solution = new LevelSolution(4, 4, new[]
        {
            new CellIndex(1, 0),
            new CellIndex(3, 1),
            new CellIndex(0, 2),
            new CellIndex(2, 3)
        });
        var session = PuzzleSessionFactory.Create(new PuzzleDefinition(level, solution));

        session.TryPlaceCat(1, 0);
        session.TryPlaceCat(3, 1);
        session.TryPlaceCat(0, 2);

        Assert.That(session.IsWin(), Is.False);

        session.TryPlaceCat(2, 3);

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
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
                regionIds[y * width + x] = y;
        }

        return new LevelData(width, height, regionIds);
    }
}

}

