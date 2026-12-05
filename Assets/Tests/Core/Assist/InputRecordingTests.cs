using System;
using System.IO;
using System.Linq;
using Ehliyet.Core.Assist;
using Ehliyet.Core.Data;
using Ehliyet.Core.Exam;
using Ehliyet.Core.Localization;
using Ehliyet.Core.Maneuvers;
using Ehliyet.Core.Vehicles;
using Ehliyet.Core.World;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.Assist
{
    /// <summary>Kayıt/oynatma ve ideal park gösterimi (gerçek veriyle).</summary>
    public class InputRecordingTests
    {
        private const float Dt = 0.02f;
        private const string DemoPath = "Assets/Data/Countries/TR/maneuvers/parallel-park-demo.json";

        private ParallelParkDefinition _park;
        private VehicleDefinition _vehicle;
        private ParallelParkLayout _layout;
        private ExamRules _rules;

        private sealed class Run
        {
            public Car Car;
            public DrivingWorld World;
            public ParallelParkSession Session;
            public bool Touched;
        }

        [SetUp]
        public void SetUp()
        {
            _park = ParallelParkLoader.Load(TestData.ReadManeuverJson("parallel-park"));
            _vehicle = TestData.LoadVehicle("b-automatic");
            _layout = ParallelParkLayout.Build(_park, _vehicle.Body);
            _rules = ExamRulesLoader.Load(File.ReadAllText("Assets/Data/Countries/TR/rules.json"));
        }

        private Run Play(InputRecording recording)
        {
            var run = new Run { Car = new Car(_vehicle) };
            run.World = new DrivingWorld(run.Car, _layout.CreateObstacles());
            run.World.Teleport(_layout.StartPose);
            run.Session = new ParallelParkSession(_park, _layout, _rules.ParallelPark);
            var assist = new CreepDriveAssist(_park.CreepAssist);
            var playback = new InputPlayback(recording);
            while (playback.TryNext(out var segment))
            {
                var inputs = assist.Compute(Dt, AssistCommand.Creep(segment.Move), segment.Steer, run.Car.State);
                run.World.Step(Dt, inputs);
                run.Touched |= run.World.CurrentContacts.Count > 0;
                run.Session.Step(run.Car.GetFootprint(), run.Car.State.Speed, run.Car.State.SignedDistance);
            }
            return run;
        }

        [Test]
        public void Recorder_MergesRepeats_AndPlaybackReturnsEveryStep()
        {
            var recorder = new InputRecorder();
            Assert.That(recorder.HasMovement, Is.False);
            for (int i = 0; i < 3; i++) recorder.Add(0f, 0f);
            for (int i = 0; i < 2; i++) recorder.Add(0.5f, -1f);
            var recording = recorder.Build("b-automatic", Dt);

            Assert.That(recording.Segments.Select(s => s.Steps), Is.EqualTo(new[] { 3, 2 }));
            Assert.That(recorder.HasMovement, Is.True);

            var playback = new InputPlayback(recording);
            var moves = 0;
            var count = 0;
            while (playback.TryNext(out var segment))
            {
                count++;
                if (segment.Move < 0f) moves++;
            }
            Assert.That(count, Is.EqualTo(recording.TotalSteps));
            Assert.That(moves, Is.EqualTo(2));
        }

        [Test]
        public void RecordedDrive_ReplaysToExactlyTheSameResult_AlsoAfterJson()
        {
            var recorder = new InputRecorder();
            var car = new Car(_vehicle);
            car.Teleport(_layout.StartPose);
            var assist = new CreepDriveAssist(_park.CreepAssist);
            var random = new Random(3);
            float steer = 0f, move = 0f;
            for (int i = 0; i < 1500; i++)
            {
                // Parmak gibi: arada bir yeni, kesirli komut.
                if (i % 60 == 0)
                {
                    steer = (float)(random.NextDouble() * 2.0 - 1.0);
                    move = (float)(random.NextDouble() * 2.0 - 1.0);
                }
                recorder.Add(steer, move);
                car.Step(Dt, assist.Compute(Dt, AssistCommand.Creep(move), steer, car.State));
            }

            var json = recorder.Build("b-automatic", Dt).ToJson();
            var replay = Play(InputRecording.FromJson(json));

            Assert.That(replay.Car.State.Pose.RearAxle.X, Is.EqualTo(car.State.Pose.RearAxle.X));
            Assert.That(replay.Car.State.Pose.RearAxle.Y, Is.EqualTo(car.State.Pose.RearAxle.Y));
            Assert.That(replay.Car.State.Pose.Heading, Is.EqualTo(car.State.Pose.Heading));
        }

        [TestCase("{\"vehicle\":\"x\",\"step\":0.02,\"segments\":[]}")]
        [TestCase("{\"vehicle\":\"x\",\"step\":0,\"segments\":[{\"steer\":0,\"move\":0,\"steps\":1}]}")]
        [TestCase("{\"vehicle\":\"x\",\"step\":0.02,\"segments\":[{\"steer\":2,\"move\":0,\"steps\":1}]}")]
        [TestCase("{\"vehicle\":\"x\",\"step\":0.02,\"segments\":[{\"steer\":0,\"move\":0,\"steps\":0}]}")]
        public void BrokenRecording_IsRejected(string json)
        {
            Assert.Throws<DataException>(() => InputRecording.FromJson(json));
        }

        [Test]
        public void ParkDemo_ParksCorrectly_InOneEntry_WithoutTouching()
        {
            var demo = InputRecording.FromJson(File.ReadAllText(DemoPath));
            Assert.That(demo.VehicleId, Is.EqualTo(_vehicle.Id));
            Assert.That(demo.Step, Is.EqualTo(Dt));

            var run = Play(demo);

            Assert.That(run.Touched, Is.False);
            Assert.That(run.Session.CanFinish, Is.True);
            Assert.That(run.Session.Finish(run.Car.GetFootprint()), Is.True);
            Assert.That(run.Session.Violations, Is.Empty);
            Assert.That(run.Session.EntryAttempts, Is.EqualTo(1));
            Assert.That(run.Session.MovesInside, Is.EqualTo(0));
            // Gösterim sınıra dayanmasın: kaldırım payı rahat olmalı.
            Assert.That(run.Session.CurbDistance, Is.LessThan(_rules.ParallelPark.MaxCurbDistance - 0.1f));
        }

        [Test]
        public void ParkDemo_EveryHint_HasAText()
        {
            var texts = JsonLocalizer.Load(File.ReadAllText("Assets/Data/Localization/tr.json"), "tr");
            var demo = InputRecording.FromJson(File.ReadAllText(DemoPath));

            foreach (var segment in demo.Segments)
                Assert.That(texts.Get(segment.TextKey), Does.Not.StartWith("["), segment.TextKey);
        }
    }
}
