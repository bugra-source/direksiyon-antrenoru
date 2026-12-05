using Ehliyet.Game.Performance;
using NUnit.Framework;

namespace Ehliyet.Game.Tests
{
    public class FrameStatsTests
    {
        private const float Frame30 = 1f / 30f;

        private static FrameStats Feed(float dt, int count, FrameStats stats = null)
        {
            stats = stats ?? new FrameStats();
            for (var i = 0; i < count; i++) stats.Add(dt);
            return stats;
        }

        [Test]
        public void Empty_IsZero()
        {
            var stats = new FrameStats();

            Assert.That(stats.AverageFps, Is.Zero);
            Assert.That(stats.WorstSecondFps, Is.Zero);
            Assert.That(stats.Percentile99Ms, Is.Zero);
        }

        [Test]
        public void SteadyFrames_GiveSameAverageAndWorst()
        {
            var stats = Feed(Frame30, 300);

            Assert.That(stats.AverageFps, Is.EqualTo(30f).Within(0.05f));
            Assert.That(stats.WorstSecondFps, Is.EqualTo(30f).Within(0.05f));
            Assert.That(stats.Percentile99Ms, Is.EqualTo(33.33f).Within(0.05f));
        }

        [Test]
        public void SlowSecond_ShowsInWorst_NotOnlyInAverage()
        {
            var stats = Feed(Frame30, 270);
            Feed(0.05f, 21, stats); // ~1 s boyunca 20 fps
            Feed(Frame30, 270, stats);

            Assert.That(stats.WorstSecondFps, Is.LessThan(22f));
            Assert.That(stats.AverageFps, Is.GreaterThan(28f));
        }

        [Test]
        public void Percentile99_PicksUpRareHitches()
        {
            var stats = Feed(Frame30, 98);
            Feed(0.2f, 2, stats);

            Assert.That(stats.Percentile99Ms, Is.EqualTo(200f).Within(0.1f));
        }

        [Test]
        public void Reset_Clears()
        {
            var stats = Feed(0.1f, 20);
            stats.Reset();
            Feed(Frame30, 60, stats);

            Assert.That(stats.AverageFps, Is.EqualTo(30f).Within(0.05f));
            Assert.That(stats.WorstSecondFps, Is.EqualTo(30f).Within(0.5f));
        }
    }
}
