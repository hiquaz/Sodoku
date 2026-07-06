using Meowdoku.Domain;

namespace Meowdoku.Application.Generation
{
    public sealed class LevelGenerationResult
    {
        public bool Success => PuzzleDefinition != null;
        public PuzzleDefinition PuzzleDefinition { get; }
        public string Error { get; }

        private LevelGenerationResult(PuzzleDefinition puzzleDefinition, string error)
        {
            PuzzleDefinition = puzzleDefinition;
            Error = error;
        }

        public static LevelGenerationResult Succeeded(PuzzleDefinition puzzleDefinition)
            => new LevelGenerationResult(puzzleDefinition, string.Empty);

        public static LevelGenerationResult Failed(string error)
            => new LevelGenerationResult(null, error);
    }
}
