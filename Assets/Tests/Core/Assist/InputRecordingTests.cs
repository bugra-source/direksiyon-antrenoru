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

        private const string HillDemoPath = "Assets/Data/Countries/TR/maneuvers/hill-start-demo.json";

        private ParallelParkDefinition _park;
        private VehicleDefinition _vehicle;
        private ParallelParkLayout _layout;
        private ExamRules _rules;

        private sealed class Run
        {
            public ObservationLog Observations;
            public TurnSignal Signal;
            public string SignalCancelledAt;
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
            // Gösterim kaydında sinyal henüz yok (5. adım): sürücü geri gitmeden sağ sinyali vermiş sayılır.
            run.Observations = new ObservationLog();
            run.Signal = new TurnSignal(_vehicle.Signal);
            run.Signal.Toggle(SignalSide.Right);
            run.Observations.RecordSignal(run.Signal.Side);
            run.Session = new ParallelParkSession(_park, _layout, _rules.ParallelPark, run.Observations);
            var assist = new CreepDriveAssist(_park.CreepAssist);
            var playback = new InputPlayback(recording);
            while (playback.TryNext(out var segment))
            {
                var inputs = assist.Compute(Dt, AssistCommand.Creep(segment.Move), segment.Steer, run.Car.State);
                run.World.Step(Dt, inputs);
                run.Touched |= run.World.CurrentContacts.Count > 0;
                if (run.Signal.Step(Dt, run.Car.State.WheelAngle))
                {
                    run.Observations.RecordSignal(run.Signal.Side);
                    run.SignalCancelledAt = segment.TextKey;
                }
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

        // Park sırasında sağa kırıp direksiyon ortadan geçince sinyal kendiliğinden kapanır; sonradan
        // tam sola kırmak onu geri açmaz ve yaklaşma sinyali hatası yazılmaz.
        [Test]
        public void ParkDemo_RightSignalCancelsWhenSteeringComesBackThroughCentre()
        {
            var run = Play(InputRecording.FromJson(File.ReadAllText(DemoPath)));

            Assert.That(run.SignalCancelledAt, Is.EqualTo("demo.park.straighten"));
            Assert.That(run.Signal.Side, Is.EqualTo(SignalSide.None));
            Assert.That(run.Observations.Signal, Is.EqualTo(SignalSide.None));
            Assert.That(run.Session.Violations, Is.Empty);
        }

        [Test]
        public void Playback_RampsFromThePreviousValue()
        {
            var playback = new InputPlayback(InputRecording.FromJson(
                "{\"vehicle\":\"x\",\"step\":0.02,\"segments\":[{\"clutch\":0.2,\"steps\":1}," +
                "{\"clutch\":1,\"brake\":true,\"rampSteps\":4,\"steps\":5}]}"));
            var seen = new System.Collections.Generic.List<float>();
            while (playback.TryNext(out var segment)) seen.Add(segment.Clutch);

            Assert.That(seen, Is.EqualTo(new[] { 0.2f, 0.4f, 0.6f, 0.8f, 1f, 1f }).Within(1e-5f));
        }

        [Test]
        public void HillDemo_WaitsAndStartsCleanly_ThenStops()
        {
            var demo = InputRecording.FromJson(File.ReadAllText(HillDemoPath));
            var hill = HillStartLoader.Load(TestData.ReadManeuverJson("hill-start"));
            var vehicle = TestData.LoadVehicle("b-manual");
            Assert.That(demo.VehicleId, Is.EqualTo(vehicle.Id));
            Assert.That(demo.Step, Is.EqualTo(Dt));

            var car = new Car(vehicle, new ConstantGradeRoad(System.Numerics.Vector2.UnitX, hill.Grade));
            var session = new HillStartSession(hill, _rules.HillStart, hill.PracticeWaitTime);
            var assist = new HillDriveAssist(hill.Controls);
            var playback = new InputPlayback(demo);
            var passedWhileWaiting = false;
            var lowest = 0f;
            var spun = false;
            var stalled = false;
            while (playback.TryNext(out var segment))
            {
                var command = AssistCommand.Hill(segment.Clutch, segment.Gas, segment.Brake);
                car.Step(Dt, assist.Compute(Dt, command, 0f, car.State));
                session.Step(Dt, car.State, false);
                // Hoca, süre dolmadan frenden ayağını çekmemeli.
                passedWhileWaiting |= session.Phase == HillPhase.Waiting && !segment.Brake;
                lowest = Math.Min(lowest, car.State.SignedDistance);
                spun |= car.State.WheelSpinning;
                stalled |= car.State.Has(VehicleEvents.Stalled);
            }

            Assert.That(stalled, Is.False, "stop");
            Assert.That(spun, Is.False, "patinaj");
            Assert.That(session.Phase, Is.EqualTo(HillPhase.Passed), session.Failure.ToString());
            Assert.That(session.StartedEarly, Is.False);
            Assert.That(passedWhileWaiting, Is.False);
            Assert.That(-lowest, Is.LessThan(0.1f), "geri kaçırma (m)");
            Assert.That(car.State.Speed, Is.EqualTo(0f).Within(0.05f), "sonda durmalı");
            // Araç bitiş çizgisinin hemen ötesinde dursun (ekrandan çıkmasın).
            Assert.That(car.State.SignedDistance, Is.LessThan(hill.FinishDistance + 3f));
        }

        [Test]
        public void HillDemo_EveryHint_HasAText()
        {
            var texts = JsonLocalizer.Load(File.ReadAllText("Assets/Data/Localization/tr.json"), "tr");
            var demo = InputRecording.FromJson(File.ReadAllText(HillDemoPath));

            foreach (var segment in demo.Segments)
                Assert.That(texts.Get(segment.TextKey), Does.Not.StartWith("["), segment.TextKey);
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
