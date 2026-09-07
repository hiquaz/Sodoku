using UnityEngine;

namespace Meowdoku.Analytics
{
    public sealed class EventTracking : Singleton<EventTracking>
    {
        public override void Awake()
        {
            base.Awake();
            if (Instance == this)
                DontDestroyOnLoad(gameObject);
        }

        public void LevelStart(int level) => Log("level_start", new AnalyticsParameter("level", level));

        public void LevelCompleted(int level, float time, int star, int hint, int combo, int count) =>
            LogLevelResult("level_completed", level, time, star, hint, combo, count);

        public void LevelFailed(int level, float time, int star, int hint, int combo, int count) =>
            LogLevelResult("level_failed", level, time, star, hint, combo, count);

        public void HomeLevelSelect(int level, int star) => Log("home_level_select",
            new AnalyticsParameter("level", level), new AnalyticsParameter("star", star));

        public void HomePlay(int level) => Log("home_play", new AnalyticsParameter("level", level));

        public void TutorialStepCompleted(int step)
        {
            if (step >= 1 && step <= 7)
                LogOnce($"FTUE_Tutorial_{step}");
        }

        public void TutorialCompleted() => LogOnce("FTUE_Tutorial_complete");
        public void TutorialFailed() => LogOnce("FTUE_Tutorial_failed");

        private void LogLevelResult(string eventName, int level, float time, int star, int hint, int combo, int count)
        {
            Log(eventName,
                new AnalyticsParameter("level", level),
                new AnalyticsParameter("time", FormatDuration(time)),
                new AnalyticsParameter("star", star),
                new AnalyticsParameter("hint", hint),
                new AnalyticsParameter("combo", combo),
                new AnalyticsParameter("count", count));
        }

        private static string FormatDuration(float elapsedSeconds)
        {
            var seconds = Mathf.Max(0, Mathf.RoundToInt(elapsedSeconds));
            return seconds < 60 ? $"{seconds}s" : $"{seconds / 60}m";
        }

        private void LogOnce(string eventName)
        {
            var key = $"analytics_{eventName}";
            if (PlayerPrefs.GetInt(key, 0) != 0)
                return;
            Log(eventName);
            PlayerPrefs.SetInt(key, 1);
            PlayerPrefs.Save();
        }

        private void Log(string eventName, params AnalyticsParameter[] parameters)
        {
            if (FirebaseManager.Instance != null)
                FirebaseManager.Instance.LogEvent(eventName, parameters);
            else
                Debug.LogWarning($"FirebaseManager is not available. Event '{eventName}' was not logged.");
        }
    }
}
