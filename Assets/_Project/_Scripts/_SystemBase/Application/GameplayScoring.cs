using System;

namespace Meowdoku.Application
{
    [Serializable]
    public sealed class GameplayScoringConfig
    {
        public int BaseCatScore = 100;
        public int ComboBonusStep = 25;
        public int WrongPickPenalty = 75;
        public float ComboWindowSeconds = 4f;
        public float TargetTimeSeconds = 90f;
        public int MaxTimeBonus = 500;
        public int OneStarScore = 500;
        public int TwoStarScore = 800;
        public int ThreeStarScore = 1100;
        public int MaxMistakes = 3;

        public GameplayScoringConfig Clone() => (GameplayScoringConfig)MemberwiseClone();
    }

    [Serializable]
    public sealed class GameplayScoreState
    {
        public int Score;
        public int Combo;
        public int BestCombo;
        public int Stars;
        public int Mistakes;
        public int CatsFound;
        public int TotalCats;
        public int TimeBonus;
        public float ElapsedSeconds;
        public float ComboSecondsRemaining;
        public float ComboNormalized;
        public int OneStarScore;
        public int TwoStarScore;
        public int ThreeStarScore;
        public float StarProgressNormalized;
        public bool IsFailed;
        public bool IsCompleted;
    }

    public interface IGameplayScoreService
    {
        GameplayScoreState State { get; }
        void Reset(int totalCats, GameplayScoringConfig config);
        void Tick(float deltaSeconds);
        void RegisterCorrectCat();
        void RegisterWrongPick();
        void Complete();
        int CalculateStars(bool completed);
    }

    public sealed class GameplayScoreService : IGameplayScoreService
    {
        private GameplayScoringConfig _config = new GameplayScoringConfig();
        public GameplayScoreState State { get; } = new GameplayScoreState();

        public void Reset(int totalCats, GameplayScoringConfig config)
        {
            _config = (config ?? new GameplayScoringConfig()).Clone();
            State.Score = 0;
            State.Combo = 0;
            State.BestCombo = 0;
            State.Stars = 0;
            State.Mistakes = 0;
            State.CatsFound = 0;
            State.TotalCats = Math.Max(0, totalCats);
            State.TimeBonus = 0;
            State.ElapsedSeconds = 0f;
            State.ComboSecondsRemaining = 0f;
            State.ComboNormalized = 0f;
            State.OneStarScore = _config.OneStarScore;
            State.TwoStarScore = _config.TwoStarScore;
            State.ThreeStarScore = _config.ThreeStarScore;
            State.StarProgressNormalized = 0f;
            State.IsFailed = false;
            State.IsCompleted = false;
        }

        public void Tick(float deltaSeconds)
        {
            if (deltaSeconds <= 0f || State.IsFailed || State.IsCompleted)
                return;

            State.ElapsedSeconds += deltaSeconds;
            if (State.Combo <= 0)
                return;

            State.ComboSecondsRemaining = Math.Max(0f, State.ComboSecondsRemaining - deltaSeconds);
            State.ComboNormalized = _config.ComboWindowSeconds <= 0f
                ? 0f
                : State.ComboSecondsRemaining / _config.ComboWindowSeconds;

            if (State.ComboSecondsRemaining <= 0f)
                ResetCombo();
        }

        public void RegisterCorrectCat()
        {
            if (State.IsFailed || State.IsCompleted)
                return;

            State.Combo++;
            State.BestCombo = Math.Max(State.BestCombo, State.Combo);
            State.CatsFound++;
            State.Score += _config.BaseCatScore + Math.Max(0, State.Combo - 1) * _config.ComboBonusStep;
            State.StarProgressNormalized = _config.ThreeStarScore <= 0
                ? 1f
                : Math.Min(1f, (float)State.Score / _config.ThreeStarScore);
            State.ComboSecondsRemaining = Math.Max(0f, _config.ComboWindowSeconds);
            State.ComboNormalized = State.ComboSecondsRemaining > 0f ? 1f : 0f;
        }

