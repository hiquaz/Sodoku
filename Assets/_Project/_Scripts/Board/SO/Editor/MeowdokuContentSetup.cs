#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using Meowdoku.Application;
using Meowdoku.Application.Generation;
using Meowdoku.Application.Solving;
using Meowdoku.Domain;
using UnityEditor;
using UnityEngine;

public static class MeowdokuContentSetup
{
    private const string LevelFolder = "Assets/_Project/Resources/LevelData";
    private const int AdditionalLevelCount = 10;
    private static readonly int[] DifficultyTargets = { 2, 3, 4, 5, 7, 9, 12, 15, 19, 24 };

    [MenuItem("Meowdoku/Content/Generate And Validate 10 Levels")]
    public static void GenerateAndValidateLevels()
    {
        Directory.CreateDirectory(LevelFolder);
        var generator = new DifficultyScoreLevelGenerator(
            new DemoLevelGenerator(),
            new PuzzleDifficultyRater(new PuzzleSolutionCounter()));
        var validator = new LevelValidator(new RuleEngine(PuzzleSessionFactory.DefaultRules().ToArray()));

        GenerateAsset(generator, validator, 1, 1, 1, "Assets/_Project/Resources/LevelData/Level 1.asset");

        for (var i = 0; i < AdditionalLevelCount; i++)
        {
            var levelNumber = i + 2;
            var path = $"{LevelFolder}/Level {levelNumber:00}.asset";
            GenerateAsset(generator, validator, levelNumber, DifficultyTargets[i], i + 2, path);
        }

        ConfigureExistingLevel("Assets/_Project/Resources/LevelData/Level 0.asset", 0);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Meowdoku content setup complete: 10 generated levels validated and saved.");
    }

    private static void GenerateAsset(
        DifficultyScoreLevelGenerator generator,
        LevelValidator validator,
        int levelNumber,
        int targetDifficulty,
        int seedOffset,
        string path)
    {
        var request = new LevelGenerationRequest(
            5, 5, 5,
            seed: 20260806 + seedOffset * 1009,
            maxAttempts: 1500,
            difficultyScore: targetDifficulty);
        var result = generator.Generate(request);
        if (!result.Success)
            throw new InvalidOperationException($"Level {levelNumber}: {result.Error}");
        if (result.DifficultyRating == null || !result.DifficultyRating.HasUniqueSolution)
            throw new InvalidOperationException($"Level {levelNumber} does not have a unique solution.");

        var validation = validator.Validate(result.PuzzleDefinition, 5);
        if (!validation.IsValid)
            throw new InvalidOperationException($"Level {levelNumber}: {string.Join("; ", validation.Errors)}");

        var asset = AssetDatabase.LoadAssetAtPath<LevelAsset>(path);
        if (asset == null)
        {
            asset = ScriptableObject.CreateInstance<LevelAsset>();
            AssetDatabase.CreateAsset(asset, path);
        }

        Apply(asset, result.PuzzleDefinition, levelNumber, seedOffset);
        EditorUtility.SetDirty(asset);
    }

    public static void GenerateFromCommandLine()
    {
        try
        {
            GenerateAndValidateLevels();
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            EditorApplication.Exit(1);
        }
    }

    private static void Apply(LevelAsset asset, PuzzleDefinition puzzle, int levelNumber, int difficultyIndex)
    {
        asset.levelID = $"level-{levelNumber:00}";
        asset.width = puzzle.Level.Width;
        asset.height = puzzle.Level.Height;
        var count = asset.width * asset.height;
        asset.cells = new LevelCellData[count];
        asset.regions = new int[count];
        for (var index = 0; index < count; index++)
        {
            var regionId = puzzle.Level.RegionIds[index];
            asset.cells[index] = new LevelCellData { regionId = regionId };
            asset.regions[index] = regionId;
        }
        foreach (var cat in puzzle.Solution.CatPositions)
            asset.cells[cat.ToFlatIndex(asset.width)].hasCat = true;

        asset.scoring = CreateScoring(difficultyIndex);
    }

    private static void ConfigureExistingLevel(string path, int difficultyIndex)
    {
        var asset = AssetDatabase.LoadAssetAtPath<LevelAsset>(path);
        if (asset == null) return;
        asset.levelID = $"level-{difficultyIndex:00}";
        asset.scoring = CreateScoring(difficultyIndex);
        EditorUtility.SetDirty(asset);
    }

    private static GameplayScoringConfig CreateScoring(int difficultyIndex)
    {
        var targetTime = Mathf.Max(45f, 95f - difficultyIndex * 4f);
        return new GameplayScoringConfig
        {
            BaseCatScore = 100,
            ComboBonusStep = 35,
            WrongPickPenalty = 75,
            ComboWindowSeconds = Mathf.Max(2.5f, 4.5f - difficultyIndex * 0.12f),
            TargetTimeSeconds = targetTime,
            MaxTimeBonus = 500,
            OneStarScore = 450,
            TwoStarScore = 725,
            ThreeStarScore = 1000,
            MaxMistakes = 3
        };
    }
}
#endif
