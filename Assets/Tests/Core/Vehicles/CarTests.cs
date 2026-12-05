using System;
using System.Numerics;
using Ehliyet.Core.Common;
using Ehliyet.Core.Geometry;
using Ehliyet.Core.Vehicles;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.Vehicles
{
    /// <summary>Car : IVehicle — gerçek veriyle sistem testleri.</summary>
    public class CarTests
    {
        private const float Frame = 1f / 50f; // Game'in sabit adımı (CLAUDE.md: 50 Hz)

        private static Car Manual(IRoadGrade road = null) => new Car(TestData.LoadVehicle("b-manual"), road);
        private static Car Automatic(IRoadGrade road = null) => new Car(TestData.LoadVehicle("b-automatic"), road);

        private static void Run(IVehicle car, float seconds, DriverInputs inputs, float dt = Frame)
        {
            int n = (int)Math.Round(seconds / dt);
            for (int i = 0; i < n; i++) car.Step(dt, inputs);
        }

        /// <summary>Otomatiği çalıştırıp D'ye alır (fren basılı).</summary>
        private static Car AutomaticInDrive(IRoadGrade road = null)
        {
            var car = Automatic(road);
            car.Step(Frame, new DriverInputs { StartEngine = true, Brake = 1f });
            car.Step(Frame, new DriverInputs { RequestedGear = GearPosition.Drive, Brake = 1f });
            Assert.That(car.State.EngineRunning);
            Assert.That(car.State.Gear, Is.EqualTo(GearPosition.Drive));
            return car;
        }

        [Test]
        public void NewCar_AtOrigin_EngineOff()
        {
            var car = Manual();
            Assert.That(car.State.Pose.RearAxle, Is.EqualTo(Vector2.Zero));
            Assert.That(car.State.EngineRunning, Is.False);
            Assert.That(car.State.Gear, Is.EqualTo(GearPosition.Neutral));
            Assert.That(Automatic().State.Gear, Is.EqualTo(GearPosition.Park));
        }

        [Test]
        public void Manual_StartInGearWithoutClutch_Rejected_WithClutch_Starts()
        {
            var car = Manual();
            car.Step(Frame, new DriverInputs { ClutchPedal = 1f, RequestedGear = GearPosition.Forward(1) });
            Assert.That(car.State.Gear, Is.EqualTo(GearPosition.Forward(1)));

            car.Step(Frame, new DriverInputs { StartEngine = true, RequestedGear = GearPosition.Forward(1) });
            Assert.That(car.State.Has(VehicleEvents.EngineStartRejected));
            Assert.That(car.State.EngineRunning, Is.False);

            car.Step(Frame, new DriverInputs { RequestedGear = GearPosition.Forward(1) }); // düğmeyi bırak
            car.Step(Frame, new DriverInputs { StartEngine = true, ClutchPedal = 1f });
            Assert.That(car.State.Has(VehicleEvents.EngineStarted));
            Assert.That(car.State.EngineRunning);
        }

        [Test]
        public void Automatic_StartInDrive_Rejected()
        {
            var car = Automatic();
            car.Step(Frame, new DriverInputs { RequestedGear = GearPosition.Drive });
            car.Step(Frame, new DriverInputs { StartEngine = true });
            Assert.That(car.State.Has(VehicleEvents.EngineStartRejected));
        }

        [Test]
        public void StartEngine_HeldDown_FiresOnce()
        {
            var car = Manual();
            car.Step(Frame, new DriverInputs { StartEngine = true });
            Assert.That(car.State.Has(VehicleEvents.EngineStarted));
            car.Step(Frame, new DriverInputs { StartEngine = true });
            Assert.That(car.State.Events, Is.EqualTo(VehicleEvents.None), "olaylar her Step'te sıfırlanır");
        }

        [Test]
        public void GearRejected_FiresOnce_ThenEngagesWhenClutchPressed()
        {
            var car = Manual();
            var req = new DriverInputs { RequestedGear = GearPosition.Forward(1) };
            car.Step(Frame, req);
            Assert.That(car.State.Has(VehicleEvents.GearRejected));
            car.Step(Frame, req);
            Assert.That(car.State.Has(VehicleEvents.GearRejected), Is.False, "aynı istek tekrar olay üretmez");
            req.ClutchPedal = 1f;
            car.Step(Frame, req);
            Assert.That(car.State.Has(VehicleEvents.GearChanged));
            Assert.That(car.State.Gear, Is.EqualTo(GearPosition.Forward(1)));
        }

        [Test]
        public void Manual_FastClutchRelease_StalledEventOnce()
        {
            var car = Manual();
            car.Step(Frame, new DriverInputs { StartEngine = true });
            car.Step(Frame, new DriverInputs { ClutchPedal = 1f, RequestedGear = GearPosition.Forward(1) });
            int stalls = 0;
            for (int i = 0; i < 50; i++)
            {
                car.Step(Frame, new DriverInputs { ClutchPedal = 0f });
                if (car.State.Has(VehicleEvents.Stalled)) stalls++;
            }
            Assert.That(stalls, Is.EqualTo(1));
            Assert.That(car.State.EngineRunning, Is.False);
        }

        [Test]
        public void Automatic_CreepsStraight()
        {
            var car = AutomaticInDrive();
            Run(car, 10f, new DriverInputs());
            Assert.That(car.State.Pose.RearAxle.X, Is.GreaterThan(5f));
            Assert.That(car.State.Pose.RearAxle.Y, Is.EqualTo(0f).Within(1e-4f));
            Assert.That(car.State.SignedDistance, Is.EqualTo(car.State.Pose.RearAxle.X).Within(1e-3f));
        }

        [Test]
        public void FullLock_TurningCircle_InRealisticRange()
        {
            var car = Automatic();
            // Dururken direksiyonu tam sağa kır (P'de), sonra D'de sürün.
            car.Step(Frame, new DriverInputs { StartEngine = true, Brake = 1f, Steer = 1f });
            Run(car, 2f, new DriverInputs { Brake = 1f, Steer = 1f });
            car.Step(Frame, new DriverInputs { RequestedGear = GearPosition.Drive, Steer = 1f });

            var body = car.Definition.Body;
            float minX = float.MaxValue, maxX = float.MinValue, minY = float.MaxValue, maxY = float.MinValue;
            for (int i = 0; i < 1500; i++) // 30 s: bir tam turdan fazla
            {
                car.Step(Frame, new DriverInputs { Steer = 1f });
                var pose = car.State.Pose;
                // Sağa dönüşte dış ön teker sol ön tekerdir.
                var outerFront = VehicleGeometry.FrontAxleCenter(body, pose) +
                                 Direction.Left(pose.Heading) * (body.TrackWidth * 0.5f);
                minX = Math.Min(minX, outerFront.X); maxX = Math.Max(maxX, outerFront.X);
                minY = Math.Min(minY, outerFront.Y); maxY = Math.Max(maxY, outerFront.Y);
            }
            var diameter = Math.Max(maxX - minX, maxY - minY);
            Assert.That(diameter, Is.InRange(9.5f, 11.5f), $"dönüş çapı {diameter:F2} m");
            Assert.That(car.State.Pose.Heading, Is.Not.EqualTo(0f));
        }

        [Test]
        public void Determinism_SameInputs_SameState()
        {
            var a = Manual();
            var b = Manual();
            var rnd = new Random(1234);
            foreach (var car in new[] { a, b })
                car.Step(Frame, new DriverInputs { StartEngine = true });
            for (int i = 0; i < 600; i++)
            {
                var inp = new DriverInputs
                {
                    Steer = (float)(rnd.NextDouble() * 2 - 1),
                    Throttle = (float)rnd.NextDouble() * 0.5f,
                    ClutchPedal = i < 100 ? 1f : Math.Max(0f, 1f - (i - 100) / 150f),
                    RequestedGear = GearPosition.Forward(1),
                };
                a.Step(Frame, inp);
                b.Step(Frame, inp);
            }
            Assert.That(a.State.Pose.RearAxle, Is.EqualTo(b.State.Pose.RearAxle));
            Assert.That(a.State.Pose.Heading, Is.EqualTo(b.State.Pose.Heading));
            Assert.That(a.State.Speed, Is.EqualTo(b.State.Speed));
            Assert.That(a.State.EngineSpeed, Is.EqualTo(b.State.EngineSpeed));
        }

        [Test]
        public void LargeFrames_MatchSmallFrames()
        {
            var a = AutomaticInDrive();
            var b = AutomaticInDrive();
            var inp = new DriverInputs { Throttle = 0.3f, Steer = 0.4f };
            Run(a, 6f, inp, 1f / 30f);  // 30 fps, alt adımlara bölünür
            Run(b, 6f, inp, 1f / 200f);
            Assert.That(Vector2.Distance(a.State.Pose.RearAxle, b.State.Pose.RearAxle), Is.LessThan(0.15f));
            Assert.That(a.State.Speed, Is.EqualTo(b.State.Speed).Within(0.05f));
        }

        [Test]
        public void Uphill_NeutralNoBrake_RollsBack_SignedDistanceNegative()
        {
            var car = Manual(new ConstantGradeRoad(new Vector2(1f, 0f), 0.07f));
            Assert.That(car.State.Grade, Is.EqualTo(0.07f).Within(1e-5f));
            Run(car, 1f, new DriverInputs { Brake = 1f });
            Assert.That(car.State.SignedDistance, Is.EqualTo(0f));
            Run(car, 2f, new DriverInputs()); // a ≈ −(925 − 159)/1350 ≈ −0,57 m/s² → ~1,1 m
            Assert.That(car.State.Speed, Is.LessThan(0f));
            Assert.That(car.State.SignedDistance, Is.LessThan(-0.3f));
            Assert.That(car.State.Pose.RearAxle.X, Is.LessThan(0f));
        }

        [Test]
        public void Footprint_FollowsPose()
        {
            var car = Manual();
            var pose = new VehiclePose(new Vector2(3f, 4f), Units.Pi / 2f);
            car.Teleport(pose);
            var fp = car.GetFootprint();
            var expected = VehicleGeometry.Footprint(car.Definition.Body, pose);
            Assert.That(fp.Center, Is.EqualTo(expected.Center));
            Assert.That(fp.Heading, Is.EqualTo(expected.Heading));
            Assert.That(car.State.Pose.RearAxle, Is.EqualTo(pose.RearAxle));
        }

        [Test]
        public void Teleport_ResetsSpeedAndDistance()
        {
            var car = AutomaticInDrive();
            Run(car, 5f, new DriverInputs { Throttle = 0.3f });
            Assert.That(car.State.Speed, Is.GreaterThan(1f));
            car.Teleport(new VehiclePose(new Vector2(10f, 10f), 0f));
            Assert.That(car.State.Speed, Is.EqualTo(0f));
            Assert.That(car.State.SignedDistance, Is.EqualTo(0f));
            Assert.That(car.State.EngineRunning);
        }

        [Test]
        public void ZeroDt_DoesNothing()
        {
            var car = AutomaticInDrive();
            var before = car.State.Pose.RearAxle;
            car.Step(0f, new DriverInputs { Throttle = 1f });
            Assert.That(car.State.Pose.RearAxle, Is.EqualTo(before));
        }

        [Test]
        public void Manual_GearShownInState_ClutchEngagementReported()
        {
            var car = Manual();
            car.Step(Frame, new DriverInputs { ClutchPedal = 1f });
            Assert.That(car.State.ClutchEngagement, Is.EqualTo(0f));
            car.Step(Frame, new DriverInputs { ClutchPedal = 0f });
            Assert.That(car.State.ClutchEngagement, Is.EqualTo(1f));
            Assert.That(car.State.AutomaticGearIndex, Is.EqualTo(0));
        }
    }
}
