using System.Numerics;
using Ehliyet.Core.Common;
using Ehliyet.Core.Geometry;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.Geometry
{
    public class RectRectCollisionTests
    {
        private static OrientedRect Rect(float x, float y, float halfLength = 2f, float halfWidth = 1f, float deg = 0f) =>
            new OrientedRect(new Vector2(x, y), halfLength, halfWidth, Units.DegToRad(deg));

        private static void AssertOverlap(OrientedRect a, OrientedRect b, bool expected)
        {
            Assert.That(Collision.Overlaps(a, b), Is.EqualTo(expected), "a-b");
            Assert.That(Collision.Overlaps(b, a), Is.EqualTo(expected), "b-a (simetri)");
        }

        [Test]
        public void FarApart() => AssertOverlap(Rect(0, 0), Rect(10, 0), false);

        [Test]
        public void Overlapping() => AssertOverlap(Rect(0, 0), Rect(3, 0.5f), true);

        [Test]
        public void SameRect() => AssertOverlap(Rect(1, 1), Rect(1, 1), true);

        [Test]
        public void OneInsideOther() => AssertOverlap(Rect(0, 0, 5f, 5f), Rect(1, 1, 0.5f, 0.5f, 30f), true);

        [Test]
        public void Touching_EdgeToEdge_CountsAsContact()
        {
            AssertOverlap(Rect(0, 0), Rect(4f, 0f), true);       // uç uca
            AssertOverlap(Rect(0, 0), Rect(0f, 2f), true);       // yan yana
            AssertOverlap(Rect(0, 0), Rect(4.001f, 0f), false);  // hemen ayrık
        }

        [Test]
        public void Rotated45_AabbsOverlap_ButRectsDoNot()
        {
            // 45° dönmüş küçük kare, büyük karenin köşesinin yakınında: AABB'ler çakışır, SAT ayırır.
            var a = Rect(0, 0, 1f, 1f);
            var b = Rect(2.0f, 2.0f, 1f, 1f, 45f); // b'nin AABB yarı genişliği √2 ≈ 1,414
            AssertOverlap(a, b, false);
        }

        [Test]
        public void Rotated45_Overlapping() =>
            AssertOverlap(Rect(0, 0, 1f, 1f), Rect(1.5f, 1.5f, 1f, 1f, 45f), true);

        [Test]
        public void CarCornerAgainstLongCurb()
        {
            var curb = Rect(0f, -3f, 20f, 0.15f);          // üst kenarı y = -2,85
            var car = Rect(0f, -1.5f, 2.15f, 0.9f, 20f);   // 20° dönük araç
            // Köşenin en alt noktası: -1,5 - (2,15·sin20 + 0,9·cos20) = -1,5 - 1,581 = -3,08 → kaldırıma girer
            AssertOverlap(car, curb, true);
            AssertOverlap(Rect(0f, -1.1f, 2.15f, 0.9f, 20f), curb, false); // alt köşe -2,68
        }

        [Test]
        public void CrossShape_NoCornerInside_StillOverlaps()
        {
            AssertOverlap(Rect(0, 0, 5f, 0.5f), Rect(0, 0, 5f, 0.5f, 90f), true);
        }
    }

    public class CircleRectCollisionTests
    {
        private static readonly OrientedRect Box = new OrientedRect(Vector2.Zero, 2f, 1f, 0f);

        [Test]
        public void CenterInside() =>
            Assert.That(Collision.Overlaps(new Circle(new Vector2(0.5f, 0.2f), 0.15f), Box));

        [Test]
        public void TouchingSide_CountsAsContact()
        {
            // Tam temsil edilen sayılar: teğet testi float yuvarlamasına bağlı olmasın.
            Assert.That(Collision.Overlaps(new Circle(new Vector2(0f, 1.25f), 0.25f), Box));
            Assert.That(Collision.Overlaps(new Circle(new Vector2(0f, 1.26f), 0.25f), Box), Is.False);
            Assert.That(Collision.Overlaps(new Circle(new Vector2(2.25f, 0f), 0.25f), Box));
        }

        [Test]
        public void CornerRegion_UsesDistanceNotBoundingBox()
        {
            // Köşe (2,1). (2,12; 1,12): iki eksende de yarıçap içinde ama köşeye uzaklık 0,17 > 0,15.
            Assert.That(Collision.Overlaps(new Circle(new Vector2(2.12f, 1.12f), 0.15f), Box), Is.False);
            Assert.That(Collision.Overlaps(new Circle(new Vector2(2.10f, 1.10f), 0.15f), Box));
        }

        [Test]
        public void RotatedRect()
        {
            var rect = new OrientedRect(new Vector2(5f, 5f), 2f, 1f, Units.DegToRad(90f)); // uzun eksen +y
            Assert.That(Collision.Overlaps(new Circle(new Vector2(5f, 7.1f), 0.15f), rect));
            Assert.That(Collision.Overlaps(new Circle(new Vector2(7.1f, 5f), 0.15f), rect), Is.False);
            Assert.That(Collision.Overlaps(new Circle(new Vector2(6.1f, 5f), 0.15f), rect));
        }

        [Test]
        public void LargeCircle_ContainsRect() =>
            Assert.That(Collision.Overlaps(new Circle(new Vector2(0f, 0f), 10f), Box));
    }
}
