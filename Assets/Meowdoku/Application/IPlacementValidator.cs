using Meowdoku.Domain;

namespace Meowdoku.Application
{
    public interface IPlacementValidator
    {
        bool CanPlaceCat(LevelData level, BoardState state, int x, int y);
        bool CanToggleCross(LevelData level, BoardState state, int x, int y);
    }

}

