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

        private HillStartDefinition _hill;
        private Car _car;
        private HillDriveAssist _assist;
        private bool _stalled;
        private float _lowest;

        [SetUp]
        public void SetUp()
        {
            _hill = HillStartLoader.Load(TestData.ReadManeuverJson("hill-start"));
            _car = new Car(TestData.LoadVehicle("b-manual"),
                new ConstantGradeRoad(new Vector2(1f, 0f), _hill.Grade));
            _assist = new HillDriveAssist(_hill.Controls);
            _stalled = false;
            _lowest = 0f;
            Run(1f, t => 0f); // motor çalışır, 1. vites
        }

        private void Run(float seconds, Func<float, float> slider)
        {
            var steps = (int)Math.Round(seconds / Dt);
            for (int i = 0; i < steps; i++)
            {
                var inputs = _assist.Compute(Dt, slider(i * Dt), 0f, _car.State);
                _car.Step(Dt, inputs);
                _stalled |= (_car.State.Events & VehicleEvents.Stalled) != 0;
                _lowest = Math.Min(_lowest, _car.State.SignedDistance);
            }
        }

        private void Raise(float from, float to, float seconds) =>
            Run(seconds, t => from + (to - from) * t / seconds);

        private float Distance => _car.State.SignedDistance;
        private float Kmh => Units.MpsToKmh(_car.State.Speed);
        private float BiteSlider => (_hill.Controls.Zones[1] + _hill.Controls.Zones[2]) * 0.5f;
        private float MoveSlider => (_hill.Controls.Zones[2] + _hill.Controls.Zones[3]) * 0.5f;

        [Test]
        public void Preparation_StartsEngine_SelectsFirst_AndHolds()
        {
            Assert.That(_assist.IsPreparing, Is.False);
            Assert.That(_car.State.EngineRunning, Is.True);
            Assert.That(_car.State.Gear, Is.EqualTo(GearPosition.Forward(1)));

            Run(5f, t => 0f);

            Assert.That(Distance, Is.EqualTo(0f).Within(1e-3f));
        }

        [Test]
        public void BiteZone_HoldsTheCarOnTheSlope_WithoutBrake()
        {
            Raise(0f, BiteSlider, 1f);
            var inputs = _assist.Compute(Dt, BiteSlider, 0f, _car.State);

            Run(5f, t => BiteSlider);

            Assert.That(inputs.Brake, Is.EqualTo(0f).Within(1e-4f));
            Assert.That(_stalled, Is.False);
            Assert.That(-_lowest, Is.LessThan(0.05f));
            Assert.That(Math.Abs(Kmh), Is.LessThan(3f));
        }

        [TestCase(2f)]
        [TestCase(3f)]
        [TestCase(5f)]
        [TestCase(8f)]
        public void SlowRaise_StartsWithoutStallOrRollback(float seconds)
        {
            Raise(0f, 1f, seconds);
            Run(2f, t => 1f);

            Assert.That(_stalled, Is.False);
            Assert.That(-_lowest, Is.LessThan(0.05f));
            Assert.That(Kmh, Is.GreaterThan(8f));
        }

        [TestCase(0f)]
        [TestCase(0.5f)]
        [TestCase(1f)]
        public void FastRaise_Stalls_AndRollsBackwards(float seconds)
        {
            if (seconds > 0f)
                Raise(0f, 1f, seconds);
            Run(3f, t => 1f);

            Assert.That(_stalled, Is.True);
            Assert.That(_car.State.EngineRunning, Is.False);
            Assert.That(Kmh, Is.LessThan(-0.5f));
        }

        [Test]
        public void DumpingTheClutch_RollsBackNoticeably()
        {
            Run(3f, t => 1f);

            Assert.That(-_lowest, Is.GreaterThan(0.2f));
        }

        [Test]
        public void WaitingInMoveZone_ThenReleasingFully_DoesNotStall()
        {
            Raise(0f, MoveSlider, 1f);
            Run(1.5f, t => MoveSlider);
            Raise(MoveSlider, 1f, 1f);
            Run(2f, t => 1f);

            Assert.That(_stalled, Is.False);
            Assert.That(Kmh, Is.GreaterThan(8f));
        }

        [Test]
        public void LiftingTheFinger_StopsAndHolds()
        {
            Raise(0f, MoveSlider, 1f);
            Run(2f, t => MoveSlider);

            Run(3f, t => 0f);
            var stoppedAt = Distance;
            Run(3f, t => 0f);

            Assert.That(_stalled, Is.False);
            Assert.That(_car.State.Speed, Is.EqualTo(0f).Within(1e-4f));
            Assert.That(Distance, Is.EqualTo(stoppedAt).Within(1e-4f));
        }

        [Test]
        public void AfterStall_EngineStaysOff_UntilReset()
        {
            Run(2f, t => 1f);
            Run(2f, t => 0f);
            Assert.That(_car.State.EngineRunning, Is.False);

            _car.Teleport(new VehiclePose(Vector2.Zero, 0f));
            _assist.Reset();
            Run(1f, t => 0f);

            Assert.That(_car.State.EngineRunning, Is.True);
            Assert.That(_car.State.Gear, Is.EqualTo(GearPosition.Forward(1)));
        }

        // Gaz devri tutar: kaydırıcı hangi yavaşlıkta çıkarsa çıksın motor bağırmaz.
        [Test]
        public void EngineSpeed_StaysNearTarget_WhileSlipping()
        {
            Raise(0f, MoveSlider, 2f);
            var peak = 0f;
            for (int i = 0; i < 100; i++)
            {
                Run(Dt, t => MoveSlider);
                peak = Math.Max(peak, Units.RadPerSecToRpm(_car.State.EngineSpeed));
            }

            Assert.That(peak, Is.LessThan(2500f));
        }

        [Test]
        public void Zones_FollowTheDataBoundaries()
        {
            var z = _hill.Controls.Zones;

            Assert.That(_assist.ZoneAt(0f), Is.EqualTo(HillZone.Hold));
            Assert.That(_assist.ZoneAt(z[0]), Is.EqualTo(HillZone.Prepare));
            Assert.That(_assist.ZoneAt(z[1]), Is.EqualTo(HillZone.Bite));
            Assert.That(_assist.ZoneAt(z[2]), Is.EqualTo(HillZone.Move));
            Assert.That(_assist.ZoneAt(z[3]), Is.EqualTo(HillZone.Release));
            Assert.That(_assist.ZoneAt(1f), Is.EqualTo(HillZone.Release));
        }
    }
}
