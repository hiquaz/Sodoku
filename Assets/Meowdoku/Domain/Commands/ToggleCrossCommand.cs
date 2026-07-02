namespace Meowdoku.Domain.Commands
{
    public sealed class ToggleCrossCommand : ICommand
    {
        private readonly int _x;
        private readonly int _y;
        private CellState _previousState;

        public CommandType Type => CommandType.ToggleCross;

        public ToggleCrossCommand(int x, int y)
        {
            _x = x;
            _y = y;
        }

        public void Execute(BoardState state)
        {
            _previousState = state.GetCell(_x, _y);

            state.SetCell(
                _x,
                _y,
                _previousState == CellState.Cross ? CellState.Empty : CellState.Cross);
        }

        public void Undo(BoardState state)
            => state.SetCell(_x, _y, _previousState);
    }

}

