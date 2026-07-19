using System;
using System.Collections.Generic;

namespace Meowdoku.Runtime
{
    [Serializable]
    public sealed class UserData
    {
        public int currentLevelIndex;
        public int highestUnlockedLevelIndex;
        public int totalScore;
        public bool soundEnabled = true;
        public bool musicEnabled = true;
        public float soundVolume = 1f;
        public float musicVolume = 1f;
        public List<LevelProgressData> levels = new List<LevelProgressData>();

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
    public sealed class LevelProgressData
    {
        public string levelId;
        public int levelIndex;
        public bool completed;
        public int bestScore;
        public int bestStars;
        public int bestCombo;
        public int attempts;
    }
}
