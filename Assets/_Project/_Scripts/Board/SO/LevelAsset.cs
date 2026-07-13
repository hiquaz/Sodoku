using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Meowdoku/Level")]
public class LevelAsset : ScriptableObject
{
    public string levelID;
    [Min(1)]
    public int width;

    [Min(1)]
    public int height;

    [Tooltip("Legacy region storage. New assets should use cells[].regionId.")]
    public int[] regions;

    public LevelCellData[] cells;

    private void OnValidate()
    {
        width = Mathf.Max(1, width);
        height = Mathf.Max(1, height);

        var count = width * height;
        var previousCells = cells;
        var canMigrateLegacyRegions = previousCells == null && regions != null && regions.Length == count;

        if (cells == null || cells.Length != count)
        {
            Array.Resize(ref cells, count);

            for (var i = 0; i < count; i++)
            {
                if (cells[i] == null)
                    cells[i] = new LevelCellData();

                if (previousCells != null && i < previousCells.Length && previousCells[i] != null)
                    cells[i] = previousCells[i];
            }
        }

        for (var i = 0; i < count; i++)
        {
            if (cells[i] == null)
                cells[i] = new LevelCellData();

            if (canMigrateLegacyRegions)
                cells[i].regionId = regions[i];
        }

        if (regions == null || regions.Length != count)
            Array.Resize(ref regions, count);

        for (var i = 0; i < count; i++)
            regions[i] = cells[i].regionId;
    }
}

[Serializable]
public class LevelCellData
{
    public int regionId;

    public bool hasCat;
}
