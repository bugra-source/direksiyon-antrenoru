using System.Numerics;
using Ehliyet.Core.Common;
using Ehliyet.Core.Geometry;
using Ehliyet.Core.Vehicles;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.Geometry
{
    public class OrientedRectTests
    {
        private const float Eps = 1e-5f;

        private static void AssertVec(Vector2 actual, float x, float y)
        {
            Assert.That(actual.X, Is.EqualTo(x).Within(Eps), "x");
            Assert.That(actual.Y, Is.EqualTo(y).Within(Eps), "y");
        }

        [Test]
        public void Corners_HeadingZero()
        {
            var r = new OrientedRect(new Vector2(1f, 2f), 2f, 1f, 0f);
            var c = r.GetCorners();
            AssertVec(c[0], 3f, 3f);   // ön-sol
            AssertVec(c[1], -1f, 3f);  // arka-sol
            AssertVec(c[2], -1f, 1f);  // arka-sağ
            AssertVec(c[3], 3f, 1f);   // ön-sağ
        }

        [Test]
        public void Corners_Heading90()
        {
            var r = new OrientedRect(Vector2.Zero, 2f, 1f, Units.Pi / 2f);
            var c = r.GetCorners();
            AssertVec(c[0], -1f, 2f);  // ileri = +y, sol = -x
            AssertVec(c[2], 1f, -2f);
        }

        [Test]
        public void Corners_ArbitraryHeading_PreserveSidesAndCenter()
        {
            var r = new OrientedRect(new Vector2(5f, -3f), 2.15f, 0.9f, 0.7f);
            var c = r.GetCorners();
            Assert.That(Vector2.Distance(c[0], c[1]), Is.EqualTo(4.3f).Within(1e-4f));
            Assert.That(Vector2.Distance(c[1], c[2]), Is.EqualTo(1.8f).Within(1e-4f));
            var mid = (c[0] + c[1] + c[2] + c[3]) / 4f;
            AssertVec(mid, 5f, -3f);
            // Kenarlar dik
            Assert.That(Vector2.Dot(c[0] - c[1], c[1] - c[2]), Is.EqualTo(0f).Within(1e-4f));
        }

        [Test]
        public void Contains()
        {
            var r = new OrientedRect(Vector2.Zero, 2f, 1f, Units.Pi / 4f);
            Assert.That(r.Contains(Vector2.Zero));
            Assert.That(r.Contains(Direction.Forward(Units.Pi / 4f) * 1.9f));
            Assert.That(r.Contains(Direction.Forward(Units.Pi / 4f) * 2.1f), Is.False);
            Assert.That(r.Contains(Direction.Left(Units.Pi / 4f) * 1.1f), Is.False);
        }

        [Test]
        public void Footprint_CenterOffsetFromRearAxle()
        {
            var body = TestVehicles.Body(); // boy 4,0; arka çıkıntı 0,5 → merkez arka dingilden 1,5 ileride
            var pose = new VehiclePose(new Vector2(10f, 0f), Units.Pi / 2f);
            var fp = VehicleGeometry.Footprint(body, pose);
            AssertVec(fp.Center, 10f, 1.5f);
            Assert.That(fp.HalfLength, Is.EqualTo(2f).Within(Eps));
            Assert.That(fp.HalfWidth, Is.EqualTo(1f).Within(Eps));
            Assert.That(fp.Heading, Is.EqualTo(pose.Heading));
        }

        [Test]
        public void BumpersAndFrontAxle()
        {
            var body = TestVehicles.Body();
            var pose = new VehiclePose(Vector2.Zero, 0f);
            AssertVec(VehicleGeometry.FrontAxleCenter(body, pose), 2.5f, 0f);
            AssertVec(VehicleGeometry.FrontBumperCenter(body, pose), 3.5f, 0f);
            AssertVec(VehicleGeometry.RearBumperCenter(body, pose), -0.5f, 0f);
            var fp = VehicleGeometry.Footprint(body, pose);
            Assert.That(fp.Contains(VehicleGeometry.FrontBumperCenter(body, pose)));
            Assert.That(fp.Contains(VehicleGeometry.RearBumperCenter(body, pose)));
        }
    }
}
