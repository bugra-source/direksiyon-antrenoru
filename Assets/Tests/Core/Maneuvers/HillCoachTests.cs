using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using Ehliyet.Core.Assist;
using Ehliyet.Core.Exam;
using Ehliyet.Core.Maneuvers;
using Ehliyet.Core.Vehicles;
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

        [TestCase(HillHint.PressBrake, 1)]
        [TestCase(HillHint.WaitOnBrake, 1)]
        [TestCase(HillHint.ClutchToBite, 2)]
        [TestCase(HillHint.ClutchTooFar, 2)]
        [TestCase(HillHint.AddGas, 3)]
        [TestCase(HillHint.ReleaseBrake, 4)]
        [TestCase(HillHint.ReleaseClutchSlowly, 5)]
        [TestCase(HillHint.RollingBack, 0)]
        [TestCase(HillHint.Signal, 0)]
        [TestCase(HillHint.None, 0)]
        public void StepOf_NumbersTheStartingSequence(HillHint hint, int step)
        {
            Assert.That(HillCoach.StepOf(hint), Is.EqualTo(step));
        }

        // Doğru sırayla süren sürücü (hoca kaydı, gerçek araç) adımları 1'den 5'e sırayla görür.
        [Test]
        public void FollowingTheDemo_WalksTheStepsInOrder()
        {
            var demo = InputRecording.FromJson(TestData.ReadManeuverJson("hill-start-demo"));
            var car = new Car(TestData.LoadVehicle("b-manual"),
                new ConstantGradeRoad(Vector2.UnitX, _hill.Grade));
            var rules = ExamRulesLoader.Load(File.ReadAllText("Assets/Data/Countries/TR/rules.json")).HillStart;
            var observations = new ObservationLog();
            var session = new HillStartSession(_hill, rules, observations, _hill.PracticeWaitTime);
            var assist = new HillDriveAssist(_hill.Controls);
            var playback = new InputPlayback(demo);
            var steps = new List<int>();
            while (playback.TryNext(out var segment))
            {
                if (playback.IsSegmentStart)
                {
                    if (segment.Signal != null) observations.RecordSignal(segment.Signal.Value);
                    if (segment.Glance != null) observations.RecordGlance(segment.Glance.Value);
                }
                car.Step(demo.Step, assist.Compute(demo.Step,
                    AssistCommand.Hill(segment.Clutch, segment.Gas, segment.Brake), 0f, car.State));
                session.Step(demo.Step, car.State, false);
                var step = HillCoach.StepOf(HillCoach.Hint(_hill, session.Phase, segment.Clutch, segment.Gas,
                    segment.Brake, car.State.Speed, session.PendingChecks));
                if (step != 0 && (steps.Count == 0 || steps[steps.Count - 1] != step))
                    steps.Add(step);
            }

            Assert.That(steps, Is.EqualTo(new[] { 1, 2, 3, 4, 5 }));
        }

        [TestCase(HillPhase.Passed)]
        [TestCase(HillPhase.Failed)]
        public void Finished_HasNoHint(HillPhase phase)
        {
            Assert.That(Hint(phase, 0.5f, 0.5f, false), Is.EqualTo(HillHint.None));
        }
    }
}