        public void RegisterWrongPick()
        {
            if (State.IsFailed || State.IsCompleted)
                return;

            ResetCombo();
            State.Mistakes++;
            State.Score = Math.Max(0, State.Score - Math.Max(0, _config.WrongPickPenalty));
            State.StarProgressNormalized = _config.ThreeStarScore <= 0
                ? 1f
                : Math.Min(1f, (float)State.Score / _config.ThreeStarScore);
            State.IsFailed = State.Mistakes >= Math.Max(1, _config.MaxMistakes);
        }

        public void Complete()
        {
            if (State.IsFailed || State.IsCompleted)
                return;

            State.TimeBonus = CalculateTimeBonus();
            State.Score += State.TimeBonus;
            State.StarProgressNormalized = _config.ThreeStarScore <= 0
                ? 1f
                : Math.Min(1f, (float)State.Score / _config.ThreeStarScore);
            State.IsCompleted = true;
            ResetCombo();
            State.Stars = CalculateStars(true);
        }

        public int CalculateStars(bool completed)
        {
            if (!completed || State.IsFailed)
                return 0;

            var stars = State.Score >= _config.ThreeStarScore ? 3
                : State.Score >= _config.TwoStarScore ? 2
                : State.Score >= _config.OneStarScore ? 1
                : 0;

            var mistakeCap = State.Mistakes == 0 ? 3 : State.Mistakes == 1 ? 2 : 1;
            return Math.Min(stars, mistakeCap);
        }

        private int CalculateTimeBonus()
        {
            if (_config.TargetTimeSeconds <= 0f || _config.MaxTimeBonus <= 0)
                return 0;

            var ratio = Math.Max(0f, 1f - State.ElapsedSeconds / _config.TargetTimeSeconds);
            return (int)Math.Round(_config.MaxTimeBonus * ratio);
        }

        private void ResetCombo()
        {
            State.Combo = 0;
            State.ComboSecondsRemaining = 0f;
            State.ComboNormalized = 0f;
        }
    }

    public static class ProgressionPolicy
    {
        public static int SumStars(int[] bestStars)
        {
            if (bestStars == null) return 0;
            var total = 0;
            for (var i = 0; i < bestStars.Length; i++)
                total += Math.Max(0, Math.Min(3, bestStars[i]));
            return total;
        }

        public static bool IsChapterUnlocked(int totalStars, int requiredStars)
            => totalStars >= Math.Max(0, requiredStars);
    }

    [Serializable]
    public class LevelProgressRecord
    {
        public string levelId;
        public int levelIndex;
        public bool completed;
        public int bestScore;
        public int bestStars;
        public int bestCombo;
        public float bestTimeSeconds;
        public int attempts;
    }

    public static class LevelProgressUpdater
    {
        public static void RecordCompleted(LevelProgressRecord progress, GameplayScoreState state)
        {
            if (progress == null) throw new ArgumentNullException(nameof(progress));
            if (state == null) throw new ArgumentNullException(nameof(state));

            progress.completed = true;
            progress.attempts++;
            progress.bestScore = Math.Max(progress.bestScore, state.Score);
            progress.bestStars = Math.Max(progress.bestStars, state.Stars);
            progress.bestCombo = Math.Max(progress.bestCombo, state.BestCombo);
            if (progress.bestTimeSeconds <= 0f || state.ElapsedSeconds < progress.bestTimeSeconds)
                progress.bestTimeSeconds = state.ElapsedSeconds;
        }

        public static void RecordFailed(LevelProgressRecord progress, GameplayScoreState state)
        {
            if (progress == null) throw new ArgumentNullException(nameof(progress));
            if (state == null) throw new ArgumentNullException(nameof(state));

            progress.attempts++;
            progress.bestScore = Math.Max(progress.bestScore, state.Score);
            progress.bestCombo = Math.Max(progress.bestCombo, state.BestCombo);
        }
    }
}
