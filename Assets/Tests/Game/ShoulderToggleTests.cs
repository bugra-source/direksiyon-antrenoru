using Ehliyet.Game.Cameras;
using NUnit.Framework;

namespace Ehliyet.Game.Tests
{
    public class ShoulderToggleTests
    {
        [Test]
        public void StartsFacingForward()
        {
            Assert.That(new ShoulderToggle().Active, Is.Null);
        }

        [Test]
        public void Tap_LooksThatSide_SecondTapReturnsForward()
        {
            var toggle = new ShoulderToggle();

            toggle.Tap(ShoulderSide.Left);
            Assert.That(toggle.Active, Is.EqualTo(ShoulderSide.Left));

            toggle.Tap(ShoulderSide.Left);
            Assert.That(toggle.Active, Is.Null);
        }

        [Test]
        public void TapOtherSide_SwitchesDirectly()
        {
            var toggle = new ShoulderToggle();
            toggle.Tap(ShoulderSide.Left);

            toggle.Tap(ShoulderSide.Right);

            Assert.That(toggle.Active, Is.EqualTo(ShoulderSide.Right));
        }

        [Test]
        public void Clear_ReturnsForward()
        {
            var toggle = new ShoulderToggle();
            toggle.Tap(ShoulderSide.Right);

            toggle.Clear();

            Assert.That(toggle.Active, Is.Null);
        }
    }
}
