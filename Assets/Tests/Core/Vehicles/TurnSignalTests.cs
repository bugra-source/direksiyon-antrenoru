using Ehliyet.Core.Common;
using Ehliyet.Core.Vehicles;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.Vehicles
{
    public class TurnSignalTests
    {
        private const float Dt = 0.02f;

        private static float Deg(float degrees) => Units.DegToRad(degrees);

        private static TurnSignal Signal() => new TurnSignal(new SignalDefinition
        {
            ArmWheelAngle = Deg(8f),
            CancelWheelAngle = Deg(2f),
            BlinkPeriod = 0.8f,
        });

        [Test]
        public void StartsOff_AndDark()
        {
            var signal = Signal();

            Assert.That(signal.Side, Is.EqualTo(SignalSide.None));
            Assert.That(signal.Lit, Is.False);
        }

        [Test]
        public void Toggle_TurnsOn_AndSameSideTurnsOff()
        {
            var signal = Signal();

            signal.Toggle(SignalSide.Right);
            Assert.That(signal.Side, Is.EqualTo(SignalSide.Right));

            signal.Toggle(SignalSide.Right);
            Assert.That(signal.Side, Is.EqualTo(SignalSide.None));
        }

        [Test]
        public void Set_DoesNotToggle_AndNoneTurnsOff()
        {
            var signal = Signal();

            signal.Set(SignalSide.Left);
            signal.Set(SignalSide.Left);
            Assert.That(signal.Side, Is.EqualTo(SignalSide.Left));

            signal.Set(SignalSide.None);
            Assert.That(signal.Side, Is.EqualTo(SignalSide.None));
        }

        [Test]
        public void OtherSide_SwitchesDirectly()
        {
            var signal = Signal();
            signal.Toggle(SignalSide.Right);

            signal.Toggle(SignalSide.Left);

            Assert.That(signal.Side, Is.EqualTo(SignalSide.Left));
        }

        [TestCase(SignalSide.Right, 1f)]
        [TestCase(SignalSide.Left, -1f)]
        public void CancelsWhenWheelReturnsToCentre_AfterTurningThatWay(SignalSide side, float sign)
        {
            var signal = Signal();
            signal.Toggle(side);

            Assert.That(signal.Step(Dt, sign * Deg(20f)), Is.False);
            Assert.That(signal.Step(Dt, sign * Deg(5f)), Is.False);
            Assert.That(signal.Side, Is.EqualTo(side));

            Assert.That(signal.Step(Dt, sign * Deg(1f)), Is.True);
            Assert.That(signal.Side, Is.EqualTo(SignalSide.None));
        }

        // Direksiyon tek adımda bir yandan öbür yana geçse de (ortada örnek olmadan) kapanır.
        [Test]
        public void CancelsWhenWheelPassesThroughCentreInOneStep()
        {
            var signal = Signal();
            signal.Toggle(SignalSide.Right);
            signal.Step(Dt, Deg(30f));

            Assert.That(signal.Step(Dt, Deg(-30f)), Is.True);
            Assert.That(signal.Side, Is.EqualTo(SignalSide.None));
        }

        [Test]
        public void StaysOn_IfNeverTurnedThatWay()
        {
            var signal = Signal();
            signal.Toggle(SignalSide.Right);

            for (var i = 0; i < 100; i++) signal.Step(Dt, 0f);
            signal.Step(Dt, Deg(-30f)); // ters yöne kırmak kurmaz
            signal.Step(Dt, 0f);

            Assert.That(signal.Side, Is.EqualTo(SignalSide.Right));
        }

        [Test]
        public void SmallSteering_DoesNotArm()
        {
            var signal = Signal();
            signal.Toggle(SignalSide.Right);

            signal.Step(Dt, Deg(6f));
            signal.Step(Dt, 0f);

            Assert.That(signal.Side, Is.EqualTo(SignalSide.Right));
        }

        [Test]
        public void ToggleAgain_Disarms()
        {
            var signal = Signal();
            signal.Toggle(SignalSide.Right);
            signal.Step(Dt, Deg(20f));

            signal.Toggle(SignalSide.Left);
            signal.Toggle(SignalSide.Right);

            Assert.That(signal.Step(Dt, 0f), Is.False);
            Assert.That(signal.Side, Is.EqualTo(SignalSide.Right));
        }

        [Test]
        public void Blinks_HalfThePeriodOn_HalfOff()
        {
            var signal = Signal();
            signal.Toggle(SignalSide.Left);
            Assert.That(signal.Lit, Is.True);

            for (var i = 0; i < 25; i++) signal.Step(Dt, 0f); // 0,5 s
            Assert.That(signal.Lit, Is.False);

            for (var i = 0; i < 20; i++) signal.Step(Dt, 0f); // 0,9 s
            Assert.That(signal.Lit, Is.True);
        }

        [Test]
        public void Reset_TurnsOff()
        {
            var signal = Signal();
            signal.Toggle(SignalSide.Left);

            signal.Reset();

            Assert.That(signal.Side, Is.EqualTo(SignalSide.None));
            Assert.That(signal.Lit, Is.False);
        }
    }
}
