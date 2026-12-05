using System;
using System.Numerics;
using Ehliyet.Core.Assist;
using Ehliyet.Core.Common;
using Ehliyet.Core.Data;
using Ehliyet.Core.Maneuvers;
using Ehliyet.Core.Vehicles;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.Assist
{
    /// <summary>Gerçek otomatik taşıt ve gerçek park ayarlarıyla senaryolar.</summary>
    public class CreepDriveAssistTests
    {
        private const float Dt = 0.02f;

        private Car _car;
        private CreepDriveAssist _assist;
        private CreepAssistDefinition _def;
        private VehicleEvents _seen;
        private float _peakSpeed;

        [SetUp]
        public void SetUp()
        {
            _def = ParallelParkLoader.Load(TestData.ReadManeuverJson("parallel-park")).CreepAssist;
            _car = new Car(TestData.LoadVehicle("b-automatic"));
            _assist = new CreepDriveAssist(_def);
            _seen = VehicleEvents.None;
            _peakSpeed = 0f;
        }

        private void Run(float seconds, float move, float steer = 0f)
        {
            var steps = (int)Math.Round(seconds / Dt);
            for (int i = 0; i < steps; i++)
            {
                var inputs = _assist.Compute(Dt, AssistCommand.Creep(move), steer, _car.State);
                _car.Step(Dt, inputs);
                _seen |= _car.State.Events;
                _peakSpeed = Math.Max(_peakSpeed, Math.Abs(_car.State.Speed));
            }
        }

        private float Kmh => Units.MpsToKmh(_car.State.Speed);

        [Test]
        public void NoCommand_StartsEngine_AndStaysStill()
        {
            Run(3f, 0f);

            Assert.That(_car.State.EngineRunning, Is.True);
            Assert.That(_car.State.SignedDistance, Is.EqualTo(0f).Within(1e-3f));
            Assert.That(_seen & VehicleEvents.EngineStartRejected, Is.EqualTo(VehicleEvents.None));
        }

        [Test]
        public void InsideDeadZone_StaysStill()
        {
            Run(3f, _def.DeadZone * 0.9f);

            Assert.That(_car.State.SignedDistance, Is.EqualTo(0f).Within(1e-3f));
        }

        [Test]
        public void FullForward_SelectsDrive_AndSettlesAtMaxSpeed()
        {
            Run(8f, 1f);

            Assert.That(_car.State.Gear, Is.EqualTo(GearPosition.Drive));
            Assert.That(Kmh, Is.EqualTo(5f).Within(0.3f));
            Assert.That(Units.MpsToKmh(_peakSpeed), Is.LessThan(5.8f));
        }

        [Test]
        public void FullReverse_SelectsReverse_AndSettlesAtMaxSpeed()
        {
            Run(8f, -1f);

            Assert.That(_car.State.Gear, Is.EqualTo(GearPosition.Reverse));
            Assert.That(Kmh, Is.EqualTo(-5f).Within(0.3f));
        }

        // Rölanti sürünmesi ~5 km/sa; küçük komut fren ile bunun altında kalabilmeli.
        [TestCase(0.575f, 2.5f)]
        [TestCase(0.32f, 1.0f)]
        public void PartialCommand_HoldsLowerSpeed(float move, float expectedKmh)
        {
            Run(8f, -move);

            Assert.That(-Kmh, Is.EqualTo(expectedKmh).Within(0.3f));
        }

        [Test]
        public void Release_StopsQuickly_AndHolds()
        {
            Run(8f, 1f);
            var before = _car.State.SignedDistance;

            Run(2f, 0f);
            var stoppedAt = _car.State.SignedDistance;
            Run(5f, 0f);

            Assert.That(stoppedAt - before, Is.LessThan(0.6f));
            Assert.That(_car.State.Speed, Is.EqualTo(0f).Within(1e-4f));
            Assert.That(_car.State.SignedDistance, Is.EqualTo(stoppedAt).Within(1e-4f));
        }

        [Test]
        public void ReversingDirection_StopsBeforeShifting_WithoutRejection()
        {
            Run(6f, 1f);
            var speedAtShift = float.NaN;

            for (int i = 0; i < 300 && float.IsNaN(speedAtShift); i++)
            {
                var speedBefore = _car.State.Speed;
                Run(Dt, -1f);
                if (_car.State.Gear == GearPosition.Reverse)
                    speedAtShift = speedBefore;
            }
            Run(6f, -1f);

            Assert.That(Math.Abs(speedAtShift), Is.LessThanOrEqualTo(_def.StopSpeed + 1e-4f));
            Assert.That(Kmh, Is.LessThan(-4f));
            Assert.That(_seen & VehicleEvents.GearRejected, Is.EqualTo(VehicleEvents.None));
        }

        [Test]
        public void Steering_PassesThrough()
        {
            Run(2f, 0f, 1f);

            Assert.That(_car.State.WheelAngle, Is.GreaterThan(0f));
        }

        [Test]
        public void AfterTeleportAndReset_DrivesAgain()
        {
            Run(4f, 1f);
            _car.Teleport(new VehiclePose(Vector2.Zero, 0f));
            _assist.Reset();

            Run(1f, 0f);
            Assert.That(_car.State.SignedDistance, Is.EqualTo(0f).Within(1e-3f));

            Run(6f, -1f);
            Assert.That(Kmh, Is.EqualTo(-5f).Within(0.3f));
        }

        [Test]
        public void ParkData_UsesCreepScheme_WithSourcedParams()
        {
            var park = ParallelParkLoader.Load(TestData.ReadManeuverJson("parallel-park"));

            Assert.That(park.ControlScheme, Is.EqualTo(ControlScheme.Creep));
            Assert.That(park.CreepAssist.MaxSpeed, Is.EqualTo(Units.KmhToMps(5f)).Within(1e-4f));
            Assert.That(park.Params, Has.Some.Matches<SourcedParam>(p => p.Path == "controls.maxSpeed"));
        }

        [Test]
        public void UnknownScheme_IsRejected()
        {
            var json = TestData.ReadManeuverJson("parallel-park").Replace("\"creep\"", "\"joystick\"");

            Assert.Throws<DataException>(() => ParallelParkLoader.Load(json));
        }
    }
}
