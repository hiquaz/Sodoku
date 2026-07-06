using System;
using System.Collections.Generic;
using Meowdoku.Application;
using Meowdoku.Application.Generation;
using Meowdoku.Application.Solving;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(LevelAsset))]
public sealed class LevelAssetEditor : Editor
{
    private const float CellSize = 34f;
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

    private SerializedProperty widthProperty;
    private SerializedProperty heightProperty;
    private int regionBrush;
    private Vector2 scrollPosition;
    private bool hasValidationResult;
    private List<string> validationErrors = new List<string>();
    private DifficultyRating difficultyRating;
    private string difficultyError = string.Empty;
    private int demoCatCount = 5;
    private int demoSeed;

    private void OnEnable()
    {
        widthProperty = serializedObject.FindProperty("width");
        heightProperty = serializedObject.FindProperty("height");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.LabelField("Level Layout", EditorStyles.boldLabel);
        EditorGUI.BeginChangeCheck();
        EditorGUILayout.PropertyField(widthProperty);
        EditorGUILayout.PropertyField(heightProperty);
        if (EditorGUI.EndChangeCheck())
        {
            serializedObject.ApplyModifiedProperties();
            NormalizeAsset();
            serializedObject.Update();
        }

        DrawToolbar();
        DrawGrid();
        DrawGeneration();
        DrawDifficulty();
        DrawValidation();

        serializedObject.ApplyModifiedProperties();
    }

    private void DrawToolbar()
    {
        EditorGUILayout.Space(8f);
        EditorGUILayout.LabelField("Region Brush", EditorStyles.boldLabel);

        using (new EditorGUILayout.HorizontalScope())
        {
            regionBrush = EditorGUILayout.IntField(regionBrush, GUILayout.Width(80f));
            if (GUILayout.Button("-", GUILayout.Width(28f)))
                regionBrush = Mathf.Max(0, regionBrush - 1);
            if (GUILayout.Button("+", GUILayout.Width(28f)))
                regionBrush++;
        }

        var brushRect = GUILayoutUtility.GetRect(1f, 18f, GUILayout.Width(160f));
        EditorGUI.DrawRect(brushRect, GetRegionColor(regionBrush));
        EditorGUI.LabelField(brushRect, $"Region {regionBrush}", CenteredWhiteLabel());

        EditorGUILayout.HelpBox("Left click paints region. Right click toggles the solution cat.", MessageType.Info);
    }

