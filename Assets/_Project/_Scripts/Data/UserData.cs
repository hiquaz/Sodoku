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
    public string hintRefillDate;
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
        hintCount = UnityEngine.Mathf.Clamp(hintCount, 0, Meowdoku.Runtime.GameplayBalance.DailyHintCount);
    }

    public bool RefreshDailyHints(DateTime now, TimeSpan resetInterval)
    {
        if (resetInterval <= TimeSpan.Zero)
            resetInterval = TimeSpan.FromHours(6);

        if (TryGetLastHintRefill(out var lastRefill)
            && now >= lastRefill
            && now - lastRefill < resetInterval)
            return false;

        hintRefillDate = now.ToString("O");
        hintCount = Meowdoku.Runtime.GameplayBalance.DailyHintCount;
        return true;
    }

    public TimeSpan GetTimeUntilHintReset(DateTime now, TimeSpan resetInterval)
    {
        if (!TryGetLastHintRefill(out var lastRefill))
            return TimeSpan.Zero;

        var remaining = lastRefill.Add(resetInterval) - now;
        return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
    }

    private bool TryGetLastHintRefill(out DateTime value)
    {
        return DateTime.TryParse(
            hintRefillDate,
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.RoundtripKind,
            out value);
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
