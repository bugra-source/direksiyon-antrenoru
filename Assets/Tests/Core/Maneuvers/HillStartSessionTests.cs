using System;
using System.IO;
using System.Numerics;
using Ehliyet.Core.Assist;
using Ehliyet.Core.Data;
using Ehliyet.Core.Exam;
using Ehliyet.Core.Maneuvers;
using Ehliyet.Core.Vehicles;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.Maneuvers
{
    public class HillStartSessionTests
    {
        private const float Dt = 0.02f;

        private HillStartDefinition _scene;
        private HillStartRules _rules;
        private HillStartSession _session;
        private ObservationLog _observations;

        [SetUp]
        public void SetUp()
        {
            _scene = HillStartLoader.Load(TestData.ReadManeuverJson("hill-start"));
            _rules = ExamRulesLoader.Load(File.ReadAllText("Assets/Data/Countries/TR/rules.json")).HillStart;
            _observations = new ObservationLog();
            _session = new HillStartSession(_scene, _rules, _observations);
        }

        private static VehicleState State(float distance, float speed = 0f,
            VehicleEvents events = VehicleEvents.None) =>
            new VehicleState(new VehiclePose(Vector2.Zero, 0f), speed, 0f, 0f, true, GearPosition.Forward(1), 0,
                0f, distance, 0.07f, events);

        private void Feed(float seconds, float distance, float speed = 0f, bool handbrake = false)
        {
            var steps = (int)Math.Round(seconds / Dt);
            for (int i = 0; i < steps; i++)
                _session.Step(Dt, State(distance, speed), handbrake);
        }

        [Test]
        public void WheelSpin_IsRemembered_ButDoesNotFailTheAttempt()
        {
            Assert.That(float.IsPositiveInfinity(_session.TimeSinceWheelSpin), Is.True);

            _session.Step(Dt, State(0f, 0f, VehicleEvents.WheelSpinStarted), false);
            Assert.That(_session.TimeSinceWheelSpin, Is.EqualTo(0f));
            Feed(2f, 0f);

            Assert.That(_session.TimeSinceWheelSpin, Is.EqualTo(2f).Within(0.05f));
            Assert.That(_session.Phase, Is.EqualTo(HillPhase.Waiting));

            _session.Restart();
            Assert.That(float.IsPositiveInfinity(_session.TimeSinceWheelSpin), Is.True);
        }

        [Test]
        public void Log_HoldsTheRuleCodes_AndEveryCodeExistsInTheRules()
        {
            _session.Step(Dt, State(0f, 0f, VehicleEvents.WheelSpinStarted), false);
            _session.Step(Dt, State(0f, 0f, VehicleEvents.Stalled), false);
            _session.Step(Dt, State(0f, 0f, VehicleEvents.Stalled), false);

            Assert.That(_session.Log, Is.EqualTo(new[] { HillCodes.WheelSpin, HillCodes.Stalled }));

            var rules = ExamRulesLoader.Load(File.ReadAllText("Assets/Data/Countries/TR/rules.json"));
            foreach (var field in typeof(HillCodes).GetFields())
                Assert.That(rules.FindError((string)field.GetRawConstantValue()), Is.Not.Null);

            _session.Restart();
            Assert.That(_session.Log, Is.Empty);
        }

        [Test]
        public void StationaryCar_CountsDownThirtySeconds_ThenGo()
        {
            Feed(29f, 0f);
            Assert.That(_session.Phase, Is.EqualTo(HillPhase.Waiting));
            Assert.That(_session.RemainingWait, Is.EqualTo(1f).Within(0.05f));

            Feed(1.1f, 0f);
            Assert.That(_session.Phase, Is.EqualTo(HillPhase.Go));
        }

        [Test]
        public void MovingForwardWhileWaiting_RestartsTheCountdown()
        {
            Feed(20f, 0f);
            Feed(1f, 0.5f, 0.5f);

            Assert.That(_session.StartedEarly, Is.True);
            Assert.That(_session.RemainingWait, Is.EqualTo(_rules.WaitTime));

            Feed(31f, 0.5f);
            Assert.That(_session.Phase, Is.EqualTo(HillPhase.Go));
        }

        [Test]
        public void ReachingFinishWhileWaiting_Fails()
        {
            Feed(Dt, _scene.FinishDistance + 0.1f, 1f);

            Assert.That(_session.Failure, Is.EqualTo(HillFailure.EarlyStart));
        }

        [Test]
        public void RollbackWithinLimit_IsMeasured_ButAllowed()
        {
            Feed(31f, 0f);
            Feed(1f, -0.4f, -0.2f);
            Feed(Dt, _scene.FinishDistance, 1f);

            Assert.That(_session.Phase, Is.EqualTo(HillPhase.Passed));
            Assert.That(_session.Rollback, Is.EqualTo(0.4f).Within(1e-4f));
        }

        [TestCase(0f)]
        [TestCase(31f)]
        public void RollbackBeyondLimit_Fails_InBothPhases(float waited)
        {
            Feed(waited, 0f);
            Feed(Dt, -0.51f, -0.5f);

            Assert.That(_session.Failure, Is.EqualTo(HillFailure.Rollback));
        }

        // Geri kaçırma durulan noktadan ölçülür, başlangıçtan değil.
        [Test]
        public void Rollback_IsMeasuredFromTheNewStopPoint()
        {
            Feed(1f, 1f, 0.5f);
            Feed(31f, 1f);
            Feed(Dt, 0.4f, -0.5f);

            Assert.That(_session.Failure, Is.EqualTo(HillFailure.Rollback));
        }

        [Test]
        public void Stall_Fails()
        {
            _session.Step(Dt, State(0f, 0f, VehicleEvents.Stalled), false);

            Assert.That(_session.Failure, Is.EqualTo(HillFailure.Stalled));
        }

        [Test]
        public void Handbrake_IsForbidden()
        {
            Feed(Dt, 0f, 0f, handbrake: true);

            Assert.That(_session.Failure, Is.EqualTo(HillFailure.Handbrake));
        }

        [Test]
        public void PracticeWait_ShortensTheCountdown_ButNotTheRule()
        {
            _session = new HillStartSession(_scene, _rules, _observations, _scene.PracticeWaitTime);

            Assert.That(_scene.PracticeWaitTime, Is.EqualTo(10f));
            Assert.That(_rules.WaitTime, Is.EqualTo(30f));
            Feed(9f, 0f);
            Assert.That(_session.Phase, Is.EqualTo(HillPhase.Waiting));
            Feed(1.1f, 0f);
            Assert.That(_session.Phase, Is.EqualTo(HillPhase.Go));
        }

        [Test]
        public void DiscardedAttempt_DoesNotCount()
        {
            Feed(1f, 0f);
            _session.Discard();
            _session.Restart();

            Assert.That(_session.Attempt, Is.EqualTo(0));
            Assert.That(_session.CanSkipWait, Is.False);
        }

        [Test]
        public void SkipWait_OnlyOnRetry()
        {
            Assert.That(_session.CanSkipWait, Is.False);
            _session.Restart(); // henüz oynanmadı: hâlâ ilk deneme
            Assert.That(_session.Attempt, Is.EqualTo(0));

            Feed(1f, 0f);
            _session.SkipWait();
            Assert.That(_session.Phase, Is.EqualTo(HillPhase.Waiting));

            _session.Restart();
            Assert.That(_session.CanSkipWait, Is.True);
            _session.SkipWait();
            Assert.That(_session.Phase, Is.EqualTo(HillPhase.Go));
        }

        [Test]
        public void SkipWaitFromStart_AllowsSkippingTheFirstAttempt()
        {
            var session = new HillStartSession(_scene, _rules, _observations, null, skipWaitFromStart: true);

            Assert.That(session.Attempt, Is.EqualTo(0));
            Assert.That(session.CanSkipWait, Is.True);
            session.SkipWait();
            Assert.That(session.Phase, Is.EqualTo(HillPhase.Go));
            Assert.That(session.StartedEarly, Is.False);
        }

        [Test]
        public void SkipWaitFromStart_StillUsesTheExamWait_WhenNotSkipped()
        {
            var session = new HillStartSession(_scene, _rules, _observations, null, skipWaitFromStart: true);

            Assert.That(session.RemainingWait, Is.EqualTo(_rules.WaitTime).Within(1e-4f));
        }

        [Test]
        public void SkipWaitFromStart_NotOfferedOnceTheAttemptIsOver()
        {
            var session = new HillStartSession(_scene, _rules, _observations, null, skipWaitFromStart: true);
            session.SkipWait();

            Assert.That(session.CanSkipWait, Is.False);
        }

        [Test]
        public void DefaultSession_DoesNotOfferSkipOnTheFirstAttempt()
        {
            Assert.That(new HillStartSession(_scene, _rules, _observations).CanSkipWait, Is.False);
        }

        [Test]
        public void Restart_ClearsTheResult()
        {
            Feed(Dt, -1f);
            _session.Restart();

            Assert.That(_session.Phase, Is.EqualTo(HillPhase.Waiting));
            Assert.That(_session.Failure, Is.EqualTo(HillFailure.None));
            Assert.That(_session.Rollback, Is.EqualTo(0f));
        }

        private void SignalLeft() => _observations.RecordSignal(SignalSide.Left);

        private void LookAll()
        {
            _observations.RecordGlance(Glance.LeftMirror);
            _observations.RecordGlance(Glance.InteriorMirror);
            _observations.RecordGlance(Glance.LeftShoulder);
        }

        // Bekleme bitsin, sonra aracı kalkış eşiğinin ötesine götür.
        private void MoveOff() => Feed(Dt, _scene.EarlyStartDistance + 0.01f, 0.5f);

        [Test]
        public void AllChecksDone_MovingOff_AddsNoCode()
        {
            Feed(31f, 0f);
            SignalLeft();
            LookAll();
            MoveOff();

            Assert.That(_session.StartChecked, Is.True);
            Assert.That(_session.Log, Is.Empty);
        }

        [Test]
        public void NoChecks_MovingOff_AddsAllThreeCodes_ButTheAttemptGoesOn()
        {
            Feed(31f, 0f);
            MoveOff();

            Assert.That(_session.Log,
                Is.EqualTo(new[] { HillCodes.Signal, HillCodes.StartMirrors, HillCodes.Shoulder }));
            Assert.That(_session.Phase, Is.EqualTo(HillPhase.Go));
        }

        [TestCase(Glance.LeftMirror, HillCodes.StartMirrors)]
        [TestCase(Glance.InteriorMirror, HillCodes.StartMirrors)]
        [TestCase(Glance.LeftShoulder, HillCodes.Shoulder)]
        public void EachMissingGlance_HasItsOwnCode(Glance skipped, string code)
        {
            Feed(31f, 0f);
            SignalLeft();
            foreach (var glance in new[] { Glance.LeftMirror, Glance.InteriorMirror, Glance.LeftShoulder })
                if (glance != skipped)
                    _observations.RecordGlance(glance);
            MoveOff();

            Assert.That(_session.Log, Is.EqualTo(new[] { code }));
        }

        [TestCase(SignalSide.None)]
        [TestCase(SignalSide.Right)]
        public void MissingOrWrongSignal_IsReported(SignalSide side)
        {
            Feed(31f, 0f);
            _observations.RecordSignal(side);
            LookAll();
            MoveOff();

            Assert.That(_session.Log, Is.EqualTo(new[] { HillCodes.Signal }));
        }

        [Test]
        public void GlancesWhileWaiting_DoNotCount_ButTheSignalMayAlreadyBeOn()
        {
            SignalLeft();
            LookAll();
            Feed(31f, 0f);
            MoveOff();

            Assert.That(_session.Log, Is.EqualTo(new[] { HillCodes.StartMirrors, HillCodes.Shoulder }));
        }

        [Test]
        public void GlancesAfterSkippingTheWait_Count()
        {
            _session = new HillStartSession(_scene, _rules, _observations, null, skipWaitFromStart: true);
            _session.SkipWait();
            SignalLeft();
            LookAll();
            MoveOff();

            Assert.That(_session.Log, Is.Empty);
        }

        [Test]
        public void GlancesBeforeSkippingTheWait_DoNotCount()
        {
            _session = new HillStartSession(_scene, _rules, _observations, null, skipWaitFromStart: true);
            SignalLeft();
            LookAll();
            _session.SkipWait();
            MoveOff();

            Assert.That(_session.Log, Is.EqualTo(new[] { HillCodes.StartMirrors, HillCodes.Shoulder }));
        }

        [Test]
        public void Checks_AreEvaluatedOnce_AndNotWhileRollingBack()
        {
            Feed(31f, 0f);
            Feed(1f, -0.3f, -0.3f);
            Assert.That(_session.StartChecked, Is.False);
            Assert.That(_session.Log, Is.Empty);

            MoveOff();
            Feed(1f, 1f, 0.5f);
            Feed(Dt, _scene.FinishDistance, 1f);

            Assert.That(_session.Log, Has.Count.EqualTo(3));
            Assert.That(_session.Phase, Is.EqualTo(HillPhase.Passed));
        }

        [Test]
        public void MovingForwardWhileWaiting_DoesNotEvaluateTheChecks()
        {
            Feed(1f, 0.5f, 0.5f);

            Assert.That(_session.StartChecked, Is.False);
            Assert.That(_session.Log, Is.Empty);
        }

        [Test]
        public void PendingChecks_ListWhatIsStillMissing_OnlyWhenReadyToStart()
        {
            Assert.That(_session.PendingChecks, Is.Empty, "beklerken");
            Feed(31f, 0f);
            Assert.That(_session.PendingChecks,
                Is.EqualTo(new[] { HillCodes.Signal, HillCodes.StartMirrors, HillCodes.Shoulder }));

            SignalLeft();
            Assert.That(_session.PendingChecks,
                Is.EqualTo(new[] { HillCodes.StartMirrors, HillCodes.Shoulder }));
            LookAll();
            Assert.That(_session.PendingChecks, Is.Empty);
        }

        [Test]
        public void Restart_ChecksAgain()
        {
            Feed(31f, 0f);
            MoveOff();
            _observations.Clear();
            _session.Restart();
            Assert.That(_session.StartChecked, Is.False);

            Feed(31f, 0f);
            MoveOff();
            Assert.That(_session.Log, Has.Count.EqualTo(3));
        }

        [TestCase("\"startSignal\"", "\"left\"", "\"up\"")]
        [TestCase("\"startMirrors\"", "[\"left\", \"interior\"]", "[]")]
        [TestCase("\"startShoulder\"", "\"left\"", "\"rear\"")]
        public void BrokenChecksData_IsRejected(string name, string good, string bad)
        {
            var json = TestData.ReadManeuverJson("hill-start");
            var at = json.IndexOf(name, StringComparison.Ordinal);
            var value = json.IndexOf(good, at, StringComparison.Ordinal);
            json = json.Substring(0, value) + bad + json.Substring(value + good.Length);

            Assert.Throws<DataException>(() => HillStartLoader.Load(json));
        }

        // Uçtan uca: gerçek araç, gerçek yardımcı, gerçek kurallar; sıra: kavrama → gaz → fren → bırak.
        [TestCase(3f, HillPhase.Passed, HillFailure.None)]
        [TestCase(0.2f, HillPhase.Failed, HillFailure.Stalled)]
        public void FullAttempt_WithRealCar(float releaseSeconds, HillPhase expected, HillFailure failure)
        {
            var car = new Car(TestData.LoadVehicle("b-manual"),
                new ConstantGradeRoad(new Vector2(1f, 0f), _scene.Grade));
            var assist = new HillDriveAssist(_scene.Controls);
            var hold = _scene.Controls.HoldPoint;

            for (float t = 0f; t < 50f; t += Dt)
            {
                var clutch = t < 31f ? 0f
                    : t < 34f ? Math.Min(hold, hold * (t - 31f))
                    : Math.Min(1f, hold + (1f - hold) * (t - 34f) / releaseSeconds);
                var gas = t < 32f ? 0f : 0.32f;
                var brake = t < 33f;
                car.Step(Dt, assist.Compute(Dt, AssistCommand.Hill(clutch, gas, brake), 0f, car.State));
                _session.Step(Dt, car.State, false);
            }

            Assert.That(_session.Phase, Is.EqualTo(expected));
            Assert.That(_session.Failure, Is.EqualTo(failure));
        }
    }
}
