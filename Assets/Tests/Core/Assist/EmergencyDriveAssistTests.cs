using System;
using System.IO;
using Ehliyet.Core.Assist;
using Ehliyet.Core.Common;
using Ehliyet.Core.Exam;
using Ehliyet.Core.Maneuvers;
using Ehliyet.Core.Vehicles;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.Assist
{
    /// <summary>Gerçek otomatik taşıt ve gerçek ani fren ayarlarıyla senaryolar.</summary>
    public class EmergencyDriveAssistTests
    {
        private const float Dt = 0.02f;

        private Car _car;
        private EmergencyDriveAssist _assist;
        private EmergencyStopDefinition _scene;
        private ExamRules _rules;
        private EmergencyStopSession _session;
        private ObservationLog _observations;
        private VehicleEvents _seen;

        [SetUp]
        public void SetUp()
        {
            _scene = EmergencyStopLoader.Load(TestData.ReadManeuverJson("emergency-stop"));
            _rules = ExamRulesLoader.Load(File.ReadAllText("Assets/Data/Countries/TR/rules.json"));
            _car = new Car(TestData.LoadVehicle("b-automatic"));
            _assist = new EmergencyDriveAssist(_scene.Controls);
            _observations = new ObservationLog();
            _session = new EmergencyStopSession(_scene, _rules.EmergencyStop, _observations, 3);
            _seen = VehicleEvents.None;
        }

        private float Kmh => Units.MpsToKmh(_car.State.Speed);

        private void Run(float seconds, float gas, bool brake = false)
        {
            var steps = (int)Math.Round(seconds / Dt);
            for (int i = 0; i < steps; i++) Step(gas, brake);
        }

        private void Step(float gas, bool brake)
        {
            var inputs = _assist.Compute(Dt, AssistCommand.Emergency(gas, brake), 0f, _car.State);
            _car.Step(Dt, inputs);
            _seen |= _car.State.Events;
            _observations.Advance(Dt);
            _session.Step(Dt, _car.State, brake);
        }

        // Sürgüyü sabit tutup "DUR!"a kadar sür.
        private void DriveUntilSignal(float gas)
        {
            var guard = 0;
            while (_session.Phase == EmergencyPhase.Approach && guard++ < 50 * 120) Step(gas, false);
            Assert.That(_session.Phase, Is.EqualTo(EmergencyPhase.Signaled), "signal never came");
        }

        [Test]
        public void NoCommand_StartsEngine_SelectsDrive_AndStaysStill()
        {
            Run(4f, 0f);

            Assert.That(_car.State.EngineRunning, Is.True);
            Assert.That(_car.State.Gear, Is.EqualTo(GearPosition.Drive));
            Assert.That(_car.State.SignedDistance, Is.EqualTo(0f).Within(0.05f));
            Assert.That(_seen & VehicleEvents.EngineStartRejected, Is.EqualTo(VehicleEvents.None));
        }

        [Test]
        public void SliderMapsToTargetSpeed()
        {
            Assert.That(_assist.TargetSpeed(0f), Is.EqualTo(0f));
            Assert.That(_assist.TargetSpeed(_scene.Controls.GasDeadZone * 0.9f), Is.EqualTo(0f));
            Assert.That(_assist.TargetSpeed(1f), Is.EqualTo(_scene.Controls.MaxSpeed).Within(1e-4f));
            Assert.That(_assist.TargetSpeed(0.5f), Is.InRange(0.3f * _scene.Controls.MaxSpeed,
                0.7f * _scene.Controls.MaxSpeed));
        }

        [Test]
        public void FullSlider_ReachesThirtyKmhQuickly_AndSettlesNearMaxSpeed()
        {
            Run(5f, 1f);
            Assert.That(Kmh, Is.GreaterThan(30f));
            Assert.That(_car.State.SignedDistance, Is.LessThan(_scene.RoadLength * 0.2f));

            Run(20f, 1f);
            Assert.That(Kmh, Is.EqualTo(Units.MpsToKmh(_scene.Controls.MaxSpeed)).Within(2f));
        }

        [Test]
        public void EmergencyBrake_FromThirtyKmh_StopsFarInsideTheLimit()
        {
            DriveUntilSignal(0.75f);
            Assert.That(Kmh, Is.GreaterThanOrEqualTo(30f - 0.5f));

            Run(0.8f, 0.75f);
            Run(10f, 0.75f, brake: true);

            Assert.That(_session.Phase, Is.EqualTo(EmergencyPhase.Stopped));
            Assert.That(_session.StopDistance, Is.LessThan(_session.MaxStopDistance * 0.7f));
            Assert.That(_session.ReactionTime, Is.EqualTo(0.8f).Within(0.1f));
        }

        [Test]
        public void SliderHeldWithoutBraking_FailsAtTheEndOfTheRoad()
        {
            DriveUntilSignal(0.75f);
            Run(40f, 0.75f);

            Assert.That(_session.Failure, Is.EqualTo(EmergencyFailure.NotStopped));
        }

        [Test]
        public void ReleasingTheSlider_StopsSoftly_AndHolds()
        {
            Run(8f, 0.6f);
            Assert.That(Kmh, Is.GreaterThan(15f));

            Run(15f, 0f);

            Assert.That(Math.Abs(_car.State.Speed), Is.LessThan(0.05f));
            var rest = _car.State.SignedDistance;
            Run(5f, 0f);
            Assert.That(_car.State.SignedDistance, Is.EqualTo(rest).Within(0.05f), "car must not creep");
        }

        [Test]
        public void BrakeButton_WinsOverTheSlider_AndNeverGivesThrottle()
        {
            Run(6f, 1f);

            Run(1f, 1f, brake: true);

            Assert.That(Kmh, Is.LessThan(Units.MpsToKmh(_scene.Controls.MaxSpeed) - 10f));
        }

        [Test]
        public void StopThenMoveOff_AfterTheChecks_CompletesTheManeuver()
        {
            DriveUntilSignal(0.75f);
            Run(0.8f, 0.75f);
            Run(10f, 0.75f, brake: true);
            Assert.That(_session.Phase, Is.EqualTo(EmergencyPhase.Stopped));

            _observations.RecordSignal(_scene.Checks.StartSignal);
            foreach (var m in _scene.Checks.StartMirrors) _observations.RecordGlance(m);
            _observations.RecordGlance(_scene.Checks.StartShoulder);
            Run(8f, 0.4f);

            Assert.That(_session.Phase, Is.EqualTo(EmergencyPhase.Passed));
            Assert.That(_session.Log, Is.Empty);
        }

        [Test]
        public void Halted_IgnoresTheSliderAndTheButton_AndBrakes()
        {
            Run(5f, 1f);
            _assist.Halted = true;

            var inputs = _assist.Compute(Dt, AssistCommand.Emergency(1f, true), 0f, _car.State);

            Assert.That(inputs.Throttle, Is.EqualTo(0f));
            Assert.That(inputs.Brake, Is.EqualTo(_scene.Controls.BrakePedal));
            Assert.That(_assist.BrakeApplied, Is.False, "the driver did not press the button");
        }

        [Test]
        public void Halted_StopsTheCarFromSpeed_AndHoldsIt()
        {
            Run(5f, 1f);
            Assert.That(Kmh, Is.GreaterThan(30f));
            _assist.Halted = true;

            Run(8f, 1f);

            Assert.That(Math.Abs(_car.State.Speed), Is.LessThan(0.05f));
            var rest = _car.State.SignedDistance;
            Run(5f, 1f);
            Assert.That(_car.State.SignedDistance, Is.EqualTo(rest).Within(0.05f), "car must not creep");
        }

        [Test]
        public void Reset_ClearsHalted()
        {
            _assist.Halted = true;

            _assist.Reset();

            Assert.That(_assist.Halted, Is.False);
        }

        // Sahnedeki bağlantının aynısı: oturum başarısız olunca yardımcı aracı durdurur.
        [Test]
        public void FailedAttempt_WithTheSliderStillHeld_ComesToRest()
        {
            DriveUntilSignal(0.75f);
            var guard = 0;
            while (_session.Phase != EmergencyPhase.Failed && guard++ < 50 * 120) Step(0.75f, false);
            Assert.That(_session.Phase, Is.EqualTo(EmergencyPhase.Failed));
            var failedAt = _car.State.SignedDistance;

            for (int i = 0; i < 50 * 10; i++)
            {
                _assist.Halted = _session.Phase == EmergencyPhase.Failed;
                Step(0.75f, false);
            }

            Assert.That(Math.Abs(_car.State.Speed), Is.LessThan(0.05f));
            Assert.That(_car.State.SignedDistance - failedAt, Is.LessThan(_session.MaxStopDistance));
        }

        // Hoca gösterimi: kayıt, sabit "DUR!" mesafesiyle oynatılınca hata kodu üretmeden tamamlanır.
        [Test]
        public void DemoRecording_PlaysThroughToPassed_WithNoCodes()
        {
            var recording = InputRecording.FromJson(TestData.ReadManeuverJson("emergency-stop-demo"));
            Assert.That(recording.VehicleId, Is.EqualTo("b-automatic"));
            Assert.That(recording.Step, Is.EqualTo(Dt).Within(1e-6f));

            _session.Restart(_scene.DemoSignalDistance);
            var playback = new InputPlayback(recording);
            while (playback.TryNext(out var segment))
            {
                if (playback.IsSegmentStart)
                {
                    if (segment.Signal != null)
                        _observations.RecordSignal(segment.Signal.Value);
                    if (segment.Glance != null) _observations.RecordGlance(segment.Glance.Value);
                }
                var inputs = _assist.Compute(Dt, AssistCommand.Emergency(segment.Gas, segment.Brake), 0f, _car.State);
                _car.Step(Dt, inputs);
                _observations.Advance(Dt);
                _session.Step(Dt, _car.State, _assist.BrakeApplied);
            }

            Assert.That(_session.Phase, Is.EqualTo(EmergencyPhase.Passed));
            Assert.That(_session.Log, Is.Empty);
            Assert.That(_session.HasBraked, Is.True);
            Assert.That(_session.StopDistance, Is.LessThan(_session.MaxStopDistance));
        }

        [Test]
        public void DemoSignalDistance_IsInsideTheRange_AndEveryDemoKeyIsInTheLanguageFile()
        {
            Assert.That(_scene.DemoSignalDistance, Is.InRange(_scene.SignalDistanceMin, _scene.SignalDistanceMax));

            var texts = Ehliyet.Core.Localization.JsonLocalizer.Load(
                File.ReadAllText("Assets/Data/Localization/tr.json"), "tr");
            var recording = InputRecording.FromJson(TestData.ReadManeuverJson("emergency-stop-demo"));
            foreach (var segment in recording.Segments)
                Assert.That(texts.Get(segment.TextKey), Does.Not.StartWith("["), segment.TextKey);
            foreach (var key in new[] { "emergency.demo", "demo.emergency.passed", "demo.emergency.your_turn" })
                Assert.That(texts.Get(key), Does.Not.StartWith("["), key);
        }
    }
}
