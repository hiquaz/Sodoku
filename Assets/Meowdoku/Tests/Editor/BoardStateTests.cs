using Meowdoku.Domain;
using NUnit.Framework;

namespace Meowdoku.Tests
{
    public class BoardStateTests
    {
        [Test]
        public void Clone_ProducesIndependentCopy()
        {
            var state = new BoardState(2, 2);
            state.SetCell(0, 0, CellState.Cat);

            var clone = state.Clone();
            clone.SetCell(0, 0, CellState.Cross);

            Assert.That(state.GetCell(0, 0), Is.EqualTo(CellState.Cat));
            Assert.That(clone.GetCell(0, 0), Is.EqualTo(CellState.Cross));
        }

        [Test]
        public void CountCells_ReturnsCorrectCount()
        {
            var state = new BoardState(3, 3);
            state.SetCell(0, 0, CellState.Cat);
            state.SetCell(1, 1, CellState.Cross);
            state.SetCell(2, 2, CellState.Cross);

            Assert.That(state.CountCells(CellState.Cat), Is.EqualTo(1));
            Assert.That(state.CountCells(CellState.Cross), Is.EqualTo(2));
        }
    }

}

