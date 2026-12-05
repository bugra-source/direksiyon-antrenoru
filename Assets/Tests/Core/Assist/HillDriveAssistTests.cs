using System;
using System.Numerics;
using Ehliyet.Core.Assist;
using Ehliyet.Core.Common;
using Ehliyet.Core.Maneuvers;
using Ehliyet.Core.Vehicles;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.Assist
{
    /// <summary>Gerçek manuel taşıt ve gerçek yokuş verisiyle (%7) senaryolar.</summary>
    public class HillDriveAssistTests
    {
        private const float Dt = 0.02f;
        /// <summary>Gaz kaydırıcısında kalkış devri civarı.</summary>
        private const float LaunchGas = 0.32f;

        private HillStartDefinition _hill;
        private Car _car;
        private HillDriveAssist _assist;
        private bool _stalled;
        private float _lowest;
        private float _highest;
        private float _clutch;
        private float _gas;
        private bool _brake;

        [SetUp]
        public void SetUp()
        {
            _hill = HillStartLoader.Load(TestData.ReadManeuverJson("hill-start"));
            _car = new Car(TestData.LoadVehicle("b-manual"),
                new ConstantGradeRoad(new Vector2(1f, 0f), _hill.Grade));
            _assist = new HillDriveAssist(_hill.Controls);
            _stalled = false;
            _lowest = 0f;
            _highest = 0f;
            _clutch = 0f;
            _gas = 0f;
            _brake = true;
            Run(1f); // motor çalışır, 1. vites
        }

        private void Run(float seconds)
        {
            var steps = (int)Math.Round(seconds / Dt);
            for (int i = 0; i < steps; i++)
            {
                var inputs = _assist.Compute(Dt, AssistCommand.Hill(_clutch, _gas, _brake), 0f, _car.State);
                _car.Step(Dt, inputs);
                _stalled |= (_car.State.Events & VehicleEvents.Stalled) != 0;
                _lowest = Math.Min(_lowest, _car.State.SignedDistance);
                _highest = Math.Max(_highest, _car.State.SignedDistance);
            }
        }

        private void MoveClutch(float to, float seconds)
        {
            var from = _clutch;
            var steps = (int)Math.Round(seconds / Dt);
            for (int i = 1; i <= steps; i++)
            {
                _clutch = from + (to - from) * i / steps;
                Run(Dt);
            }
            _clutch = to;
        }

        /// <summary>Sınav sırasının ilk üç adımı: kavrama → gaz → fren bırak.</summary>
        private void PrepareLaunch(float gas)
        {
            MoveClutch(_hill.Controls.HoldPoint, 1f);
            _gas = gas;
            Run(1f);
            _brake = false;
            Run(1f);
        }

        private float Distance => _car.State.SignedDistance;
        private float Kmh => Units.MpsToKmh(_car.State.Speed);
        private float Rpm => Units.RadPerSecToRpm(_car.State.EngineSpeed);

        [Test]
        public void Preparation_StartsEngine_SelectsFirst_AndHoldsOnBrake()
        {
            Assert.That(_assist.IsPreparing, Is.False);
            Assert.That(_car.State.EngineRunning, Is.True);
            Assert.That(_car.State.Gear, Is.EqualTo(GearPosition.Forward(1)));

            Run(5f);

            Assert.That(Distance, Is.EqualTo(0f).Within(1e-3f));
        }

        [Test]
        public void Ignition_CranksForTheDataTime_BeforeTheEngineStarts()
        {
            _car = new Car(TestData.LoadVehicle("b-manual"),
                new ConstantGradeRoad(new Vector2(1f, 0f), _hill.Grade));
            _assist.Reset();

            Run(_hill.Controls.StarterTime - 0.1f);
            Assert.That(_assist.IsCranking, Is.True);
            Assert.That(_car.State.EngineRunning, Is.False);

            Run(0.3f);
            Assert.That(_assist.IsCranking, Is.False);
            Assert.That(_assist.IsPreparing, Is.False);
            Assert.That(_car.State.EngineRunning, Is.True);
            Assert.That(Distance, Is.EqualTo(0f).Within(1e-3f));
        }

        [Test]
        public void ClutchSlider_SpreadsTheBiteOverAWideZone()
        {
            var c = _hill.Controls;

            Assert.That(c.BiteZone[1] - c.BiteZone[0], Is.GreaterThanOrEqualTo(0.35f));
            Assert.That(_assist.ClutchPedalAt(0f), Is.EqualTo(1f));
            Assert.That(_assist.ClutchPedalAt(1f), Is.EqualTo(0f));
            // Bölgenin başında kavrama henüz başlar: kaydırıcının altı tamamen ayrıktır.
            Assert.That(_assist.ClutchPedalAt(c.BiteZone[0]), Is.EqualTo(0.70f).Within(1e-3f));
        }

        [Test]
        public void HoldPoint_OnBrake_EngagesTheClutch_WithoutStall()
        {
            MoveClutch(_hill.Controls.HoldPoint, 1f);
            Run(5f);

            Assert.That(_stalled, Is.False);
            Assert.That(_car.State.ClutchEngagement, Is.GreaterThan(_hill.Controls.EngagedClutch));
            Assert.That(Distance, Is.EqualTo(0f).Within(1e-3f));
        }

        [Test]
        public void ReleasingTheBrake_AtHoldPointWithGas_DoesNotRollBack()
        {
            PrepareLaunch(LaunchGas);
            Run(3f);

            Assert.That(_stalled, Is.False);
            Assert.That(-_lowest, Is.LessThan(0.05f));
            Assert.That(Math.Abs(Kmh), Is.LessThan(3f));
        }

        [Test]
        public void ReleasingTheBrake_WithClutchPressed_RollsBackPastTheLimit()
        {
            _brake = false;
            Run(3f);

            Assert.That(_stalled, Is.False);
            Assert.That(-_lowest, Is.GreaterThan(0.5f));
        }

        [TestCase(0f, 0f)]
        [TestCase(0f, 0.5f)]
        [TestCase(0f, 1f)]
        [TestCase(0.3f, 1f)] // kavrama bölgesinin başı
        public void PressedClutch_NeverDrives_AndTheCarRollsBack(float clutch, float gas)
        {
            _clutch = clutch;
            _gas = gas;
            _brake = false;
            var highestEngagement = 0f;
            var highestSpeed = 0f;
            for (int i = 0; i < 150; i++)
            {
                Run(Dt);
                highestEngagement = Math.Max(highestEngagement, _car.State.ClutchEngagement);
                highestSpeed = Math.Max(highestSpeed, _car.State.Speed);
            }

            Assert.That(highestEngagement, Is.EqualTo(0f).Within(1e-4f));
            Assert.That(highestSpeed, Is.LessThanOrEqualTo(0f));
            Assert.That(Distance, Is.LessThan(-1f));
        }

        [TestCase(2f)]
        [TestCase(3f)]
        [TestCase(5f)]
        [TestCase(8f)]
        public void SlowRelease_WithGas_Launches(float seconds)
        {
            PrepareLaunch(LaunchGas);
            MoveClutch(1f, seconds);
            Run(3f);

            Assert.That(_stalled, Is.False);
            Assert.That(-_lowest, Is.LessThan(0.05f));
            Assert.That(Kmh, Is.GreaterThan(7f));
        }

        [TestCase(0f)]
        [TestCase(0.3f)]
        [TestCase(1f)]
        public void DumpingTheClutch_Stalls_AndRollsBack(float seconds)
        {
            PrepareLaunch(LaunchGas);
            if (seconds > 0f)
                MoveClutch(1f, seconds);
            _clutch = 1f;
            Run(3f);

            Assert.That(_stalled, Is.True);
            Assert.That(_car.State.EngineRunning, Is.False);
            Assert.That(Kmh, Is.LessThan(-0.5f));
        }

        // Gazsız yokuş çıkılmaz: bırakış ne kadar yavaş olursa olsun motor stop eder, araç geri kayar.
        [TestCase(1f)]
        [TestCase(3f)]
        [TestCase(10f)]
        [TestCase(30f)]
        public void ReleasingTheClutch_WithoutGas_NeverClimbs_AndStalls(float seconds)
        {
            PrepareLaunch(0f);
            MoveClutch(1f, seconds);
            Run(8f);

            Assert.That(_highest, Is.LessThan(0.3f)); // volanın ataletiyle küçük bir kıpırtı olabilir
            Assert.That(_stalled, Is.True);
            Assert.That(Kmh, Is.LessThan(-0.5f));
        }

        [TestCase(0.55f)]
        [TestCase(0.6f)]
        [TestCase(0.7f)]
        [TestCase(0.85f)]
        public void PartialClutch_WithoutGas_NeverClimbs(float slider)
        {
            PrepareLaunch(0f);
            MoveClutch(slider, 5f);
            Run(10f);

            Assert.That(_highest, Is.LessThan(0.3f));
        }

        [Test]
        public void VerySlowRelease_WithoutGas_OnFlatRoad_Creeps()
        {
            _car = new Car(TestData.LoadVehicle("b-manual"), new ConstantGradeRoad(new Vector2(1f, 0f), 0f));
            _assist.Reset();
            Run(1f);
            _brake = false;
            MoveClutch(1f, 12f);
            Run(3f);

            Assert.That(_stalled, Is.False);
            Assert.That(Kmh, Is.GreaterThan(4f));
        }

        private struct Jolt
        {
            public float PeakAcceleration;
            public float RpmDrop;
            public int SpinStarts;
        }

        /// <summary>Debriyajı verilen sürede tamamen bırakır ve sonraki 1 sn'yi ölçer.</summary>
        private Jolt Release(float seconds)
        {
            var jolt = new Jolt();
            var before = Rpm;
            var lowestRpm = before;
            var speed = _car.State.Speed;
            var from = _clutch;
            var ramp = (int)Math.Round(seconds / Dt);
            for (int i = 1; i <= ramp + 50; i++)
            {
                _clutch = i >= ramp ? 1f : from + (1f - from) * i / ramp;
                Run(Dt);
                jolt.PeakAcceleration = Math.Max(jolt.PeakAcceleration, (_car.State.Speed - speed) / Dt);
                speed = _car.State.Speed;
                lowestRpm = Math.Min(lowestRpm, Rpm);
                if (_car.State.Has(VehicleEvents.WheelSpinStarted)) jolt.SpinStarts++;
            }
            jolt.RpmDrop = before - lowestRpm;
            return jolt;
        }

        [TestCase(0.5f)]
        [TestCase(0.8f)]
        [TestCase(1f)]
        public void DumpingTheClutch_WithHighGas_SpinsTheWheels_AndDropsTheRevs(float gas)
        {
            PrepareLaunch(gas);
            var jolt = Release(0f);

            Assert.That(jolt.SpinStarts, Is.GreaterThanOrEqualTo(1));
            // Lastik sınırı: (0,8 × 0,55 × g) eksi eğim ve yuvarlanma ≈ 3,5 m/s²; tutunma tepesinde ≈ 4,6.
            Assert.That(jolt.PeakAcceleration, Is.InRange(2.5f, 5f));
            Assert.That(jolt.RpmDrop, Is.GreaterThan(800f));
        }

        [TestCase(0.15f)]
        [TestCase(0.32f)]
        public void DumpingTheClutch_WithLowGas_StillStalls(float gas)
        {
            PrepareLaunch(gas);
            var jolt = Release(0f);

            Assert.That(_stalled, Is.True);
            Assert.That(jolt.PeakAcceleration, Is.LessThan(5f));
        }

        [TestCase(0.32f, 2f)]
        [TestCase(0.32f, 5f)]
        [TestCase(0.8f, 3f)]
        [TestCase(1f, 5f)]
        public void SmoothRelease_DoesNotSpin(float gas, float seconds)
        {
            PrepareLaunch(gas);
            var jolt = Release(seconds);

            Assert.That(jolt.SpinStarts, Is.EqualTo(0));
            Assert.That(_stalled, Is.False);
        }

        [Test]
        public void DumpingTheClutch_AgainstTheBrake_DoesNotSpin()
        {
            _gas = 1f;
            Run(1f);
            _clutch = 1f;
            var spun = false;
            for (int i = 0; i < 100; i++)
            {
                Run(Dt);
                spun |= _car.State.WheelSpinning;
            }

            Assert.That(spun, Is.False);
            Assert.That(_stalled, Is.True);
        }

        [Test]
        public void ReleasingTheClutch_AgainstTheBrake_Stalls()
        {
            _gas = LaunchGas;
            MoveClutch(1f, 3f);
            Run(2f);

            Assert.That(_stalled, Is.True);
        }

        [Test]
        public void Gas_RevsTheFreeEngine_ToTheRequestedSpeed()
        {
            _gas = 1f;
            var peak = 0f;
            for (int i = 0; i < 200; i++)
            {
                Run(Dt);
                peak = Math.Max(peak, Rpm);
            }

            Assert.That(Rpm, Is.EqualTo(3000f).Within(150f));
            Assert.That(peak, Is.LessThan(3500f));

            _gas = 0f;
            Run(3f);
            Assert.That(Rpm, Is.EqualTo(800f).Within(60f));
        }

        [Test]
        public void TargetEngineSpeed_FollowsTheGasSlider()
        {
            var c = _hill.Controls;

            Assert.That(_assist.TargetEngineSpeed(0f), Is.EqualTo(0f));
            Assert.That(_assist.TargetEngineSpeed(c.GasDeadZone), Is.EqualTo(0f));
            Assert.That(_assist.TargetEngineSpeed(1f), Is.EqualTo(c.GasMaxSpeed).Within(1e-3f));
            Assert.That(Units.RadPerSecToRpm(_assist.TargetEngineSpeed(LaunchGas)),
                Is.EqualTo(Units.RadPerSecToRpm(c.LaunchSpeed)).Within(80f));
        }

        [Test]
        public void AfterStall_EngineStaysOff_UntilReset()
        {
            _brake = false;
            _clutch = 1f;
            Run(2f);
            _clutch = 0f;
            _brake = true;
            Run(2f);
            Assert.That(_car.State.EngineRunning, Is.False);

            _car.Teleport(new VehiclePose(Vector2.Zero, 0f));
            _assist.Reset();
            Run(1f);

            Assert.That(_car.State.EngineRunning, Is.True);
            Assert.That(_car.State.Gear, Is.EqualTo(GearPosition.Forward(1)));
        }
    }
}
