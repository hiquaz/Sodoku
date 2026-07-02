using Meowdoku.Application;
using Meowdoku.Domain;
using Meowdoku.Domain.Rules;
using UnityEngine;

public class GameBootstrap : MonoBehaviour
{
    [SerializeField]
    private BoardPresenter boardPresenter;
    [SerializeField]
    private LevelAsset levelAsset;

    private void Awake()
    {
        var levelData = CreateLevelData();
        var session = CreatePuzzleSession(levelData);

        boardPresenter.Initialize(session);
    }

    private LevelData CreateLevelData()
    {
        return new LevelData(
            levelAsset.width,
            levelAsset.height,
            levelAsset.regions);
    }

    private PuzzleSession CreatePuzzleSession(LevelData level)
    {
        var rules = new IRule[]
        {
            new RowRule(),
            new ColumnRule(),
            new RegionRule(),
            new AdjacentRule()
        };

        var ruleEngine = new RuleEngine(rules);

        var history = new CommandHistory();

        var validator = new PlacementValidator(rules);

        return new PuzzleSession(level, validator, ruleEngine);
    }
}