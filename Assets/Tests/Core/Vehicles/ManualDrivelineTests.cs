using System;
using Ehliyet.Core.Vehicles;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.Vehicles
{
    /// <summary>Gerçek b-manual verisiyle aktarma + boyuna dinamik davranışı (aralık kontrolleri).</summary>
    public class ManualDrivelineTests
    {
        private sealed class Rig
        {
            public readonly VehicleDefinition Def = TestData.LoadVehicle("b-manual");
            public readonly ManualDriveline D;
            public float V;
            public float Distance;
            public float Grade;
            public bool Stalled;

            public Rig()
            {
                D = new ManualDriveline(Def);
                D.Engine.Start();
            }

            public void Shift(GearPosition g)
            {
                Assert.That(D.Gearbox.RequestShift(g, 1f, V), Is.EqualTo(ShiftResult.Changed));
            }

            /// <param name="clutch">Zamanın (0..1 oranında) fonksiyonu olarak debriyaj pedalı.</param>
            public void Run(float seconds, float throttle, Func<float, float> clutch, float brake = 0f,
                bool handbrake = false)
            {
                var h = Def.Simulation.MaxSubstep;
                int n = (int)Math.Round(seconds / h);
                for (int i = 0; i < n; i++)
                {
                    var m = Def.Body.Mass;
                    var ext = LongitudinalDynamics.GradeForce(m, Grade) +
                              LongitudinalDynamics.AeroForce(Def.Resistance.AeroDrag, V);
                    var res = LongitudinalDynamics.BrakeForce(Def.Brakes, brake, handbrake) +
                              LongitudinalDynamics.RollingResistance(m, Def.Resistance.RollingCoefficient, Grade);
                    V = D.Step(h, V, throttle, clutch((float)i / n), ext, res, out var stalled);
                    Stalled |= stalled;
                    Distance += V * h;
                }
            }

            public void Run(float seconds, float throttle, float clutch, float brake = 0f, bool handbrake = false) =>
                Run(seconds, throttle, _ => clutch, brake, handbrake);
        }

        private static float Ramp(float from, float to, float t) => from + (to - from) * t;

        /// <summary>
        /// Gerçekçi kalkış: gaz verilir, debriyaj 0,5 s'de kavrama noktasına gelir, kavrama bölgesinde
        /// <paramref name="biteSeconds"/> kalır, sonra tamamen bırakılır.
        /// (Tanı tablosu, 5 Ara: düzde %35 gaz + 2 s kavrama stop etmez; %7 yokuşta %50 gaz gerekir.)
        /// </summary>
        private static void SmoothLaunch(Rig r, float throttle = 0.35f, float biteSeconds = 2f)
        {
            var c = r.Def.Clutch;
            r.Run(0.5f, throttle, t => Ramp(1f, c.EngagementStartPedal, t));
            r.Run(biteSeconds, throttle, t => Ramp(c.EngagementStartPedal, c.FullEngagementPedal, t));
            r.Run(1.5f, throttle, 0f);
        }

        [Test]
        public void Neutral_FullThrottle_DoesNotMove()
        {
            var r = new Rig();
            r.Run(3f, 1f, 0f);
            Assert.That(r.V, Is.EqualTo(0f));
            Assert.That(r.Distance, Is.EqualTo(0f));
            Assert.That(r.D.Engine.Speed, Is.GreaterThan(TestVehicles.Rpm(3000f)));
        }

        [Test]
        public void Idle_InNeutral_StaysNear800()
        {
            var r = new Rig();
            r.Run(5f, 0f, 0f);
            Assert.That(r.D.Engine.Running);
            Assert.That(r.D.Engine.Speed, Is.EqualTo(TestVehicles.Rpm(800f)).Within(TestVehicles.Rpm(50f)));
        }

        [Test]
        public void FirstGear_FastClutchRelease_NoThrottle_Stalls()
        {
            var r = new Rig();
            r.Shift(GearPosition.Forward(1));
            r.Run(1f, 0f, 0f); // debriyaj tek adımda tamamen bırakıldı
            Assert.That(r.Stalled, "stop etmeliydi");
            Assert.That(r.D.Engine.Running, Is.False);
            Assert.That(r.Distance, Is.LessThan(0.5f), "sarsılıp durur, uzağa gitmez");
        }

        [Test]
        public void FirstGear_SlowReleaseWithThrottle_Moves_NoStall()
        {
            var r = new Rig();
            r.Shift(GearPosition.Forward(1));
            SmoothLaunch(r);
            Assert.That(r.Stalled, Is.False);
            Assert.That(r.D.Engine.Running);
            Assert.That(r.V, Is.GreaterThan(1f));
            Assert.That(r.D.ClutchLocked, "debriyaj bırakılınca kilitli olmalı");
            // Kilitliyken motor devri = tekerlek devri × oran
            var k = r.D.Gearbox.TotalRatio / r.Def.Body.WheelRadius;
            Assert.That(r.D.Engine.Speed, Is.EqualTo(r.V * k).Within(1e-2f));
        }

        [Test]
        public void ClutchPressed_InGear_NoDrive()
        {
            var r = new Rig();
            r.Shift(GearPosition.Forward(1));
            r.Run(3f, 1f, 1f);
            Assert.That(r.V, Is.EqualTo(0f));
            Assert.That(r.Stalled, Is.False);
        }

        [Test]
        public void Reverse_MovesBackward()
        {
            var r = new Rig();
            r.Shift(GearPosition.Reverse);
            SmoothLaunch(r);
            Assert.That(r.Stalled, Is.False);
            Assert.That(r.V, Is.LessThan(-1f));
            Assert.That(r.Distance, Is.LessThan(0f));
        }

        [Test]
        public void Brake_StopsAndHolds()
        {
            var r = new Rig();
            r.Shift(GearPosition.Forward(1));
            SmoothLaunch(r);
            Assert.That(r.V, Is.GreaterThan(1f));
            r.Run(3f, 0f, 1f, brake: 1f); // debriyaj bas, tam fren
            Assert.That(r.V, Is.EqualTo(0f));
            var d = r.Distance;
            r.Run(3f, 0f, 1f, brake: 1f);
            Assert.That(r.V, Is.EqualTo(0f));
            Assert.That(r.Distance, Is.EqualTo(d), "durduktan sonra kıpırdamaz");
            Assert.That(r.Stalled, Is.False);
        }

        [Test]
        public void Uphill_ClutchPressed_NoBrake_RollsBack()
        {
            var r = new Rig { Grade = 0.07f };
            r.Shift(GearPosition.Forward(1));
            r.Run(1f, 0f, 1f);
            Assert.That(r.V, Is.LessThan(0f));
            Assert.That(r.Distance, Is.LessThan(-0.1f));
        }

        [Test]
        public void Uphill_BrakeHolds_HandbrakeHolds()
        {
            var r = new Rig { Grade = 0.07f };
            r.Run(3f, 0f, 1f, brake: 1f);
            Assert.That(r.Distance, Is.EqualTo(0f));
            r.Run(3f, 0f, 1f, handbrake: true);
            Assert.That(r.Distance, Is.EqualTo(0f));
        }

        [Test]
        public void Uphill_LaunchWithThrottle_GoesUp()
        {
            var r = new Rig { Grade = 0.07f };
            r.Shift(GearPosition.Forward(1));
            SmoothLaunch(r, throttle: 0.5f);
            Assert.That(r.Stalled, Is.False);
            Assert.That(r.V, Is.GreaterThan(0.5f));
        }

        [Test]
        public void Uphill_LaunchWithTooLittleThrottle_Stalls()
        {
            var r = new Rig { Grade = 0.07f };
            r.Shift(GearPosition.Forward(1));
            SmoothLaunch(r, throttle: 0.15f);
            Assert.That(r.Stalled);
        }

        [Test]
        public void Coasting_ClutchPressed_Decelerates()
        {
            var r = new Rig();
            r.Shift(GearPosition.Forward(1));
            SmoothLaunch(r);
            var v0 = r.V;
            r.Run(2f, 0f, 1f);
            Assert.That(r.V, Is.LessThan(v0));
            Assert.That(r.V, Is.GreaterThan(0f), "yuvarlanma direnci yavaşlatır, 2 sn'de durdurmaz");
        }

        [Test]
        public void StepVelocity_StaticFriction()
        {
            Assert.That(LongitudinalDynamics.StepVelocity(0f, 100f, 150f, 1000f, 0.01f), Is.EqualTo(0f));
            Assert.That(LongitudinalDynamics.StepVelocity(0f, 200f, 150f, 1000f, 0.01f),
                Is.EqualTo(0.0005f).Within(1e-7f));
            Assert.That(LongitudinalDynamics.StepVelocity(0.001f, 0f, 1000f, 1000f, 0.01f), Is.EqualTo(0f),
                "sıfırdan geçerken durur, geri tepmez");
        }

        [Test]
        public void GradeForce_PullsBackUphill()
        {
            var f = LongitudinalDynamics.GradeForce(1000f, 0.07f);
            Assert.That(f, Is.LessThan(0f));
            Assert.That(f, Is.EqualTo(-1000f * 9.80665f * 0.07f / (float)Math.Sqrt(1.0049)).Within(0.01f));
        }
    }
}
