using System;
using System.Numerics;
using Ehliyet.Core.Common;
using Ehliyet.Core.Vehicles;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.Vehicles
{
    public class BicycleModelTests
    {
        private const float L = 2.5f;
        private const float Dt = 0.02f;

        private static VehiclePose Run(VehiclePose pose, float speed, float wheelAngle, float seconds, float dt = Dt)
        {
            int n = (int)Math.Round(seconds / dt);
            for (int i = 0; i < n; i++)
                pose = BicycleModel.Integrate(pose, speed, wheelAngle, L, dt);
            return pose;
        }

        [Test]
        public void Straight_TravelsSpeedTimesTime()
        {
            var p = Run(new VehiclePose(Vector2.Zero, 0f), 2f, 0f, 5f);
            Assert.That(p.RearAxle.X, Is.EqualTo(10f).Within(1e-3f));
            Assert.That(p.RearAxle.Y, Is.EqualTo(0f).Within(1e-6f));
            Assert.That(p.Heading, Is.EqualTo(0f));
        }

        [Test]
        public void Straight_AlongHeading()
        {
            var p = Run(new VehiclePose(new Vector2(1f, 1f), Units.Pi / 2f), 1f, 0f, 3f);
            Assert.That(p.RearAxle.X, Is.EqualTo(1f).Within(1e-4f));
            Assert.That(p.RearAxle.Y, Is.EqualTo(4f).Within(1e-4f));
        }

        [Test]
        public void FullLock_RadiusIsWheelbaseOverTanDelta()
        {
            var delta = Units.DegToRad(34f);
            var expectedR = L / (float)Math.Tan(delta);
            Assert.That(BicycleModel.RearAxleTurnRadius(delta, L), Is.EqualTo(expectedR).Within(1e-5f));

            // Sağa kırıkken dönme merkezi aracın sağında: (0, −R)
            var center = new Vector2(0f, -expectedR);
            var pose = new VehiclePose(Vector2.Zero, 0f);
            for (int i = 0; i < 300; i++)
            {
                pose = BicycleModel.Integrate(pose, 1.5f, delta, L, Dt);
                Assert.That(Vector2.Distance(pose.RearAxle, center), Is.EqualTo(expectedR).Within(expectedR * 0.01f));
            }
        }

        [Test]
        public void FullCircle_ReturnsToStart()
        {
            var delta = Units.DegToRad(30f);
            var r = BicycleModel.RearAxleTurnRadius(delta, L);
            var speed = 2f;
            var period = 2f * Units.Pi * r / speed;
            var p = Run(new VehiclePose(Vector2.Zero, 0f), speed, -delta, period, period / 500f);
            Assert.That(p.RearAxle.Length(), Is.LessThan(0.01f));
            Assert.That(Math.Abs(BicycleModel.WrapAngle(p.Heading)), Is.LessThan(0.005f));
        }

        [Test]
        public void SteerRight_Forward_TurnsClockwise()
        {
            var p = Run(new VehiclePose(Vector2.Zero, 0f), 1f, Units.DegToRad(20f), 1f);
            Assert.That(p.Heading, Is.LessThan(0f));
            Assert.That(p.RearAxle.Y, Is.LessThan(0f));
            Assert.That(p.RearAxle.X, Is.GreaterThan(0f));
        }

        [Test]
        public void SteerLeft_Forward_TurnsCounterClockwise()
        {
            var p = Run(new VehiclePose(Vector2.Zero, 0f), 1f, Units.DegToRad(-20f), 1f);
            Assert.That(p.Heading, Is.GreaterThan(0f));
            Assert.That(p.RearAxle.Y, Is.GreaterThan(0f));
        }

        [Test]
        public void Reverse_Straight_GoesBackward()
        {
            var p = Run(new VehiclePose(Vector2.Zero, 0f), -1f, 0f, 2f);
            Assert.That(p.RearAxle.X, Is.EqualTo(-2f).Within(1e-4f));
            Assert.That(p.Heading, Is.EqualTo(0f));
        }

        [Test]
        public void Reverse_SteerRight_RearSwingsRight()
        {
            // Geri giderken direksiyon sağa: arka sağa (−y) gider, burun sola döner (ψ artar).
            var p = Run(new VehiclePose(Vector2.Zero, 0f), -1f, Units.DegToRad(30f), 1f);
            Assert.That(p.RearAxle.X, Is.LessThan(0f));
            Assert.That(p.RearAxle.Y, Is.LessThan(0f));
            Assert.That(p.Heading, Is.GreaterThan(0f));
        }

        [Test]
        public void ZeroSpeed_SteeringDoesNotMove()
        {
            var start = new VehiclePose(new Vector2(3f, 4f), 1f);
            var p = Run(start, 0f, Units.DegToRad(34f), 2f);
            Assert.That(p.RearAxle, Is.EqualTo(start.RearAxle));
            Assert.That(p.Heading, Is.EqualTo(start.Heading));
        }

        [Test]
        public void LargeStep_MatchesSmallSteps()
        {
            var delta = Units.DegToRad(25f);
            var a = BicycleModel.Integrate(new VehiclePose(Vector2.Zero, 0.3f), 2f, delta, L, 1f);
            var b = Run(new VehiclePose(Vector2.Zero, 0.3f), 2f, delta, 1f, 0.001f);
            Assert.That(Vector2.Distance(a.RearAxle, b.RearAxle), Is.LessThan(1e-3f));
            Assert.That(a.Heading, Is.EqualTo(b.Heading).Within(1e-3f));
        }

        [TestCase(0f, 0f)]
        [TestCase(4f, 4f - 2f * (float)Math.PI)]
        [TestCase(-4f, -4f + 2f * (float)Math.PI)]
        [TestCase(7f, 7f - 2f * (float)Math.PI)]
        public void WrapAngle(float input, float expected)
        {
            Assert.That(BicycleModel.WrapAngle(input), Is.EqualTo(expected).Within(1e-5f));
        }
    }

    public class SteeringActuatorTests
    {
        private static SteeringDefinition Def() => new SteeringDefinition
        {
            MaxWheelAngle = Units.DegToRad(30f),
            WheelAngleRate = Units.DegToRad(60f),
        };

        [Test]
        public void ReachesFullLock_AtRateLimit()
        {
            var s = new SteeringActuator(Def());
            s.Step(1f, 0.25f);
            Assert.That(s.WheelAngle, Is.EqualTo(Units.DegToRad(15f)).Within(1e-5f));
            s.Step(1f, 0.25f);
            Assert.That(s.WheelAngle, Is.EqualTo(Units.DegToRad(30f)).Within(1e-5f));
            s.Step(1f, 1f);
            Assert.That(s.WheelAngle, Is.EqualTo(Units.DegToRad(30f)).Within(1e-5f), "azami açıyı aşmaz");
        }

        [Test]
        public void InputIsClamped_AndLeftIsNegative()
        {
            var s = new SteeringActuator(Def());
            s.Step(-5f, 10f);
            Assert.That(s.WheelAngle, Is.EqualTo(-Units.DegToRad(30f)).Within(1e-5f));
        }

        [Test]
        public void HalfInput_HalfAngle_NoOvershoot()
        {
            var s = new SteeringActuator(Def());
            for (int i = 0; i < 100; i++) s.Step(0.5f, 0.02f);
            Assert.That(s.WheelAngle, Is.EqualTo(Units.DegToRad(15f)).Within(1e-5f));
        }
    }
}
