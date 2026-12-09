using System;
using System.IO;
using System.Linq;
using System.Numerics;
using Ehliyet.Core.Data;
using Ehliyet.Core.Exam;
using Ehliyet.Core.Localization;
using Ehliyet.Core.Maneuvers;
using Ehliyet.Core.Vehicles;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.Maneuvers
{
    public class EmergencyStopSessionTests
    {
        private const float Dt = 0.02f;

        private EmergencyStopDefinition _scene;
        private ExamRules _rules;
        private EmergencyStopSession _session;
        private ObservationLog _observations;
        private float _distance;
        private float _speed;

        [SetUp]
        public void SetUp()
        {
            _scene = EmergencyStopLoader.Load(TestData.ReadManeuverJson("emergency-stop"));
            _rules = ExamRulesLoader.Load(File.ReadAllText("Assets/Data/Countries/TR/rules.json"));
            _observations = new ObservationLog();
            _session = new EmergencyStopSession(_scene, _rules.EmergencyStop, _observations, 7);
            _distance = 0f;
            _speed = 0f;
        }

        private float Trigger => _rules.EmergencyStop.TriggerSpeed;

        private VehicleState State(VehicleEvents events = VehicleEvents.None) =>
            new VehicleState(new VehiclePose(Vector2.Zero, 0f), _speed, 0f, 0f, true, GearPosition.Drive, 1,
                0f, _distance, 0f, events);

        /// <summary>Sabit hızla ilerler: her adımda hız * dt kadar yol.</summary>
        private void Drive(float seconds, float speed, bool brake = false)
        {
            _speed = speed;
            var steps = (int)Math.Round(seconds / Dt);
            for (int i = 0; i < steps; i++)
            {
                _distance += speed * Dt;
                _session.Step(Dt, State(), brake);
            }
        }

        private void DriveMeters(float meters, float speed, bool brake = false) =>
            Drive(meters / speed, speed, brake);

        private void RaiseSignal()
        {
            var guard = 0;
            while (_session.Phase == EmergencyPhase.Approach && guard++ < 100000)
                Drive(Dt, Trigger + 1f);
            Assert.That(_session.Phase, Is.EqualTo(EmergencyPhase.Signaled));
        }

        private void StopCar()
        {
            _speed = 0f;
            _session.Step(Dt, State(), false);
        }

        [Test]
        public void Rules_TriggerSpeedIsThirtyKmh_AndEveryCodeExistsInTheRules()
        {
            Assert.That(_rules.EmergencyStop.TriggerSpeed, Is.EqualTo(30f / 3.6f).Within(1e-4f));
            foreach (var field in typeof(EmergencyCodes).GetFields())
                Assert.That(_rules.FindError((string)field.GetRawConstantValue()), Is.Not.Null);
        }

        [Test]
        public void SignalColors_FollowTheForm()
        {
            Assert.That(_rules.FindError(EmergencyCodes.NotStopped).Color, Is.EqualTo(ErrorColor.Red));
            Assert.That(_rules.FindError(EmergencyCodes.Stalled).Color, Is.EqualTo(ErrorColor.Yellow));
            Assert.That(_rules.FindError(EmergencyCodes.StartSignal).Color, Is.EqualTo(ErrorColor.Red));
            Assert.That(_rules.FindError(EmergencyCodes.StartMirrors).Color, Is.EqualTo(ErrorColor.Red));
            Assert.That(_rules.FindError(EmergencyCodes.Shoulder).Color, Is.EqualTo(ErrorColor.Yellow));
        }

        [Test]
        public void SignalDistance_IsSeeded_AndInsideTheConfiguredRange()
        {
            var again = new EmergencyStopSession(_scene, _rules.EmergencyStop, new ObservationLog(), 7);
            var other = new EmergencyStopSession(_scene, _rules.EmergencyStop, new ObservationLog(), 8);

            Assert.That(again.SignalDistance, Is.EqualTo(_session.SignalDistance));
            Assert.That(other.SignalDistance, Is.Not.EqualTo(_session.SignalDistance));
            for (var seed = 0; seed < 50; seed++)
            {
                var s = new EmergencyStopSession(_scene, _rules.EmergencyStop, new ObservationLog(), seed);
                Assert.That(s.SignalDistance, Is.InRange(_scene.SignalDistanceMin, _scene.SignalDistanceMax));
            }
        }

        [Test]
        public void Restart_DrawsFromTheSameStream_OrTakesAFixedDistance()
        {
            var first = _session.SignalDistance;
            _session.Restart();
            var second = _session.SignalDistance;

            Assert.That(second, Is.Not.EqualTo(first));

            var replay = new EmergencyStopSession(_scene, _rules.EmergencyStop, new ObservationLog(), 7);
            replay.Restart();
            Assert.That(replay.SignalDistance, Is.EqualTo(second));

            _session.Restart(33f);
            Assert.That(_session.SignalDistance, Is.EqualTo(33f));
        }

        [Test]
        public void BelowTriggerSpeed_NoSignalEver()
        {
            DriveMeters(_scene.SignalDistanceMax * 3f, Trigger - 0.5f);

            Assert.That(_session.Phase, Is.EqualTo(EmergencyPhase.Approach));
            Assert.That(_session.ArmedDistance, Is.EqualTo(0f));
        }

        [Test]
        public void AtTriggerSpeed_SignalComesAfterTheDrawnDistance_AndNotBefore()
        {
            _session.Restart(30f);
            DriveMeters(29f, Trigger);
            Assert.That(_session.Phase, Is.EqualTo(EmergencyPhase.Approach));

            DriveMeters(2f, Trigger);
            Assert.That(_session.Phase, Is.EqualTo(EmergencyPhase.Signaled));
            Assert.That(_session.SignalRaised, Is.True);
            Assert.That(_session.SignalPoint, Is.EqualTo(30f).Within(0.5f));
        }

        [Test]
        public void SlowingDown_PausesTheCount_DoesNotResetIt()
        {
            _session.Restart(30f);
            DriveMeters(20f, Trigger);
            DriveMeters(50f, Trigger - 2f);
            Assert.That(_session.Phase, Is.EqualTo(EmergencyPhase.Approach));
            Assert.That(_session.ArmedDistance, Is.EqualTo(20f).Within(0.3f));

            DriveMeters(11f, Trigger);
            Assert.That(_session.Phase, Is.EqualTo(EmergencyPhase.Signaled));
        }

        [Test]
        public void BrakingAndStoppingInTime_MeasuresReactionAndDistance()
        {
            RaiseSignal();
            Drive(0.8f, Trigger + 1f);
            var brakeAt = _distance;
            Drive(Dt, Trigger + 1f, brake: true);
            DriveMeters(8f, 4f, brake: true);
            StopCar();

            Assert.That(_session.Phase, Is.EqualTo(EmergencyPhase.Stopped));
            Assert.That(_session.HasBraked, Is.True);
            Assert.That(_session.ReactionTime, Is.EqualTo(0.82f).Within(0.05f));
            Assert.That(_session.BrakeSpeed, Is.EqualTo(Trigger + 1f).Within(1e-4f));
            Assert.That(_session.StopDistance, Is.EqualTo(_distance - brakeAt).Within(0.2f));
            Assert.That(_session.StopDistance, Is.LessThan(_session.MaxStopDistance));
            Assert.That(_session.Log, Is.Empty);
        }

        [Test]
        public void BrakingButNotStoppingWithinTheLimit_FailsRed()
        {
            RaiseSignal();
            Drive(Dt, Trigger + 1f, brake: true);
            DriveMeters(_session.MaxStopDistance + 1f, 5f, brake: true);

            Assert.That(_session.Phase, Is.EqualTo(EmergencyPhase.Failed));
            Assert.That(_session.Failure, Is.EqualTo(EmergencyFailure.NotStopped));
            Assert.That(_session.Log, Is.EqualTo(new[] { EmergencyCodes.NotStopped }));
        }

        [Test]
        public void StoppingExactlyWithinTheLimit_IsNotAFailure()
        {
            RaiseSignal();
            Drive(Dt, Trigger + 1f, brake: true);
            DriveMeters(_session.MaxStopDistance - 1f, 5f, brake: true);
            StopCar();

            Assert.That(_session.Phase, Is.EqualTo(EmergencyPhase.Stopped));
        }

        [Test]
        public void NeverBraking_ReachingTheEndOfTheRoad_FailsRed()
        {
            RaiseSignal();
            DriveMeters(_scene.RoadLength + 1f, Trigger + 1f);

            Assert.That(_session.Failure, Is.EqualTo(EmergencyFailure.NotStopped));
        }

        [Test]
        public void ReactionTimeIsOnlyMeasured_SlowReactionStillPassesIfTheCarStopsInTime()
        {
            RaiseSignal();
            Drive(3f, Trigger + 1f);
            Drive(Dt, Trigger + 1f, brake: true);
            DriveMeters(6f, 4f, brake: true);
            StopCar();

            Assert.That(_session.Phase, Is.EqualTo(EmergencyPhase.Stopped));
            Assert.That(_session.ReactionTime, Is.GreaterThan(2.9f));
        }

        [Test]
        public void StoppingWithoutTheBrakeButton_CountsAsStopped_WithNoReaction()
        {
            RaiseSignal();
            StopCar();

            Assert.That(_session.Phase, Is.EqualTo(EmergencyPhase.Stopped));
            Assert.That(_session.HasBraked, Is.False);
            Assert.That(_session.ReactionTime, Is.EqualTo(0f));
        }

        [Test]
        public void Stalling_FailsYellow_InAnyPhase()
        {
            _session.Step(Dt, State(VehicleEvents.Stalled), false);

            Assert.That(_session.Failure, Is.EqualTo(EmergencyFailure.Stalled));
            Assert.That(_session.Log, Is.EqualTo(new[] { EmergencyCodes.Stalled }));
        }

        private void StopAndMoveOff(bool signal, bool mirrors, bool shoulder)
        {
            RaiseSignal();
            Drive(Dt, Trigger + 1f, brake: true);
            DriveMeters(5f, 4f, brake: true);
            StopCar();
            Assert.That(_session.Phase, Is.EqualTo(EmergencyPhase.Stopped));

            if (signal) _observations.RecordSignal(_scene.Checks.StartSignal);
            if (mirrors)
                foreach (var m in _scene.Checks.StartMirrors) _observations.RecordGlance(m);
            if (shoulder) _observations.RecordGlance(_scene.Checks.StartShoulder);

            DriveMeters(_scene.FinishDistance + 0.5f, 1.5f);
        }

        [Test]
        public void MoveOff_WithAllChecks_PassesWithNoCodes()
        {
            StopAndMoveOff(true, true, true);

            Assert.That(_session.Phase, Is.EqualTo(EmergencyPhase.Passed));
            Assert.That(_session.StartChecked, Is.True);
            Assert.That(_session.Log, Is.Empty);
        }

        [Test]
        public void MoveOff_WithoutAnyCheck_LogsSignalMirrorsAndShoulder_ButStillCompletes()
        {
            StopAndMoveOff(false, false, false);

            Assert.That(_session.Phase, Is.EqualTo(EmergencyPhase.Passed));
            Assert.That(_session.Log, Is.EqualTo(new[]
            {
                EmergencyCodes.StartSignal, EmergencyCodes.StartMirrors, EmergencyCodes.Shoulder
            }));
        }

        [TestCase(true, true, false, EmergencyCodes.Shoulder)]
        [TestCase(false, true, true, EmergencyCodes.StartSignal)]
        [TestCase(true, false, true, EmergencyCodes.StartMirrors)]
        public void MoveOff_MissingOneCheck_LogsOnlyThatCode(bool signal, bool mirrors, bool shoulder, string code)
        {
            StopAndMoveOff(signal, mirrors, shoulder);

            Assert.That(_session.Log, Is.EqualTo(new[] { code }));
        }

        [Test]
        public void GlancesBeforeTheStop_DoNotCount()
        {
            RaiseSignal();
            foreach (var m in _scene.Checks.StartMirrors) _observations.RecordGlance(m);
            _observations.RecordGlance(_scene.Checks.StartShoulder);
            _observations.RecordSignal(_scene.Checks.StartSignal);
            Drive(Dt, Trigger + 1f, brake: true);
            DriveMeters(5f, 4f, brake: true);
            StopCar();
            DriveMeters(_scene.FinishDistance + 0.5f, 1.5f);

            Assert.That(_session.Log, Is.EqualTo(new[]
            {
                EmergencyCodes.StartMirrors, EmergencyCodes.Shoulder
            }));
        }

        [Test]
        public void PendingChecks_ListsWhatIsMissing_OnlyWhileStopped()
        {
            Assert.That(_session.PendingChecks, Is.Empty);
            RaiseSignal();
            Assert.That(_session.PendingChecks, Is.Empty);
            Drive(Dt, Trigger + 1f, brake: true);
            DriveMeters(5f, 4f, brake: true);
            StopCar();

            Assert.That(_session.PendingChecks.Count, Is.EqualTo(3));
            _observations.RecordSignal(_scene.Checks.StartSignal);
            Assert.That(_session.PendingChecks.Contains(EmergencyCodes.StartSignal), Is.False);
        }

        [Test]
        public void Restart_ClearsTheAttempt_AndCountsOnlyUsedAttempts()
        {
            Assert.That(_session.Attempt, Is.EqualTo(0));
            _session.Restart();
            Assert.That(_session.Attempt, Is.EqualTo(0));

            RaiseSignal();
            _session.Restart();

            Assert.That(_session.Attempt, Is.EqualTo(1));
            Assert.That(_session.Phase, Is.EqualTo(EmergencyPhase.Approach));
            Assert.That(_session.SignalRaised, Is.False);
            Assert.That(_session.ArmedDistance, Is.EqualTo(0f));
        }

        [Test]
        public void Discard_DoesNotCountTheAttempt()
        {
            RaiseSignal();
            _session.Discard();
            _session.Restart();

            Assert.That(_session.Attempt, Is.EqualTo(0));
        }

        [Test]
        public void AfterFailure_NothingChanges()
        {
            _session.Step(Dt, State(VehicleEvents.Stalled), false);
            var log = _session.Log.ToList();
            _session.Step(Dt, State(VehicleEvents.Stalled), false);

            Assert.That(_session.Log, Is.EqualTo(log));
        }

        [Test]
        public void Loader_RejectsAWrongScheme_AndAnInvertedRange()
        {
            var json = TestData.ReadManeuverJson("emergency-stop");

            Assert.Throws<DataException>(() =>
                EmergencyStopLoader.Load(json.Replace("\"scheme\": \"emergency\"", "\"scheme\": \"creep\"")));
            Assert.Throws<DataException>(() =>
                EmergencyStopLoader.Load(json.Replace("\"value\": 15,", "\"value\": 90,")));
        }

        [Test]
        public void NameKey_HasAText_AndEveryEmergencyKeyIsInTheLanguageFile()
        {
            var texts = JsonLocalizer.Load(File.ReadAllText("Assets/Data/Localization/tr.json"), "tr");

            Assert.That(texts.Get(_scene.NameKey), Does.Not.StartWith("["));
            foreach (var key in new[]
            {
                "emergency.brake", "emergency.preparing", "emergency.accelerate", "emergency.hold_speed",
                "emergency.signal", "emergency.stopped", "emergency.passed", "emergency.failed.not_stopped",
                "emergency.failed.stalled", "emergency.reaction", "emergency.stop_distance", "emergency.no_brake",
                "emergency.tip.accelerate", "emergency.tip.hold_speed", "emergency.tip.brake_now",
                "emergency.tip.stopped", "emergency.tip.signal_left", "emergency.tip.mirrors",
                "emergency.tip.shoulder_left", "emergency.tip.go",
            })
                Assert.That(texts.Get(key), Does.Not.StartWith("["), key);
        }

        [Test]
        public void SceneData_EveryConstantHasSourceAndStatus()
        {
            Assert.That(_scene.Params.Count, Is.GreaterThan(10));
            Assert.That(_scene.Params.All(p => p.Source.Length > 0), Is.True);
            Assert.That(_scene.ControlScheme, Is.EqualTo(ControlScheme.Emergency));
        }
    }
}