    private void DrawGrid()
    {
        var asset = (LevelAsset)target;
        NormalizeAsset();

        var width = Mathf.Max(1, asset.width);
        var height = Mathf.Max(1, asset.height);
        var gridWidth = width * CellSize + Mathf.Max(0, width - 1) * CellGap;
        var gridHeight = height * CellSize + Mathf.Max(0, height - 1) * CellGap;

        EditorGUILayout.Space(8f);
        scrollPosition = EditorGUILayout.BeginScrollView(
            scrollPosition,
            GUILayout.MinHeight(Mathf.Min(360f, gridHeight + 20f)));

        var gridRect = GUILayoutUtility.GetRect(gridWidth, gridHeight);

        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                var flatIndex = y * width + x;
                var cellRect = new Rect(
                    gridRect.x + x * (CellSize + CellGap),
                    gridRect.y + y * (CellSize + CellGap),
                    CellSize,
                    CellSize);

                DrawCell(asset, flatIndex, x, y, cellRect);
            }
        }

        EditorGUILayout.EndScrollView();
    }

    private void DrawCell(LevelAsset asset, int flatIndex, int x, int y, Rect rect)
    {
        var cell = asset.cells[flatIndex];
        EditorGUI.DrawRect(rect, GetRegionColor(cell.regionId));
        GUI.Box(rect, GUIContent.none);

        var label = cell.hasCat ? "C" : string.Empty;
        if (string.IsNullOrEmpty(label))
            label = cell.regionId.ToString();

        GUI.Label(rect, new GUIContent(label, $"({x}, {y}) Region {cell.regionId}"), CenteredWhiteLabel());
        HandleCellInput(asset, flatIndex, rect);
    }

    private void HandleCellInput(LevelAsset asset, int flatIndex, Rect rect)
    {
        var currentEvent = Event.current;
        if (currentEvent.type != EventType.MouseDown || !rect.Contains(currentEvent.mousePosition))
            return;

        Undo.RecordObject(asset, "Edit Level Cell");

        if (currentEvent.button == 0)
        {
            asset.cells[flatIndex].regionId = regionBrush;
            SyncLegacyRegions(asset);
        }
        else if (currentEvent.button == 1)
        {
            asset.cells[flatIndex].hasCat = !asset.cells[flatIndex].hasCat;
        }
        else
        {
            return;
        }

        EditorUtility.SetDirty(asset);
        currentEvent.Use();
    }


    private void DrawGeneration()
    {
        EditorGUILayout.Space(8f);
        EditorGUILayout.LabelField("Demo Generation", EditorStyles.boldLabel);

        using (new EditorGUILayout.HorizontalScope())
        {
            demoCatCount = Mathf.Max(1, EditorGUILayout.IntField("Cat Count", demoCatCount));
            demoSeed = EditorGUILayout.IntField("Seed", demoSeed);
        }

        if (!GUILayout.Button("Generate Demo"))
            return;

        GenerateDemoLevel();
    }

    private void GenerateDemoLevel()
    {
        var asset = (LevelAsset)target;
        NormalizeAsset();

        var generator = new DemoLevelGenerator();
        var request = new LevelGenerationRequest(asset.width, asset.height, demoCatCount, demoSeed);
        var result = generator.Generate(request);

        if (!result.Success)
        {
            validationErrors = new List<string> { result.Error };
            hasValidationResult = true;
            return;
        }

        Undo.RecordObject(asset, "Generate Demo Level");
        ApplyPuzzleDefinition(asset, result.PuzzleDefinition);
        EditorUtility.SetDirty(asset);
        ValidateLevel();
        RateDifficulty();
    }

    private static void ApplyPuzzleDefinition(LevelAsset asset, Meowdoku.Domain.PuzzleDefinition puzzleDefinition)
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


    private void DrawDifficulty()
    {
        EditorGUILayout.Space(8f);
        EditorGUILayout.LabelField("Difficulty", EditorStyles.boldLabel);

        if (GUILayout.Button("Rate Difficulty"))
            RateDifficulty();

        if (!string.IsNullOrEmpty(difficultyError))
        {
            EditorGUILayout.HelpBox(difficultyError, MessageType.Warning);
            return;
        }

        if (difficultyRating == null)
        {
            EditorGUILayout.HelpBox("Difficulty has not been rated yet.", MessageType.None);
            return;
        }

        EditorGUILayout.LabelField("Level", difficultyRating.Level.ToString());
        EditorGUILayout.LabelField("Score", difficultyRating.Score.ToString());
        EditorGUILayout.LabelField("Solutions", difficultyRating.SolutionCount.ToString());
        EditorGUILayout.LabelField("Steps", difficultyRating.Steps.Count.ToString());

        var stepCount = Mathf.Min(8, difficultyRating.Steps.Count);
        for (var i = 0; i < stepCount; i++)
        {
            var step = difficultyRating.Steps[i];
            EditorGUILayout.LabelField($"{i + 1}. {step.Technique}", step.Message);
        }
    }

    private void RateDifficulty()
    {
        try
        {
            var definition = LevelAssetConverter.ToPuzzleDefinition((LevelAsset)target);
            var rater = new PuzzleDifficultyRater(new PuzzleSolutionCounter());
            difficultyRating = rater.Rate(definition);
            difficultyError = string.Empty;
        }
        catch (Exception exception)
        {
            difficultyRating = null;
            difficultyError = exception.Message;
        }
    }

    private void DrawValidation()
    {
        EditorGUILayout.Space(8f);
        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("Validate Level"))
                ValidateLevel();

            if (GUILayout.Button("Clear Solution"))
                ClearSolution();
        }

        if (validationErrors.Count == 0)
        {
            var message = hasValidationResult
                ? "No validation errors from the last check."
                : "Validation has not run yet.";
            EditorGUILayout.HelpBox(message, MessageType.None);
            return;
        }

        foreach (var error in validationErrors)
            EditorGUILayout.HelpBox(error, MessageType.Warning);
    }

    private void ValidateLevel()
    {
        try
        {
            var definition = LevelAssetConverter.ToPuzzleDefinition((LevelAsset)target);
            var rules = System.Linq.Enumerable.ToArray(PuzzleSessionFactory.DefaultRules());
            var validator = new LevelValidator(new RuleEngine(rules));
            var result = validator.Validate(definition);

            validationErrors = new List<string>(result.Errors);
            hasValidationResult = true;
        }
        catch (Exception exception)
        {
            validationErrors = new List<string> { exception.Message };
            hasValidationResult = true;
        }
    }

    private void ClearSolution()
    {
        var asset = (LevelAsset)target;
        NormalizeAsset();
        Undo.RecordObject(asset, "Clear Level Solution");

        foreach (var cell in asset.cells)
            cell.hasCat = false;

        EditorUtility.SetDirty(asset);
    }

    private void NormalizeAsset()
    {
        var asset = (LevelAsset)target;
        asset.width = Mathf.Max(1, asset.width);
        asset.height = Mathf.Max(1, asset.height);

        var count = asset.width * asset.height;
        if (asset.cells == null || asset.cells.Length != count)
            Array.Resize(ref asset.cells, count);

        for (var i = 0; i < count; i++)
        {
            if (asset.cells[i] == null)
                asset.cells[i] = new LevelCellData();
        }

        SyncLegacyRegions(asset);
    }

    private static void SyncLegacyRegions(LevelAsset asset)
    {
        var count = asset.width * asset.height;
        if (asset.regions == null || asset.regions.Length != count)
            Array.Resize(ref asset.regions, count);

        for (var i = 0; i < count; i++)
            asset.regions[i] = asset.cells[i].regionId;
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
}






