using System;
using System.IO;
using System.Linq;
using System.Numerics;
using Ehliyet.Core.Data;
using Ehliyet.Core.Exam;
using Ehliyet.Core.Geometry;
using Ehliyet.Core.Localization;
using Ehliyet.Core.Maneuvers;
using Ehliyet.Core.Vehicles;
using Ehliyet.Core.World;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.Maneuvers
{
    /// <summary>
    /// Sayaç ve ölçüm mantığı, elle yerleştirilen gövde dikdörtgenleriyle. Alan: x ±3,225; y −2,3..0.
    /// </summary>
    public class ParallelParkSessionTests
    {
        private static readonly Vector2 Lane = new Vector2(5f, 1.5f);
        private static readonly Vector2 Parked = new Vector2(0f, -1.3f);

        private ParallelParkDefinition _def;
        private ParallelParkRules _rules;
        private ParallelParkSession _session;
        private ObservationLog _log;
        private Vector2 _position;
        private float _distance;

        private static ExamRules Rules() =>
            ExamRulesLoader.Load(File.ReadAllText("Assets/Data/Countries/TR/rules.json"));

        [SetUp]
        public void SetUp()
        {
            _def = ParallelParkLoader.Load(TestData.ReadManeuverJson("parallel-park"));
            _rules = Rules().ParallelPark;
            var layout = ParallelParkLayout.Build(_def, TestData.LoadVehicle("b-automatic").Body);
            _log = new ObservationLog();
            // Sayaç testleri park kurallarıyla ilgili: sürücü yaklaşırken sağ sinyal vermiş sayılır.
            _log.RecordSignal(SignalSide.Right);
            _session = new ParallelParkSession(_def, layout, _rules, _log);
            _position = Lane;
            _distance = 0f;
        }

        private static OrientedRect Body(Vector2 center) => new OrientedRect(center, 2.15f, 0.9f, 0f);

        /// <summary>Gövde merkezini hedefe götürür; <paramref name="direction"/> +1 ileri, −1 geri.</summary>
        private void Drive(int direction, Vector2 target)
        {
            var from = _position;
            var length = Vector2.Distance(from, target);
            var steps = Math.Max(1, (int)Math.Ceiling(length / 0.02f));
            for (int i = 1; i <= steps; i++)
            {
                _position = Vector2.Lerp(from, target, (float)i / steps);
                _distance += direction * length / steps;
                _session.Step(Body(_position), direction * 1f, _distance);
            }
        }

        private void Stop() => _session.Step(Body(_position), 0f, _distance);

        private bool Finish()
        {
            Stop();
            return _session.Finish(Body(_position));
        }

        private void CheckBeforeExit()
        {
            _log.RecordSignal(SignalSide.Left);
            _log.RecordGlance(Glance.LeftMirror);
            _log.RecordGlance(Glance.InteriorMirror);
            _log.RecordGlance(Glance.LeftShoulder);
        }

        /// <summary>Kontrolleri yapıp şeride ileri çıkar.</summary>
        private void Exit()
        {
            CheckBeforeExit();
            Drive(1, Lane);
        }

        private void ParkAndFinish()
        {
            Drive(-1, Parked);
            Assert.That(Finish(), Is.True);
        }

        [Test]
        public void Rules_ComeFromData_WithStatuses()
        {
            Assert.That(_rules.MaxCurbDistance, Is.EqualTo(0.5f).Within(1e-4f));
            Assert.That(_rules.MaxMovesInside, Is.EqualTo(2));
            Assert.That(_rules.MaxEntryAttempts, Is.EqualTo(2));
            var attempts = Rules().Params.Single(p => p.Path == "parallelPark.maxEntryAttempts");
            Assert.That(attempts.Status, Is.EqualTo(ParamStatus.Dogrulandi));
        }

        // Güncel Ek-4: 5. madde (geri park) ve 18. madde (yokuş). Formda olmayanlar renksiz kalır.
        [TestCase("park.approach_signal", ErrorColor.Red)]
        [TestCase("park.too_many_attempts", ErrorColor.Red)]
        [TestCase("park.too_many_moves", ErrorColor.Red)]
        [TestCase("park.contact_cone", ErrorColor.Red)]
        [TestCase("park.contact_curb", ErrorColor.Red)]
        [TestCase("park.bumper_over_curb", ErrorColor.Red)]
        [TestCase("park.curb_distance", ErrorColor.Red)]
        [TestCase("park.stalled", ErrorColor.Yellow)]
        [TestCase("park.weak_skill", ErrorColor.Yellow)]
        [TestCase("park.exit_mirrors", ErrorColor.Red)]
        [TestCase("park.exit_signal", ErrorColor.Red)]
        [TestCase("park.exit_shoulder", ErrorColor.Yellow)]
        [TestCase("park.hazard", ErrorColor.Yellow)]
        [TestCase("hill.stop_mirrors", ErrorColor.Red)]
        [TestCase("hill.signal", ErrorColor.Red)]
        [TestCase("hill.start_mirrors", ErrorColor.Red)]
        [TestCase("hill.shoulder", ErrorColor.Yellow)]
        [TestCase("hill.rollback", ErrorColor.Yellow)]
        [TestCase("hill.stalled", ErrorColor.Yellow)]
        [TestCase("hill.hazard", ErrorColor.Yellow)]
        [TestCase("park.outside_bay", ErrorColor.Unknown)]
        [TestCase("park.forward_entry", ErrorColor.Unknown)]
        [TestCase("hill.early_start", ErrorColor.Unknown)]
        [TestCase("hill.handbrake", ErrorColor.Unknown)]
        [TestCase("hill.wheelspin", ErrorColor.Unknown)]
        public void ErrorColor_MatchesTheForm(string code, ErrorColor color)
        {
            var error = Rules().FindError(code);

            Assert.That(error.Color, Is.EqualTo(color));
            var verified = color != ErrorColor.Unknown;
            Assert.That(error.Status, Is.EqualTo(verified ? ParamStatus.Dogrulandi : ParamStatus.Dogrulanamadi));
            Assert.That(error.IsExamError, Is.EqualTo(verified));
        }

        [Test]
        public void EveryParkCode_HasARule_AndEveryRule_HasAText()
        {
            var rules = Rules();
            var codes = typeof(ParkCodes).GetFields().Select(f => (string)f.GetRawConstantValue()).ToList();
            foreach (var code in codes)
                Assert.That(rules.FindError(code).Code, Is.EqualTo(code));

            var texts = JsonLocalizer.Load(File.ReadAllText("Assets/Data/Localization/tr.json"), "tr");
            foreach (var error in rules.Errors)
                Assert.That(texts.Get(error.TextKey), Does.Not.StartWith("["), error.TextKey);
        }

        [Test]
        public void OneReverseMoveIntoTheBay_Succeeds()
        {
            Drive(-1, Parked);
            Stop();
            Assert.That(_session.CanFinish, Is.True);
            Assert.That(Finish(), Is.True);

            Assert.That(_session.Violations, Is.Empty);
            Assert.That(_session.Phase, Is.EqualTo(ParkPhase.Exiting));
            Assert.That(_session.Succeeded, Is.False, "çıkış bitmeden başarı yok");
            Assert.That(_session.EntryAttempts, Is.EqualTo(1));
            Assert.That(_session.MovesInside, Is.EqualTo(0));
            Assert.That(_session.CurbDistance, Is.EqualTo(0.1f).Within(1e-3f));

            Exit();

            Assert.That(_session.Phase, Is.EqualTo(ParkPhase.Done));
            Assert.That(_session.Succeeded, Is.True);
            Assert.That(_session.Violations, Is.Empty);
        }

        // Kaldırım hizası y = −2,3; gövde yarı genişliği 0,9.
        [Test]
        public void ReversingBodyPastTheCurbLine_IsReportedOnce()
        {
            Drive(-1, new Vector2(0f, -1.5f));
            Drive(-1, new Vector2(-0.5f, -1.5f));

            Assert.That(_session.Violations, Is.EqualTo(new[] { ParkCodes.BumperOverCurb }));
            Assert.That(_session.Log.Count, Is.EqualTo(1));
        }

        [Test]
        public void BodyJustShortOfTheCurbLine_IsFine()
        {
            Drive(-1, new Vector2(0f, -1.39f));

            Assert.That(_session.Violations, Is.Empty);
        }

        [Test]
        public void DrivingForwardPastTheCurbLine_IsNotTheBumperRule()
        {
            Drive(1, new Vector2(0f, -1.5f));

            Assert.That(_session.Violations, Does.Not.Contain(ParkCodes.BumperOverCurb));
        }

        [Test]
        public void StickingOutOfTheBay_IsReported()
        {
            Drive(-1, new Vector2(1.5f, -1.3f));
            Finish();

            Assert.That(_session.Violations, Is.EqualTo(new[] { ParkCodes.OutsideBay }));
        }

        [Test]
        public void TooFarFromTheCurb_IsReported()
        {
            Drive(-1, new Vector2(0f, -0.85f));
            Finish();

            Assert.That(_session.CurbDistance, Is.EqualTo(0.55f).Within(1e-3f));
            Assert.That(_session.Violations, Does.Contain(ParkCodes.CurbDistance));
        }

        [Test]
        public void TwoMovesInside_AreAllowed_TheThirdIsNot()
        {
            Drive(-1, Parked);
            Drive(1, Parked + new Vector2(0.5f, 0f));
            Drive(-1, Parked);
            Assert.That(_session.MovesInside, Is.EqualTo(2));
            Assert.That(_session.Violations, Is.Empty);

            Drive(1, Parked + new Vector2(0.5f, 0f));

            Assert.That(_session.Violations, Is.EqualTo(new[] { ParkCodes.TooManyMoves }));
        }

        [Test]
        public void StoppingAndContinuing_InTheSameDirection_IsOneMove()
        {
            Drive(-1, new Vector2(2f, 0f));
            Stop();
            Drive(-1, Parked);
            Drive(1, Parked + new Vector2(0.3f, 0f));
            Stop();
            Drive(1, Parked + new Vector2(0.6f, 0f));

            Assert.That(_session.EntryAttempts, Is.EqualTo(1));
            Assert.That(_session.MovesInside, Is.EqualTo(1));
        }

        [Test]
        public void TinyWiggle_IsNotAMove()
        {
            Drive(-1, Parked);
            Drive(1, Parked + new Vector2(0.02f, 0f));

            Assert.That(_session.MovesInside, Is.EqualTo(0));
        }

        [Test]
        public void FailedEntry_CountsAnAttempt_OneRepeatIsAllowed()
        {
            var partway = new Vector2(3f, 0.2f); // alana taşıyor ama merkez dışarıda
            Drive(-1, partway);
            Drive(1, Lane);
            Drive(-1, Parked);
            Assert.That(_session.EntryAttempts, Is.EqualTo(2));
            Finish();
            Exit();
            Assert.That(_session.Succeeded, Is.True);
        }

        [Test]
        public void ThirdEntryAttempt_IsReported()
        {
            var partway = new Vector2(3f, 0.2f);
            for (int i = 0; i < 2; i++)
            {
                Drive(-1, partway);
                Drive(1, Lane);
            }
            Drive(-1, Parked);

            Assert.That(_session.Violations, Is.EqualTo(new[] { ParkCodes.TooManyAttempts }));
        }

        [Test]
        public void ReversingBesideTheBay_IsNotAnAttempt()
        {
            Drive(-1, new Vector2(2f, 1.5f));

            Assert.That(_session.EntryAttempts, Is.EqualTo(0));
        }

        [Test]
        public void DrivingInForwards_IsReported()
        {
            _position = new Vector2(-6f, -1.3f);
            Drive(1, Parked);

            Assert.That(_session.Violations, Is.EqualTo(new[] { ParkCodes.ForwardEntry }));
        }

        [Test]
        public void Contacts_AreRecordedOncePerKind()
        {
            _session.OnContact(ObstacleKind.Cone);
            _session.OnContact(ObstacleKind.Cone);
            _session.OnContact(ObstacleKind.Curb);

            Assert.That(_session.Violations, Is.EqualTo(new[] { ParkCodes.ContactCone, ParkCodes.ContactCurb }));
            // Sayaç için her temas ayrı kayıttır.
            Assert.That(_session.Log,
                Is.EqualTo(new[] { ParkCodes.ContactCone, ParkCodes.ContactCone, ParkCodes.ContactCurb }));
        }

        [Test]
        public void CannotFinishOutside_OrWhileMoving_AndNothingChangesAfterDone()
        {
            Stop();
            Assert.That(Finish(), Is.False);

            Drive(-1, Parked);
            Assert.That(_session.CanFinish, Is.False, "hâlâ hareket ediyor");
            Assert.That(Finish(), Is.True);
            Assert.That(_session.CanFinish, Is.False, "çıkışta ikinci kez bitirilemez");

            Exit();
            Drive(-1, Parked);
            _session.OnContact(ObstacleKind.Curb);
            Assert.That(_session.Succeeded, Is.True);

            _session.Reset();
            Assert.That(_session.Finished, Is.False);
            Assert.That(_session.Phase, Is.EqualTo(ParkPhase.Parking));
            Assert.That(_session.ApproachChecked, Is.False);
            Assert.That(_session.EntryAttempts, Is.EqualTo(0));
        }

        // ---- Yaklaşma sinyali (5a) ----

        [TestCase(SignalSide.None)]
        [TestCase(SignalSide.Left)]
        public void FirstReverseWithoutRightSignal_IsReported(SignalSide signal)
        {
            _log.RecordSignal(signal);

            Drive(-1, new Vector2(4f, 1.5f));

            Assert.That(_session.Violations, Is.EqualTo(new[] { ParkCodes.ApproachSignal }));
        }

        [Test]
        public void SignalSwitchedOnAfterMoving_IsTooLate()
        {
            _log.RecordSignal(SignalSide.None);
            Drive(-1, new Vector2(4f, 1.5f));

            _log.RecordSignal(SignalSide.Right);
            Drive(-1, Parked);

            Assert.That(_session.Violations, Is.EqualTo(new[] { ParkCodes.ApproachSignal }));
        }

        [Test]
        public void ApproachSignal_IsCheckedOnce()
        {
            Drive(-1, new Vector2(4f, 1.5f));
            Assert.That(_session.ApproachChecked, Is.True);

            _log.RecordSignal(SignalSide.None); // direksiyonla kendiliğinden kapandı
            Drive(1, Lane);
            Drive(-1, Parked);

            Assert.That(_session.Violations, Is.Empty);
        }

        // ---- Alandan çıkış (5ğ, 5h, 5ı) ----

        [Test]
        public void ExitMark_SeparatesGlancesBeforeAndAfterFinishing()
        {
            Drive(-1, Parked);
            _log.RecordGlance(Glance.LeftMirror);
            Finish();

            Assert.That(_log.GlancedSince(Glance.LeftMirror, _session.ExitMark), Is.False);
            _log.RecordGlance(Glance.LeftMirror);
            Assert.That(_log.GlancedSince(Glance.LeftMirror, _session.ExitMark), Is.True);
        }

        [Test]
        public void ExitWithAllChecks_ReportsNothing()
        {
            ParkAndFinish();

            Exit();

            Assert.That(_session.Violations, Is.Empty);
        }

        [Test]
        public void ExitWithoutAnyCheck_ReportsAllThree()
        {
            ParkAndFinish();
            _log.RecordSignal(SignalSide.None);

            Drive(1, Lane);

            Assert.That(_session.Violations,
                Is.EqualTo(new[] { ParkCodes.ExitSignal, ParkCodes.ExitMirrors, ParkCodes.ExitShoulder }));
            Assert.That(_session.Phase, Is.EqualTo(ParkPhase.Done));
            Assert.That(_session.Succeeded, Is.False);
        }

        [TestCase(Glance.LeftMirror)]
        [TestCase(Glance.InteriorMirror)]
        public void ExitMissingOneMirror_ReportsMirrors(Glance missing)
        {
            ParkAndFinish();
            _log.RecordSignal(SignalSide.Left);
            foreach (var glance in new[] { Glance.LeftMirror, Glance.InteriorMirror, Glance.LeftShoulder })
                if (glance != missing)
                    _log.RecordGlance(glance);

            Drive(1, Lane);

            Assert.That(_session.Violations, Is.EqualTo(new[] { ParkCodes.ExitMirrors }));
        }

        [Test]
        public void ExitWithRightShoulderOnly_ReportsShoulder()
        {
            ParkAndFinish();
            _log.RecordSignal(SignalSide.Left);
            _log.RecordGlance(Glance.LeftMirror);
            _log.RecordGlance(Glance.InteriorMirror);
            _log.RecordGlance(Glance.RightShoulder);

            Drive(1, Lane);

            Assert.That(_session.Violations, Is.EqualTo(new[] { ParkCodes.ExitShoulder }));
        }

        [Test]
        public void GlancesBeforeFinishing_DoNotCountForTheExit()
        {
            Drive(-1, Parked);
            CheckBeforeExit();
            Finish();

            Drive(1, Lane); // sinyal hâlâ açık, bakışlar eski

            Assert.That(_session.Violations,
                Is.EqualTo(new[] { ParkCodes.ExitMirrors, ParkCodes.ExitShoulder }));
        }

        [Test]
        public void ReversingBeforeTheChecks_IsAllowed()
        {
            ParkAndFinish();

            Drive(-1, Parked - new Vector2(0.3f, 0f));
            Assert.That(_session.Violations, Is.Empty);
            Exit();

            Assert.That(_session.Violations, Is.Empty);
        }

        [Test]
        public void ExitChecks_AreEvaluatedOnce()
        {
            ParkAndFinish();
            Drive(1, Parked + new Vector2(0.5f, 0f)); // kontrolsüz ilk ileri hamle
            var count = _session.Log.Count;

            Drive(-1, Parked);
            Drive(1, Parked + new Vector2(0.8f, 0f));

            Assert.That(_session.Log.Count, Is.EqualTo(count));
        }

        [Test]
        public void ContactWhileExiting_IsCounted()
        {
            ParkAndFinish();

            _session.OnContact(ObstacleKind.Cone);

            Assert.That(_session.Violations, Is.EqualTo(new[] { ParkCodes.ContactCone }));
        }

        [Test]
        public void MovesWhileExiting_AreNotCountedAsMovesInside()
        {
            ParkAndFinish();
            CheckBeforeExit();

            for (var i = 0; i < 3; i++)
            {
                Drive(1, Parked + new Vector2(0.4f, 0f));
                Drive(-1, Parked);
            }

            Assert.That(_session.MovesInside, Is.EqualTo(0));
            Assert.That(_session.Violations, Is.Empty);
        }

        // Alan x = +3,225; pay 0,10; gövde yarı boyu 2,15 → merkez 5,475'i geçince arka tampon dışarıda.
        [Test]
        public void ExitIsDone_OnlyWhenTheBodyHasClearedTheBay()
        {
            ParkAndFinish();
            CheckBeforeExit();

            Drive(1, new Vector2(5.4f, -1.3f));
            Assert.That(_session.Phase, Is.EqualTo(ParkPhase.Exiting));

            Drive(1, new Vector2(5.6f, -1.3f));
            Assert.That(_session.Phase, Is.EqualTo(ParkPhase.Done));
        }

        [Test]
        public void LeavingTheBayBackwards_DoesNotFinishTheExit()
        {
            ParkAndFinish();

            Drive(-1, new Vector2(-9f, -1.3f));

            Assert.That(_session.Phase, Is.EqualTo(ParkPhase.Exiting));
        }
    }
}
