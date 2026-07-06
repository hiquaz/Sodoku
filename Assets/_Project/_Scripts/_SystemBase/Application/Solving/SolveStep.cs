using Meowdoku.Domain;

namespace Meowdoku.Application.Solving
{
    public readonly struct SolveStep
    {
        public SolveTechnique Technique { get; }
        public int RegionId { get; }
        public CellIndex Cell { get; }
        public string Message { get; }

        public SolveStep(SolveTechnique technique, int regionId, CellIndex cell, string message)
        {
            Technique = technique;
            RegionId = regionId;
            Cell = cell;
            Message = message;
        }
    }
}
