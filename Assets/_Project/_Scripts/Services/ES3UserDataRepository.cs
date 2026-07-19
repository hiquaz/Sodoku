using System.Collections.Generic;
using UnityEngine;

namespace Meowdoku.Runtime
{
    public sealed class ES3UserDataRepository : IUserDataRepository
    {
        public const string FileName = "UserData.es3";
        private const string SaveKey = "UserData";

        public UserData Load()
        {
            var userData = ES3.Load<UserData>(SaveKey, FileName, new UserData());
            return Sanitize(userData);
        }

        public void Save(UserData userData)
        {
            ES3.Save(SaveKey, Sanitize(userData), FileName);
        }

        private static UserData Sanitize(UserData userData)
        {
            if (userData == null)
                userData = new UserData();

            if (userData.levels == null)
                userData.levels = new List<LevelProgressData>();

            userData.currentLevelIndex = Mathf.Max(0, userData.currentLevelIndex);
            userData.highestUnlockedLevelIndex = Mathf.Max(0, userData.highestUnlockedLevelIndex);
            userData.soundVolume = Mathf.Clamp01(userData.soundVolume);
            userData.musicVolume = Mathf.Clamp01(userData.musicVolume);
            return userData;
        }
    }
}
