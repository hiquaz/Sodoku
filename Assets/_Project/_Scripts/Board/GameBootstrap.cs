using Meowdoku.Application;
using UnityEngine;

public class GameBootstrap : MonoBehaviour
{
    [SerializeField]
    private BoardPresenter boardPresenter;
    [SerializeField]
    private LevelAsset levelAsset;

    private void Awake()
    {
        var puzzleDefinition = LevelAssetConverter.ToPuzzleDefinition(levelAsset);
        ValidatePuzzleDefinition(puzzleDefinition);

        var session = PuzzleSessionFactory.Create(puzzleDefinition);

        boardPresenter.Initialize(session);
    }

    private static void ValidatePuzzleDefinition(Meowdoku.Domain.PuzzleDefinition puzzleDefinition)
    {
        var rules = System.Linq.Enumerable.ToArray(PuzzleSessionFactory.DefaultRules());
        var ruleEngine = new RuleEngine(rules);
        var validator = new LevelValidator(ruleEngine);
        var result = validator.Validate(puzzleDefinition);

        if (result.IsValid)
            return;

        Debug.LogWarning($"Level validation found {result.Errors.Count} issue(s):\n{string.Join("\n", result.Errors)}");
    }
}
