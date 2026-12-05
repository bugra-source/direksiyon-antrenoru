using System;
using Ehliyet.Core.Common;
using Ehliyet.Core.Vehicles;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.Vehicles
{
    public class AutomaticGearboxTests
    {
        private static AutomaticGearbox Make() => new AutomaticGearbox(new AutomaticGearboxDefinition
        {
            ForwardRatios = new[] { 4f, 2f, 1f },
            ReverseRatio = 3f,
            FinalDrive = 3f,
            UpshiftSpeeds = new[] { 5f, 10f },
            DownshiftSpeeds = new[] { 3f, 7f },
            DirectionChangeMaxSpeed = 0.5f,
        });

        [Test]
        public void StartsInPark_ZeroRatio()
        {
            var g = Make();
            Assert.That(g.Gear, Is.EqualTo(GearPosition.Park));
            Assert.That(g.IsParked);
            Assert.That(g.TotalRatio, Is.EqualTo(0f));
        }

        [Test]
        public void Ratios()
        {
            var g = Make();
            g.RequestShift(GearPosition.Drive, 0f);
            Assert.That(g.TotalRatio, Is.EqualTo(12f));
            g.RequestShift(GearPosition.Reverse, 0f);
            Assert.That(g.TotalRatio, Is.EqualTo(-9f));
            g.RequestShift(GearPosition.Neutral, 0f);
            Assert.That(g.TotalRatio, Is.EqualTo(0f));
        }

        [Test]
        public void ManualGearPositions_Rejected()
        {
            var g = Make();
            Assert.That(g.RequestShift(GearPosition.Forward(1), 0f), Is.EqualTo(ShiftResult.Rejected));
        }

        [Test]
        public void ParkWhileMoving_Rejected()
        {
            var g = Make();
            g.RequestShift(GearPosition.Drive, 0f);
            Assert.That(g.RequestShift(GearPosition.Park, 2f), Is.EqualTo(ShiftResult.Rejected));
            Assert.That(g.RequestShift(GearPosition.Park, -2f), Is.EqualTo(ShiftResult.Rejected));
            Assert.That(g.RequestShift(GearPosition.Park, 0.2f), Is.EqualTo(ShiftResult.Changed));
        }

        [Test]
        public void ReverseWhileMovingForward_Rejected_DriveWhileRollingBack_Rejected()
        {
            var g = Make();
            g.RequestShift(GearPosition.Neutral, 0f);
            Assert.That(g.RequestShift(GearPosition.Reverse, 2f), Is.EqualTo(ShiftResult.Rejected));
            Assert.That(g.RequestShift(GearPosition.Drive, -2f), Is.EqualTo(ShiftResult.Rejected));
            Assert.That(g.RequestShift(GearPosition.Neutral, 20f), Is.EqualTo(ShiftResult.Unchanged));
        }

        [Test]
        public void AutoShift_UpAndDown_WithHysteresis()
        {
            var g = Make();
            g.RequestShift(GearPosition.Drive, 0f);
            Assert.That(g.DriveGearIndex, Is.EqualTo(1));
            Assert.That(g.UpdateAutoShift(6f), Is.True);
            Assert.That(g.DriveGearIndex, Is.EqualTo(2));
            g.UpdateAutoShift(4f); // 3 < 4 < 5: histerezis, 2'de kalır
            Assert.That(g.DriveGearIndex, Is.EqualTo(2));
            g.UpdateAutoShift(11f);
            Assert.That(g.DriveGearIndex, Is.EqualTo(3));
            g.UpdateAutoShift(2f);
            Assert.That(g.DriveGearIndex, Is.EqualTo(1));
        }

        [Test]
        public void EnteringDrive_PicksGearForSpeed()
        {
            var g = Make();
            g.RequestShift(GearPosition.Neutral, 0f);
            g.RequestShift(GearPosition.Drive, 12f);
            Assert.That(g.DriveGearIndex, Is.EqualTo(3));
        }
    }

    /// <summary>Gerçek b-automatic verisiyle davranış (aralık kontrolleri).</summary>
    public class AutomaticDrivelineTests
    {
        private sealed class Rig
        {
            public readonly VehicleDefinition Def = TestData.LoadVehicle("b-automatic");
            public readonly AutomaticDriveline D;
            public float V;
            public float Distance;
            public float Grade;

            public Rig(GearPosition gear)
            {
                D = new AutomaticDriveline(Def);
                D.Engine.Start();
                Assert.That(D.Gearbox.RequestShift(gear, 0f), Is.Not.EqualTo(ShiftResult.Rejected));
            }

            public void Run(float seconds, float throttle, float brake = 0f, bool handbrake = false)
            {
                var h = Def.Simulation.MaxSubstep;
                int n = (int)Math.Round(seconds / h);
                var m = Def.Body.Mass;
                for (int i = 0; i < n; i++)
                {
                    var ext = LongitudinalDynamics.GradeForce(m, Grade) +
                              LongitudinalDynamics.AeroForce(Def.Resistance.AeroDrag, V);
                    var res = LongitudinalDynamics.BrakeForce(Def.Brakes, brake, handbrake) +
                              LongitudinalDynamics.RollingResistance(m, Def.Resistance.RollingCoefficient, Grade);
                    V = D.Step(h, V, throttle, ext, res, out _);
                    Distance += V * h;
                    Assert.That(D.Engine.Running, "otomatikte motor stop etmemeli");
                }
            }
        }

        [Test]
        public void Drive_Flat_CreepsWithinRange()
        {
            var r = new Rig(GearPosition.Drive);
            r.Run(30f, 0f);
            var kmh = Units.MpsToKmh(r.V);
            Assert.That(kmh, Is.InRange(3f, 8f), $"sürünme hızı {kmh:F1} km/sa");
            Assert.That(r.D.Gearbox.DriveGearIndex, Is.EqualTo(1));
        }

        [Test]
        public void Drive_BrakeHeld_StaysStill_NoStall()
        {
            var r = new Rig(GearPosition.Drive);
            r.Run(30f, 0f, brake: 0.3f);
            Assert.That(r.V, Is.EqualTo(0f));
            Assert.That(r.Distance, Is.EqualTo(0f));
            Assert.That(r.D.Engine.Speed, Is.GreaterThan(TestVehicles.Rpm(650f)));
        }

        [Test]
        public void Neutral_NoCreep()
        {
            var r = new Rig(GearPosition.Neutral);
            r.Run(10f, 0f);
            Assert.That(r.V, Is.EqualTo(0f));
        }

        [Test]
        public void Reverse_CreepsBackward()
        {
            var r = new Rig(GearPosition.Reverse);
            r.Run(30f, 0f);
            Assert.That(Units.MpsToKmh(r.V), Is.InRange(-8f, -3f));
            Assert.That(r.Distance, Is.LessThan(0f));
        }

        [Test]
        public void Park_OnSlope_DoesNotMove_EvenWithThrottle()
        {
            var r = new Rig(GearPosition.Park) { Grade = 0.07f };
            r.Run(5f, 0.5f);
            Assert.That(r.V, Is.EqualTo(0f));
            Assert.That(r.Distance, Is.EqualTo(0f));
        }

        [Test]
        public void Drive_Uphill_NoThrottleNoBrake_RollsBack()
        {
            // Yol haritası: otomatikte yokuşta frenden gaza geçerken geri kayma riski.
            var r = new Rig(GearPosition.Drive) { Grade = 0.07f };
            r.Run(2f, 0f);
            Assert.That(r.V, Is.LessThan(0f));
            Assert.That(r.Distance, Is.LessThan(0f));
        }

        [Test]
        public void Drive_Uphill_Throttle_Climbs()
        {
            var r = new Rig(GearPosition.Drive) { Grade = 0.07f };
            r.Run(5f, 0.4f);
            Assert.That(r.V, Is.GreaterThan(1f));
        }

        [Test]
        public void Drive_Accelerating_Upshifts_ThenDownshiftsWhenBraking()
        {
            var r = new Rig(GearPosition.Drive);
            r.Run(15f, 0.6f);
            Assert.That(r.D.Gearbox.DriveGearIndex, Is.GreaterThan(2));
            r.Run(15f, 0f, brake: 0.3f);
            Assert.That(r.V, Is.EqualTo(0f));
            Assert.That(r.D.Gearbox.DriveGearIndex, Is.EqualTo(1));
        }

        [Test]
        public void Drive_BrakeAndFullThrottle_EngineStallSpeedBounded()
        {
            var r = new Rig(GearPosition.Drive);
            r.Run(5f, 1f, brake: 1f);
            Assert.That(r.V, Is.EqualTo(0f));
            // Konvertör "stall" devri: motor kesiciye kadar çıkmaz
            Assert.That(r.D.Engine.Speed, Is.InRange(TestVehicles.Rpm(1500f), TestVehicles.Rpm(4000f)));
        }
    }
}
