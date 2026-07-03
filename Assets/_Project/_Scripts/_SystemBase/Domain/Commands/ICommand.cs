namespace Meowdoku.Domain.Commands
{
    public interface ICommand
    {
        CommandType Type { get; }
        void Execute(BoardState state);
        void Undo(BoardState state);
    }

}

