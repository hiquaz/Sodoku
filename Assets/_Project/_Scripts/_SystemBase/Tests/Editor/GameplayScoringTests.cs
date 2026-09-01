using Meowdoku.Application;
using NUnit.Framework;

namespace Meowdoku.Tests
{
    public sealed class GameplayScoringTests
    {
        private static GameplayScoringConfig Config() => new GameplayScoringConfig
        {
            BaseCatScore = 100,
            ComboBonusStep = 50,
            ComboWindowSeconds = 3f,
            TargetTimeSeconds = 100f,
            MaxTimeBonus = 300,
            OneStarScore = 100,
            TwoStarScore = 250,
            ThreeStarScore = 450,
            MaxMistakes = 3
        };

        [Test]
        public void CorrectCats_IncreaseComboAndAwardIncreasingScore()
        {
            var service = new GameplayScoreService();
            service.Reset(3, Config());
            service.RegisterCorrectCat();
            service.RegisterCorrectCat();

            Assert.That(service.State.Combo, Is.EqualTo(2));
            Assert.That(service.State.Score, Is.EqualTo(250));
            Assert.That(service.State.BestCombo, Is.EqualTo(2));
        }

        [Test]
        public void Combo_ExpiresAfterWindow_AndWrongPickResetsIt()
        {
            var service = new GameplayScoreService();
            service.Reset(3, Config());
            service.RegisterCorrectCat();
            service.Tick(3.1f);
            Assert.That(service.State.Combo, Is.Zero);

            service.RegisterCorrectCat();
            service.RegisterWrongPick();
            Assert.That(service.State.Combo, Is.Zero);
        }

        [Test]
        public void ThirdWrongPick_FailsImmediately()
        {
            var service = new GameplayScoreService();
            service.Reset(3, Config());
            service.RegisterWrongPick();
            service.RegisterWrongPick();
            Assert.That(service.State.IsFailed, Is.False);
            service.RegisterWrongPick();
            Assert.That(service.State.IsFailed, Is.True);
        }

        [Test]
        public void WrongPick_DoesNotReduceScoreOrStarProgress()
        {
            var service = new GameplayScoreService();
            service.Reset(3, Config());
            service.RegisterCorrectCat();

            int scoreBeforeWrongPick = service.State.Score;
            float starProgressBeforeWrongPick = service.State.StarProgressNormalized;

            service.RegisterWrongPick();

            Assert.That(service.State.Score, Is.EqualTo(scoreBeforeWrongPick));
            Assert.That(service.State.StarProgressNormalized, Is.EqualTo(starProgressBeforeWrongPick));
            Assert.That(service.State.Combo, Is.Zero);
            Assert.That(service.State.Mistakes, Is.EqualTo(1));
        }

        [Test]
        public void Completion_AddsTimeBonus_AndMistakesDoNotCapStars()
        {
            var service = new GameplayScoreService();
            service.Reset(3, Config());
            service.RegisterCorrectCat();
            service.RegisterCorrectCat();
            service.RegisterCorrectCat();
            service.RegisterWrongPick();
            service.Tick(10f);
            service.Complete();

            Assert.That(service.State.TimeBonus, Is.GreaterThan(0));
            Assert.That(service.State.Stars, Is.EqualTo(3));
        }

        [Test]
        public void Progress_KeepsBestValuesAndFastestTime()
        {
            var progress = new LevelProgressRecord();
            LevelProgressUpdater.RecordCompleted(progress, new GameplayScoreState
            {
                Score = 900, Stars = 2, BestCombo = 4, ElapsedSeconds = 70f
            });
            LevelProgressUpdater.RecordCompleted(progress, new GameplayScoreState
            {
                Score = 800, Stars = 3, BestCombo = 3, ElapsedSeconds = 55f
            });

            Assert.That(progress.bestScore, Is.EqualTo(900));
            Assert.That(progress.bestStars, Is.EqualTo(3));
            Assert.That(progress.bestCombo, Is.EqualTo(4));
            Assert.That(progress.bestTimeSeconds, Is.EqualTo(55f));
            Assert.That(progress.attempts, Is.EqualTo(2));
        }

        [Test]
        public void Progression_SumsStarsAndUnlocksChapter()
        {
            Assert.That(ProgressionPolicy.SumStars(new[] { 3, 2, 9, -1 }), Is.EqualTo(8));
            Assert.That(ProgressionPolicy.IsChapterUnlocked(18, 18), Is.True);
            Assert.That(ProgressionPolicy.IsChapterUnlocked(17, 18), Is.False);
        }
    }
}
