using Ehliyet.Game.Cameras;
using NUnit.Framework;

namespace Ehliyet.Game.Tests
{
    public class HeadTurnTests
    {
        private static void Hold(HeadTurn turn, float seconds, bool left, bool right)
        {
            var steps = (int)(seconds * 100f);
            for (var i = 0; i < steps; i++) turn.Step(0.01f, left, right);
        }

        [Test]
        public void StartsFacingForward()
        {
            Assert.That(new HeadTurn(110f, 400f).Yaw, Is.Zero);
        }

        [Test]
        public void HoldingLeft_TurnsLeftAtConstantSpeed_AndStopsAtLimit()
        {
            var turn = new HeadTurn(110f, 400f);

            Hold(turn, 0.1f, true, false);
            Assert.That(turn.Yaw, Is.EqualTo(-40f).Within(0.01f));

            Hold(turn, 1f, true, false);
            Assert.That(turn.Yaw, Is.EqualTo(-110f));
        }

        [Test]
        public void HoldingRight_TurnsRight()
        {
            var turn = new HeadTurn(110f, 400f);

            Hold(turn, 1f, false, true);

            Assert.That(turn.Yaw, Is.EqualTo(110f));
        }

        [Test]
        public void Release_ReturnsForward_WithoutOvershoot()
        {
            var turn = new HeadTurn(110f, 400f);
            Hold(turn, 1f, true, false);

            Hold(turn, 0.1f, false, false);
            Assert.That(turn.Yaw, Is.EqualTo(-70f).Within(0.01f));

            Hold(turn, 1f, false, false);
            Assert.That(turn.Yaw, Is.Zero);
        }

        [Test]
        public void BothPressed_LooksForward()
        {
            var turn = new HeadTurn(110f, 400f);
            Hold(turn, 1f, true, false);

            Hold(turn, 1f, true, true);

            Assert.That(turn.Yaw, Is.Zero);
        }

        [Test]
        public void IsLookingAway_FollowsHideAngle()
        {
            var turn = new HeadTurn(110f, 400f);
            Assert.That(turn.IsLookingAway(15f), Is.False);

            Hold(turn, 0.05f, false, true); // 20 derece
            Assert.That(turn.IsLookingAway(15f), Is.True);

            Hold(turn, 1f, false, false);
            Assert.That(turn.IsLookingAway(15f), Is.False);
        }

        [Test]
        public void LargeFrameStep_DoesNotOvershoot()
        {
            var turn = new HeadTurn(110f, 400f);

            turn.Step(5f, false, true);

            Assert.That(turn.Yaw, Is.EqualTo(110f));
        }
    }
}
