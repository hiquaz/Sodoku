using System;
using System.Collections.Generic;
using Meowdoku.Domain;
using Meowdoku.Domain.Commands;

namespace Meowdoku.Application
{
    public sealed class CommandHistory
    {
        private readonly Stack<ICommand> _undoStack = new();
        private readonly Stack<ICommand> _redoStack = new();

        public bool CanUndo => _undoStack.Count > 0;
        public bool CanRedo => _redoStack.Count > 0;
        public CommandType? NextUndoType => _undoStack.Count > 0 ? _undoStack.Peek().Type : (CommandType?)null;
        public CommandType? NextRedoType => _redoStack.Count > 0 ? _redoStack.Peek().Type : (CommandType?)null;

        public void Execute(ICommand command, BoardState state)
        {
            //ArgumentNullException.ThrowIfNull(command);
            //ArgumentNullException.ThrowIfNull(state);

            command.Execute(state);
            RecordExecuted(command);
        }

        public void RecordExecuted(ICommand command)
        {
            //ArgumentNullException.ThrowIfNull(command);

            _undoStack.Push(command);
            _redoStack.Clear();
        }

        public bool TryUndo(BoardState state)
        {
            //ArgumentNullException.ThrowIfNull(state);

            if (_undoStack.Count == 0)
                return false;

            var command = _undoStack.Pop();
            command.Undo(state);
            _redoStack.Push(command);
            return true;
        }

        public bool TryRedo(BoardState state)
        {
            // ArgumentNullException.Th(state);

            if (_redoStack.Count == 0)
                return false;

            var command = _redoStack.Pop();
            command.Execute(state);
            _undoStack.Push(command);
            return true;
        }

        public void Clear()
        {
            _undoStack.Clear();
            _redoStack.Clear();
        }
    }

}

