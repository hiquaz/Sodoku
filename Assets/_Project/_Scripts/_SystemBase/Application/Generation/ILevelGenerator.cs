namespace Meowdoku.Application.Generation
{
    public interface ILevelGenerator
    {
        LevelGenerationResult Generate(LevelGenerationRequest request);
    }
}
