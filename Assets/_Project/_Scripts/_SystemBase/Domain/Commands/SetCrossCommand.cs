namespace Meowdoku.Domain.Commands
{
    public sealed class SetCrossCommand : ICommand
    {
        private readonly int _x;
        private readonly int _y;
        private readonly CellState _targetState;
        private CellState _previousState;

        public CommandType Type => CommandType.SetCross;

        public SetCrossCommand(int x, int y, CrossMarkMode mode)
        {
            _x = x;
            _y = y;
            _targetState = mode == CrossMarkMode.AddCross
                ? CellState.Cross
                : CellState.Empty;
        }

        public void Execute(BoardState state)
        {
            _previousState = state.GetCell(_x, _y);
            state.SetCell(_x, _y, _targetState);
        }

        public void Undo(BoardState state)
            => state.SetCell(_x, _y, _previousState);
    }
}
