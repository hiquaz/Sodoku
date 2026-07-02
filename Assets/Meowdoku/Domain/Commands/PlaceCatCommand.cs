namespace Meowdoku.Domain.Commands
{
    public sealed class PlaceCatCommand : ICommand
    {
        private readonly int _x;
        private readonly int _y;
        private CellState _previousState;

        public CommandType Type => CommandType.PlaceCat;

        public PlaceCatCommand(int x, int y)
        {
            _x = x;
            _y = y;
        }

        public void Execute(BoardState state)
        {
            _previousState = state.GetCell(_x, _y);
            state.SetCell(_x, _y, CellState.Cat);
        }

        public void Undo(BoardState state)
            => state.SetCell(_x, _y, _previousState);
    }

}

