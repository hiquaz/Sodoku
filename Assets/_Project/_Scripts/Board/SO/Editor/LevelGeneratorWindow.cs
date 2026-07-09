using System;
using System.Collections.Generic;
using Meowdoku.Application.Generation;
using Meowdoku.Application.Solving;
using Meowdoku.Domain;
using UnityEditor;
using UnityEngine;

public sealed class LevelGeneratorWindow : EditorWindow
{
    private const float CellSize = 28f;
    private const float CellGap = 2f;

    private static readonly Color[] RegionPalette =
    {
        new Color(0.93f, 0.30f, 0.28f),
        new Color(0.26f, 0.55f, 0.96f),
        new Color(0.24f, 0.72f, 0.42f),
        new Color(0.96f, 0.73f, 0.22f),
        new Color(0.66f, 0.42f, 0.93f),
        new Color(0.16f, 0.75f, 0.76f),
        new Color(0.95f, 0.49f, 0.20f),
        new Color(0.92f, 0.38f, 0.67f),
        new Color(0.55f, 0.70f, 0.27f),
        new Color(0.55f, 0.55f, 0.60f)
    };

    private readonly List<GeneratedEntry> generatedEntries = new List<GeneratedEntry>();

    private LevelAsset targetAsset;
    private Vector2 scrollPosition;
    private Vector2 previewScrollPosition;
    private int width = 5;
    private int height = 5;
    private int catCount = 5;
    private int difficultyScore = 5;
    private int levelCount = 10;
    private int maxAttempts = 5000;
    private bool autoFitCatCount = true;
    private int selectedIndex = -1;

    [MenuItem("Tools/Meowdoku/Level Generator")]
    public static void Open()
    {
        GetWindow<LevelGeneratorWindow>("Level Generator");
    }

    private void OnGUI()
    {
        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

        DrawInput();
        DrawActions();
        DrawResults();
        DrawPreview();

        EditorGUILayout.EndScrollView();
    }

    private void DrawInput()
    {
        EditorGUILayout.LabelField("Generator", EditorStyles.boldLabel);
        targetAsset = (LevelAsset)EditorGUILayout.ObjectField("Target Asset", targetAsset, typeof(LevelAsset), false);

        using (new EditorGUILayout.HorizontalScope())
        {
            width = Mathf.Max(1, EditorGUILayout.IntField("Width", width));
            height = Mathf.Max(1, EditorGUILayout.IntField("Height", height));
        }

        catCount = Mathf.Max(1, EditorGUILayout.IntField("Cat Count", catCount));

        using (new EditorGUILayout.HorizontalScope())
        {
            difficultyScore = Mathf.Max(1, EditorGUILayout.IntField("Difficulty Score", difficultyScore));
            levelCount = Mathf.Max(1, EditorGUILayout.IntField("Level Count", levelCount));
        }

        maxAttempts = Mathf.Max(1, EditorGUILayout.IntField("Max Attempts Per Level", maxAttempts));
        autoFitCatCount = EditorGUILayout.Toggle("Auto Fit Cat Count", autoFitCatCount);
        EditorGUILayout.HelpBox(
            "Generate Many creates Level Count levels near one target difficulty score. Randomness uses current time internally.",
            MessageType.Info);
    }

    private void DrawActions()
    {
        EditorGUILayout.Space(8f);
        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("Generate One"))
                GenerateOne();

