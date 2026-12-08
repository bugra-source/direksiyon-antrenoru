using System;
using Ehliyet.Core.Maneuvers;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.Maneuvers
{
    public class HillCoachTests
    {
        private HillStartDefinition _hill;

        [SetUp]
        public void SetUp() => _hill = HillStartLoader.Load(TestData.ReadManeuverJson("hill-start"));

        private HillHint Hint(HillPhase phase, float clutch, float gas, bool brake, float speed = 0f) =>
            HillCoach.Hint(_hill, phase, clutch, gas, brake, speed);

        [Test]
        public void Waiting_AsksToStayOnTheBrake()
        {
            Assert.That(Hint(HillPhase.Waiting, 0f, 0f, true), Is.EqualTo(HillHint.WaitOnBrake));
            Assert.That(Hint(HillPhase.Waiting, 0f, 0f, false), Is.EqualTo(HillHint.PressBrake));
        }

        [Test]
        public void Go_WalksThroughTheSequence()
        {
            var bite = _hill.Controls.HoldPoint;

            Assert.That(Hint(HillPhase.Go, 0f, 0f, true), Is.EqualTo(HillHint.ClutchToBite));
            Assert.That(Hint(HillPhase.Go, bite, 0f, true), Is.EqualTo(HillHint.AddGas));
            Assert.That(Hint(HillPhase.Go, bite, 0.4f, true), Is.EqualTo(HillHint.ReleaseBrake));
            Assert.That(Hint(HillPhase.Go, bite, 0.4f, false), Is.EqualTo(HillHint.ReleaseClutchSlowly));
        }

        [Test]
        public void Go_WarnsAboutMistakes()
        {
            var bite = _hill.Controls.HoldPoint;

            Assert.That(Hint(HillPhase.Go, 1f, 0.4f, true), Is.EqualTo(HillHint.ClutchTooFar));
            Assert.That(Hint(HillPhase.Go, 0f, 0.4f, false), Is.EqualTo(HillHint.ClutchToBite));
            Assert.That(Hint(HillPhase.Go, bite, 0f, false), Is.EqualTo(HillHint.AddGas));
            Assert.That(Hint(HillPhase.Go, 0f, 0f, false, -0.5f), Is.EqualTo(HillHint.RollingBack));
        }

        [Test]
        public void Go_AsksForTheMissingChecksFirst_WhileOnTheBrake()
        {
            var pending = new[] { HillCodes.Signal, HillCodes.StartMirrors, HillCodes.Shoulder };
            HillHint With(int from, bool brake) => HillCoach.Hint(_hill, HillPhase.Go, 0f, 0f, brake, 0f,
                new ArraySegment<string>(pending, from, pending.Length - from));

            Assert.That(With(0, true), Is.EqualTo(HillHint.Signal));
            Assert.That(With(1, true), Is.EqualTo(HillHint.Mirrors));
            Assert.That(With(2, true), Is.EqualTo(HillHint.Shoulder));
            Assert.That(With(3, true), Is.EqualTo(HillHint.ClutchToBite));
            // Fren bırakılmışsa araç öncelikli: kontrol istenmez.
            Assert.That(With(0, false), Is.EqualTo(HillHint.AddGas));
        }

        [TestCase(HillPhase.Passed)]
        [TestCase(HillPhase.Failed)]
        public void Finished_HasNoHint(HillPhase phase)
        {
            Assert.That(Hint(phase, 0.5f, 0.5f, false), Is.EqualTo(HillHint.None));
        }
    }
}
