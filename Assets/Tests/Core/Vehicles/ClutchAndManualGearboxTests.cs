using Ehliyet.Core.Vehicles;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.Vehicles
{
    public class ClutchTests
    {
        private static Clutch Make() => new Clutch(new ClutchDefinition
        {
            EngagementStartPedal = 0.7f,
            FullEngagementPedal = 0.2f,
            MaxTorque = 200f,
        });

        [Test]
        public void Pressed_NoCapacity()
        {
            var c = Make();
            Assert.That(c.Engagement(1f), Is.EqualTo(0f));
            Assert.That(c.Engagement(0.7f), Is.EqualTo(0f));
            Assert.That(c.Capacity(1f), Is.EqualTo(0f));
        }

        [Test]
        public void Released_FullCapacity()
        {
            var c = Make();
            Assert.That(c.Engagement(0f), Is.EqualTo(1f));
            Assert.That(c.Engagement(0.2f), Is.EqualTo(1f));
            Assert.That(c.Capacity(0f), Is.EqualTo(200f));
        }

        [Test]
        public void BiteZone_MonotonicAndHalfAtMiddle()
        {
            var c = Make();
            var prev = 0f;
            for (float p = 0.7f; p >= 0.2f; p -= 0.01f)
            {
                var e = c.Engagement(p);
                Assert.That(e, Is.GreaterThanOrEqualTo(prev));
                Assert.That(e, Is.InRange(0f, 1f));
                prev = e;
            }
            Assert.That(c.Engagement(0.45f), Is.EqualTo(0.5f).Within(1e-4f));
        }

        [Test]
        public void PedalOutOfRange_IsClamped()
        {
            var c = Make();
            Assert.That(c.Engagement(1.5f), Is.EqualTo(0f));
            Assert.That(c.Engagement(-1f), Is.EqualTo(1f));
        }
    }

    public class ManualGearboxTests
    {
        private static ManualGearbox Make() => new ManualGearbox(new ManualGearboxDefinition
        {
            ForwardRatios = new[] { 4f, 2f, 1f },
            ReverseRatio = 3.5f,
            FinalDrive = 4f,
            ShiftMinClutchPedal = 0.85f,
            DirectionChangeMaxSpeed = 0.5f,
        });

        [Test]
        public void StartsInNeutral_ZeroRatio()
        {
            var g = Make();
            Assert.That(g.Gear, Is.EqualTo(GearPosition.Neutral));
            Assert.That(g.InGear, Is.False);
            Assert.That(g.TotalRatio, Is.EqualTo(0f));
        }

        [Test]
        public void ForwardAndReverse_Ratios()
        {
            var g = Make();
            Assert.That(g.RequestShift(GearPosition.Forward(1), 1f, 0f), Is.EqualTo(ShiftResult.Changed));
            Assert.That(g.TotalRatio, Is.EqualTo(16f));
            g.RequestShift(GearPosition.Forward(3), 1f, 0f);
            Assert.That(g.TotalRatio, Is.EqualTo(4f));
            g.RequestShift(GearPosition.Reverse, 1f, 0f);
            Assert.That(g.TotalRatio, Is.EqualTo(-14f), "geri vites negatif");
        }

        [Test]
        public void ShiftWithoutClutch_Rejected()
        {
            var g = Make();
            Assert.That(g.RequestShift(GearPosition.Forward(1), 0.5f, 0f), Is.EqualTo(ShiftResult.Rejected));
            Assert.That(g.Gear, Is.EqualTo(GearPosition.Neutral));
        }

        [Test]
        public void ToNeutral_WithoutClutch_Allowed()
        {
            var g = Make();
            g.RequestShift(GearPosition.Forward(1), 1f, 0f);
            Assert.That(g.RequestShift(GearPosition.Neutral, 0f, 3f), Is.EqualTo(ShiftResult.Changed));
        }

        [Test]
        public void SameGear_Unchanged()
        {
            var g = Make();
            Assert.That(g.RequestShift(GearPosition.Neutral, 0f, 0f), Is.EqualTo(ShiftResult.Unchanged));
        }

        [Test]
        public void ReverseWhileMovingForward_Rejected()
        {
            var g = Make();
            Assert.That(g.RequestShift(GearPosition.Reverse, 1f, 2f), Is.EqualTo(ShiftResult.Rejected));
            Assert.That(g.RequestShift(GearPosition.Reverse, 1f, 0.3f), Is.EqualTo(ShiftResult.Changed));
        }

        [Test]
        public void ForwardWhileRollingBack_Rejected()
        {
            var g = Make();
            Assert.That(g.RequestShift(GearPosition.Forward(1), 1f, -2f), Is.EqualTo(ShiftResult.Rejected));
        }

        [Test]
        public void InvalidGears_Rejected()
        {
            var g = Make();
            Assert.That(g.RequestShift(GearPosition.Drive, 1f, 0f), Is.EqualTo(ShiftResult.Rejected));
            Assert.That(g.RequestShift(GearPosition.Park, 1f, 0f), Is.EqualTo(ShiftResult.Rejected));
            Assert.That(g.RequestShift(GearPosition.Forward(4), 1f, 0f), Is.EqualTo(ShiftResult.Rejected));
            Assert.That(g.RequestShift(GearPosition.Forward(0), 1f, 0f), Is.EqualTo(ShiftResult.Rejected));
        }
    }
}
