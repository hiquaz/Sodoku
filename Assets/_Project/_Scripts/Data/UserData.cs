using System;
using System.Collections.Generic;
using Meowdoku.Application;

[Serializable]
public sealed class UserData
{
    public int currentLevelIndex;
    public int highestUnlockedLevelIndex;
    public int totalScore;
    public int totalStars;
    public int highestUnlockedChapterIndex;
    public bool soundEnabled = true;
    public bool musicEnabled = true;
    public float soundVolume = 1f;
    public float musicVolume = 1f;
    public int hintCount = 3;
    public bool boostersInitialized;
    public bool gameplayTutorialCompleted;
    public List<LevelProgressData> levels = new List<LevelProgressData>();

    public void CheckNullableObject()
    {
        if (levels == null) levels = new();
        if (!boostersInitialized)
        {
            hintCount = 3;
            boostersInitialized = true;
        }
        hintCount = UnityEngine.Mathf.Clamp(hintCount, 0, 5);
    }
        
    public LevelProgressData GetOrCreateLevel(string levelId, int levelIndex)
    {
        if (levels == null)
            levels = new List<LevelProgressData>();

        for (var i = 0; i < levels.Count; i++)
        {
            var progress = levels[i];
            if (progress != null && progress.levelId == levelId)
                return progress;
        }

        var created = new LevelProgressData
        {
            levelId = levelId,
            levelIndex = levelIndex
        };

        levels.Add(created);
        return created;
    }
}

[Serializable]
public sealed class LevelProgressData : LevelProgressRecord
{
}