            if (GUILayout.Button("Generate Many"))
                GenerateMany();
        }

        using (new EditorGUILayout.HorizontalScope())
        {
            GUI.enabled = selectedIndex >= 0
                          && selectedIndex < generatedEntries.Count
                          && generatedEntries[selectedIndex].Result.Success;
            if (GUILayout.Button("Apply Selected To Asset"))
                ApplySelectedToAsset();
            GUI.enabled = true;

            if (GUILayout.Button("Clear Results"))
            {
                generatedEntries.Clear();
                selectedIndex = -1;
            }
        }
    }

    private void GenerateOne()
    {
        generatedEntries.Clear();
        selectedIndex = -1;

        var generator = CreateGenerator();
        var request = new LevelGenerationRequest(width, height, catCount, 0, maxAttempts, difficultyScore);
        var result = autoFitCatCount ? generator.GenerateWithFlexibleCatCount(request) : generator.Generate(request);
        generatedEntries.Add(new GeneratedEntry(difficultyScore, result));
        selectedIndex = 0;
    }

    private void GenerateMany()
    {
        generatedEntries.Clear();
        selectedIndex = -1;

        var generator = CreateGenerator();
        var results = autoFitCatCount
            ? generator.GenerateManyWithFlexibleCatCount(width, height, catCount, difficultyScore, levelCount, maxAttempts)
            : generator.GenerateMany(width, height, catCount, difficultyScore, levelCount, maxAttempts);

        for (var i = 0; i < results.Count; i++)
            generatedEntries.Add(new GeneratedEntry(difficultyScore, results[i]));

        if (generatedEntries.Count > 0)
            selectedIndex = 0;
    }

    private void DrawResults()
    {
        EditorGUILayout.Space(8f);
        EditorGUILayout.LabelField("Results", EditorStyles.boldLabel);

        if (generatedEntries.Count == 0)
        {
            EditorGUILayout.HelpBox("No generated levels yet.", MessageType.None);
            return;
        }

        for (var i = 0; i < generatedEntries.Count; i++)
        {
            var entry = generatedEntries[i];
            using (new EditorGUILayout.HorizontalScope())
            {
                var selected = selectedIndex == i;
                if (GUILayout.Toggle(selected, string.Empty, GUILayout.Width(20f)) && !selected)
                    selectedIndex = i;

                if (!entry.Result.Success)
                {
                    EditorGUILayout.LabelField($"Target {entry.TargetScore}: Failed", GUILayout.Width(160f));
                    EditorGUILayout.LabelField(entry.Result.Error);
                    continue;
                }

                var rating = entry.Result.DifficultyRating;
                EditorGUILayout.LabelField($"#{i + 1}", GUILayout.Width(40f));
                EditorGUILayout.LabelField($"Target {entry.TargetScore}", GUILayout.Width(80f));
                EditorGUILayout.LabelField($"Actual {rating.Score}", GUILayout.Width(80f));
                EditorGUILayout.LabelField(rating.Level.ToString(), GUILayout.Width(80f));
                EditorGUILayout.LabelField($"Cats {entry.Result.PuzzleDefinition.Solution.CatPositions.Count}", GUILayout.Width(70f));
                EditorGUILayout.LabelField($"Solutions {rating.SolutionCount}", GUILayout.Width(90f));
                EditorGUILayout.LabelField($"Steps {rating.Steps.Count}");
            }
        }
    }

    private void DrawPreview()
    {
        if (selectedIndex < 0 || selectedIndex >= generatedEntries.Count)
            return;

        var result = generatedEntries[selectedIndex].Result;
        if (!result.Success)
            return;

        var puzzle = result.PuzzleDefinition;
        var rating = result.DifficultyRating;

        EditorGUILayout.Space(8f);
        EditorGUILayout.LabelField("Preview", EditorStyles.boldLabel);
        EditorGUILayout.LabelField("Difficulty", $"{rating.Level} / score {rating.Score}");
        EditorGUILayout.LabelField("Candidates", rating.InitialCandidateCount.ToString());
        EditorGUILayout.LabelField("Obvious Moves", rating.InitialObviousMoveCount.ToString());
        EditorGUILayout.LabelField("Search Required", rating.SearchRequired.ToString());

        previewScrollPosition = EditorGUILayout.BeginScrollView(previewScrollPosition, GUILayout.MinHeight(220f));
        var gridWidth = puzzle.Level.Width * CellSize + Mathf.Max(0, puzzle.Level.Width - 1) * CellGap;
        var gridHeight = puzzle.Level.Height * CellSize + Mathf.Max(0, puzzle.Level.Height - 1) * CellGap;
        var gridRect = GUILayoutUtility.GetRect(gridWidth, gridHeight);

        for (var y = 0; y < puzzle.Level.Height; y++)
        {
            for (var x = 0; x < puzzle.Level.Width; x++)
            {
                var rect = new Rect(
                    gridRect.x + x * (CellSize + CellGap),
                    gridRect.y + y * (CellSize + CellGap),
                    CellSize,
                    CellSize);
                var regionId = puzzle.Level.GetRegionId(x, y);
                EditorGUI.DrawRect(rect, GetRegionColor(regionId));
                GUI.Box(rect, GUIContent.none);
                var label = puzzle.Solution.IsCatAt(x, y) ? "C" : regionId.ToString();
                GUI.Label(rect, label, CenteredWhiteLabel());
            }
        }

        EditorGUILayout.EndScrollView();

        var stepCount = Mathf.Min(8, rating.Steps.Count);
        for (var i = 0; i < stepCount; i++)
        {
            var step = rating.Steps[i];
            EditorGUILayout.LabelField($"{i + 1}. {step.Technique}", step.Message);
        }
    }

    private void ApplySelectedToAsset()
    {
        if (targetAsset == null)
        {
            EditorUtility.DisplayDialog("Missing Target", "Assign a LevelAsset first.", "OK");
            return;
        }

        var result = generatedEntries[selectedIndex].Result;
        if (!result.Success)
            return;

        Undo.RecordObject(targetAsset, "Apply Generated Level");
        ApplyPuzzleDefinition(targetAsset, result.PuzzleDefinition);
        EditorUtility.SetDirty(targetAsset);
        Selection.activeObject = targetAsset;
    }

    private static DifficultyScoreLevelGenerator CreateGenerator()
    {
        return new DifficultyScoreLevelGenerator(
            new DemoLevelGenerator(),
            new PuzzleDifficultyRater(new PuzzleSolutionCounter()));
    }

    private static void ApplyPuzzleDefinition(LevelAsset asset, PuzzleDefinition puzzleDefinition)
    {
        asset.width = puzzleDefinition.Level.Width;
        asset.height = puzzleDefinition.Level.Height;

        var count = asset.width * asset.height;
        if (asset.cells == null || asset.cells.Length != count)
            Array.Resize(ref asset.cells, count);
        if (asset.regions == null || asset.regions.Length != count)
            Array.Resize(ref asset.regions, count);

        for (var i = 0; i < count; i++)
        {
            if (asset.cells[i] == null)
                asset.cells[i] = new LevelCellData();

            var regionId = puzzleDefinition.Level.RegionIds[i];
            asset.cells[i].regionId = regionId;
            asset.cells[i].hasCat = false;
            asset.regions[i] = regionId;
        }

        foreach (var cat in puzzleDefinition.Solution.CatPositions)
            asset.cells[cat.ToFlatIndex(asset.width)].hasCat = true;
    }

    private static Color GetRegionColor(int regionId)
    {
        var color = RegionPalette[Mathf.Abs(regionId) % RegionPalette.Length];
        return Color.Lerp(color, Color.white, 0.18f);
    }

    private static GUIStyle CenteredWhiteLabel()
    {
        var style = new GUIStyle(EditorStyles.boldLabel)
        {
            alignment = TextAnchor.MiddleCenter
        };

        style.normal.textColor = Color.white;
        return style;
    }

    private sealed class GeneratedEntry
    {
        public int TargetScore { get; }
        public LevelGenerationResult Result { get; }

        public GeneratedEntry(int targetScore, LevelGenerationResult result)
        {
            TargetScore = targetScore;
            Result = result;
        }
    }
}


