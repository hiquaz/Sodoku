using System;
using System.Collections.Generic;
using Meowdoku.Domain;

public static class LevelAssetConverter
{
    public static PuzzleDefinition ToPuzzleDefinition(LevelAsset asset)
    {
        if (asset == null)
            throw new ArgumentNullException(nameof(asset));

        var level = ToLevelData(asset);
        var solution = ToLevelSolution(asset);

        return new PuzzleDefinition(level, solution);
    }

    public static LevelData ToLevelData(LevelAsset asset)
    {
        if (asset == null)
            throw new ArgumentNullException(nameof(asset));

        var cellCount = GetExpectedCellCount(asset);
        var regionIds = new int[cellCount];

        if (asset.cells != null && asset.cells.Length == cellCount)
        {
            for (var i = 0; i < cellCount; i++)
                regionIds[i] = asset.cells[i]?.regionId ?? 0;
        }
        else if (asset.regions != null && asset.regions.Length == cellCount)
        {
            Array.Copy(asset.regions, regionIds, cellCount);
        }
        else
        {
            throw new InvalidOperationException(
                $"LevelAsset region data must contain exactly {cellCount} entries.");
        }

        return new LevelData(asset.width, asset.height, regionIds);
    }

    public static LevelSolution ToLevelSolution(LevelAsset asset)
    {
        if (asset == null)
            throw new ArgumentNullException(nameof(asset));

        var cellCount = GetExpectedCellCount(asset);
        if (asset.cells == null || asset.cells.Length != cellCount)
            return new LevelSolution(asset.width, asset.height, Array.Empty<CellIndex>());

        var cats = new List<CellIndex>();
        for (var i = 0; i < cellCount; i++)
        {
            if (asset.cells[i] != null && asset.cells[i].hasCat)
                cats.Add(CellIndex.FromFlatIndex(i, asset.width));
        }

        return new LevelSolution(asset.width, asset.height, cats);
    }

    private static int GetExpectedCellCount(LevelAsset asset)
    {
        if (asset.width <= 0)
            throw new ArgumentOutOfRangeException(nameof(asset.width));
        if (asset.height <= 0)
            throw new ArgumentOutOfRangeException(nameof(asset.height));

        return asset.width * asset.height;
    }
}
