using System;
using System.Collections.Generic;

namespace Meowdoku.Domain.Commands
{
    public sealed class BatchCommand : ICommand
    {
        private readonly IReadOnlyList<ICommand> _commands;

        public CommandType Type => CommandType.Batch;

        public BatchCommand(IReadOnlyList<ICommand> commands)
        {
            _commands = commands ?? throw new ArgumentNullException(nameof(commands));
            if (_commands.Count == 0)
                throw new ArgumentException("Batch command must contain at least one command.", nameof(commands));
        }

        public void Execute(BoardState state)
        {
            for (var i = 0; i < _commands.Count; i++)
                _commands[i].Execute(state);
        }

        public void Undo(BoardState state)
        {
            for (var i = _commands.Count - 1; i >= 0; i--)
                _commands[i].Undo(state);
        }
    }
}
