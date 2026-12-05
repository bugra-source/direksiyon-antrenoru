using System.Collections.Generic;
using Ehliyet.Game.Performance;
using NUnit.Framework;

namespace Ehliyet.Game.Tests
{
    public class MirrorSchedulerTests
    {
        private const float Frame30 = 1f / 30f;

        private static int[] Run(MirrorScheduler scheduler, int mirrors, int frames, out int maxPerFrame,
            float dt = Frame30)
        {
            var counts = new int[mirrors];
            var due = new List<int>();
            maxPerFrame = 0;
            for (var f = 0; f < frames; f++)
            {
                scheduler.Tick(dt, due);
                if (due.Count > maxPerFrame) maxPerFrame = due.Count;
                foreach (var i in due) counts[i]++;
            }
            return counts;
        }

        [Test]
        public void FirstTick_RendersImmediately()
        {
            var scheduler = new MirrorScheduler(1, 20f, 2);
            var due = new List<int>();

            scheduler.Tick(Frame30, due);

            Assert.That(due, Is.EqualTo(new[] { 0 }));
        }

        [Test]
        public void TwentyHertz_At30Fps_AveragesTwoOfThreeFrames()
        {
            var counts = Run(new MirrorScheduler(1, 20f, 2), 1, 300, out _);

            Assert.That(counts[0], Is.InRange(198, 202));
        }

        [Test]
        public void LimitPerFrame_IsRespected_AndShared()
        {
            var counts = Run(new MirrorScheduler(3, 20f, 1), 3, 300, out var max);

            Assert.That(max, Is.EqualTo(1));
            Assert.That(counts[0] + counts[1] + counts[2], Is.InRange(298, 300));
            foreach (var count in counts) Assert.That(count, Is.InRange(98, 102));
        }

        [Test]
        public void ThreeMirrors_TwoPerFrame_AllReachTheirRate()
        {
            var counts = Run(new MirrorScheduler(3, 20f, 2), 3, 300, out var max);

            Assert.That(max, Is.EqualTo(2));
            foreach (var count in counts) Assert.That(count, Is.InRange(196, 202));
        }

        [Test]
        public void Hitch_DoesNotCauseBurst()
        {
            var scheduler = new MirrorScheduler(1, 10f, 2);
            Run(scheduler, 1, 30, out _);
            Run(scheduler, 1, 1, out _, 2f);

            var after = Run(scheduler, 1, 6, out _);

            Assert.That(after[0], Is.LessThanOrEqualTo(3));
        }

        [Test]
        public void NoMirrors_RendersNothing()
        {
            Run(new MirrorScheduler(0, 20f, 2), 0, 10, out var max);

            Assert.That(max, Is.Zero);
        }
    }
}
