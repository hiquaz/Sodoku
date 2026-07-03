using System;
using System.Collections.Generic;

namespace Meowdoku.Application
{
    public sealed class LevelValidationResult
    {
        public bool IsValid => Errors.Count == 0;
        public IReadOnlyList<string> Errors { get; }

        public LevelValidationResult(IReadOnlyList<string> errors)
        {
            Errors = errors ?? throw new ArgumentNullException(nameof(errors));
        }
    }
}
