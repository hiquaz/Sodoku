#if UNITY_EDITOR
using System;
using System.Collections.Generic;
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
    private const string BalancedReportPath = LevelFolder + "/Balanced50Report.csv";
    private const int AdditionalLevelCount = 10;
    private static readonly int[] DifficultyTargets = { 2, 3, 4, 5, 7, 9, 12, 15, 19, 24 };

    private readonly struct LevelSpec
    {
        public readonly int Size;
        public readonly int CatCount;
        public readonly int TargetDifficulty;

        public LevelSpec(int size, int catCount, int targetDifficulty)
        {
            Size = size;
            CatCount = catCount;
            TargetDifficulty = targetDifficulty;
        }
    }

    private sealed class GeneratedLevel
    {
        public LevelSpec Spec;
        public PuzzleDefinition Puzzle;
        public DifficultyRating Rating;
    }

    [MenuItem("Meowdoku/Content/Generate Balanced 50 Levels")]
    public static void GenerateBalanced50Levels()
    {
        Directory.CreateDirectory(LevelFolder);
        var generator = new DifficultyScoreLevelGenerator(
            new DemoLevelGenerator(),
            new PuzzleDifficultyRater(new PuzzleSolutionCounter()));
        var validator = new LevelValidator(new RuleEngine(PuzzleSessionFactory.DefaultRules().ToArray()));
        var specs = BuildBalancedSpecs();
        var generated = new List<GeneratedLevel>(specs.Count);

        for (var i = 0; i < specs.Count; i++)
        {
            var spec = specs[i];
            var request = new LevelGenerationRequest(
                spec.Size, spec.Size, spec.CatCount,
                seed: 20260902 + i * 1000003,
                maxAttempts: 2500,
                difficultyScore: spec.TargetDifficulty);
            var result = generator.Generate(request);
            if (!result.Success)
                throw new InvalidOperationException($"Balanced level {i + 1}: {result.Error}");

            var validation = validator.Validate(result.PuzzleDefinition, spec.CatCount);
            if (!validation.IsValid)
                throw new InvalidOperationException($"Balanced level {i + 1}: {string.Join("; ", validation.Errors)}");

            generated.Add(new GeneratedLevel { Spec = spec, Puzzle = result.PuzzleDefinition, Rating = result.DifficultyRating });
        }

        generated = generated
            .OrderBy(entry => entry.Rating.Score)
            .ThenBy(entry => entry.Rating.SearchRequired)
            .ThenBy(entry => entry.Spec.Size)
            .ToList();

        var report = new System.Text.StringBuilder();
        report.AppendLine("Level,Size,Cats,TargetScore,ActualScore,Difficulty,SearchRequired");
        for (var i = 0; i < generated.Count; i++)
        {
            var levelNumber = i + 1;
            var entry = generated[i];
            var path = GetBalancedLevelPath(levelNumber);
            var asset = AssetDatabase.LoadAssetAtPath<LevelAsset>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<LevelAsset>();
                AssetDatabase.CreateAsset(asset, path);
            }

            ApplyBalanced(asset, entry.Puzzle, levelNumber);
            EditorUtility.SetDirty(asset);
            report.AppendLine($"{levelNumber},{entry.Spec.Size}x{entry.Spec.Size},{entry.Spec.CatCount},{entry.Spec.TargetDifficulty},{entry.Rating.Score},{entry.Rating.Level},{entry.Rating.SearchRequired}");
        }

        File.WriteAllText(BalancedReportPath, report.ToString());
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Generated and validated 50 balanced levels (38 boards are 8x8). See Balanced50Report.csv for ratings.");
    }

    public static void GenerateBalanced50FromCommandLine()
    {
        try { GenerateBalanced50Levels(); }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            EditorApplication.Exit(1);
        }
    }

    private static List<LevelSpec> BuildBalancedSpecs()
    {
        var specs = new List<LevelSpec>(50);
        AddTier(specs, 5, 5, 4, 2, 5);
        AddTier(specs, 6, 6, 4, 4, 8);
        AddTier(specs, 7, 7, 4, 6, 11);
        AddTier(specs, 8, 8, 38, 8, 24);
        return specs;
    }

    private static void AddTier(List<LevelSpec> specs, int size, int catCount, int count, int minScore, int maxScore)
    {
        for (var i = 0; i < count; i++)
        {
            var t = count <= 1 ? 0f : i / (float)(count - 1);
            specs.Add(new LevelSpec(size, catCount, Mathf.RoundToInt(Mathf.Lerp(minScore, maxScore, t))));
        }
    }

    private static string GetBalancedLevelPath(int levelNumber)
        => levelNumber == 1 ? $"{LevelFolder}/Level 0.asset"
            : levelNumber == 2 ? $"{LevelFolder}/Level 1.asset"
            : $"{LevelFolder}/Level {levelNumber - 1:00}.asset";

    private static void ApplyBalanced(LevelAsset asset, PuzzleDefinition puzzle, int levelNumber)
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

        var maxBaseScore = puzzle.Solution.CatPositions.Count * 100 + 500;
        asset.scoring = new GameplayScoringConfig
        {
            BaseCatScore = 100,
            ComboBonusStep = 35,
            ComboWindowSeconds = Mathf.Lerp(4.5f, 2.6f, (levelNumber - 1) / 49f),
            TargetTimeSeconds = Mathf.Lerp(70f, 190f, (levelNumber - 1) / 49f),
            MaxTimeBonus = 500,
            OneStarScore = Mathf.RoundToInt(maxBaseScore * 0.42f),
            TwoStarScore = Mathf.RoundToInt(maxBaseScore * 0.66f),
            ThreeStarScore = Mathf.RoundToInt(maxBaseScore * 0.84f),
            MaxMistakes = 3
        };
    }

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
