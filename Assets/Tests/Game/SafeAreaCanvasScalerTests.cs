using Ehliyet.Game.UI;
using NUnit.Framework;
using UnityEngine;

namespace Ehliyet.Game.Tests
{
    public class SafeAreaCanvasScalerTests
    {
        private static readonly Vector2 Design = new Vector2(844f, 390f);

        // Geniş ekran, 16:9, 4:3 ve çentik payı düşülmüş alan.
        [TestCase(2400f, 1080f)]
        [TestCase(1920f, 1080f)]
        [TestCase(1280f, 720f)]
        [TestCase(1600f, 1200f)]
        [TestCase(2276f, 1080f)]
        public void LogicalSafeArea_AlwaysHoldsTheDesign_AndOneSideMatches(float width, float height)
        {
            var scale = SafeAreaCanvasScaler.ScaleFor(new Vector2(width, height), Design);
            var logical = new Vector2(width, height) / scale;

            Assert.That(logical.x, Is.GreaterThanOrEqualTo(Design.x - 0.01f));
            Assert.That(logical.y, Is.GreaterThanOrEqualTo(Design.y - 0.01f));
            Assert.That(Mathf.Min(logical.x - Design.x, logical.y - Design.y), Is.EqualTo(0f).Within(0.01f));
        }

        [Test]
        public void SixteenByNine_IsLimitedByWidth()
        {
            var scale = SafeAreaCanvasScaler.ScaleFor(new Vector2(1920f, 1080f), Design);

            Assert.That(scale, Is.EqualTo(1920f / 844f).Within(1e-4f));
        }
    }
}
