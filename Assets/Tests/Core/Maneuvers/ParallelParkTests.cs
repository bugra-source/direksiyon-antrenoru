using System.Linq;
using System.Numerics;
using Ehliyet.Core.Data;
using Ehliyet.Core.Geometry;
using Ehliyet.Core.Maneuvers;
using Ehliyet.Core.Vehicles;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.Maneuvers
{
    public class ParallelParkTests
    {
        private static ParallelParkDefinition Def() =>
            ParallelParkLoader.Load(TestData.ReadManeuverJson("parallel-park"));

        private static VehicleDefinition Car() => TestData.LoadVehicle("b-manual");

        private static ParallelParkLayout Layout() => ParallelParkLayout.Build(Def(), Car().Body);

        private static bool TouchesAnything(OrientedRect footprint, ParallelParkLayout l) =>
            Collision.Overlaps(footprint, l.Curb) || l.Cones.Any(c => Collision.Overlaps(c.Base, footprint));

        [Test]
        public void Loads_WithSourcesAndStatuses()
        {
            var d = Def();
            Assert.That(d.Id, Is.EqualTo("parallel-park"));
            Assert.That(d.NameKey, Is.EqualTo("maneuver.parallel_park.name"));
            Assert.That(d.ConeAnchors.Count, Is.EqualTo(4));
            Assert.That(d.Params.All(p => !string.IsNullOrWhiteSpace(p.Source)));
            var bayRules = d.Params.Where(p => p.Path.StartsWith("bay.")).ToList();
            Assert.That(bayRules.Count, Is.EqualTo(2));
            Assert.That(bayRules.All(p => p.Status == ParamStatus.EskiMetin), "alan ölçüleri eski resmî metinden");
        }

        [Test]
        public void BayDimensions_FromVehicle()
        {
            var l = Layout();
            Assert.That(l.BayLength, Is.EqualTo(4.30f * 1.5f).Within(1e-4f));
            Assert.That(l.BayWidth, Is.EqualTo(1.80f + 0.5f).Within(1e-4f));
            Assert.That(l.Bay.Center.Y, Is.EqualTo(-l.BayWidth / 2f).Within(1e-4f), "alanın yol kenarı y=0");
        }

        [Test]
        public void Cones_AtBayCorners_CurbSideInsetToRoad()
        {
            var l = Layout();
            var halfL = l.BayLength / 2f;
            var w = l.BayWidth;
            var byCorner = l.Cones.ToDictionary(c => c.Corner, c => c.Base.Center);
            AssertVec(byCorner[BayCorner.RearRoad], -halfL, 0f);
            AssertVec(byCorner[BayCorner.FrontRoad], halfL, 0f);
            AssertVec(byCorner[BayCorner.RearCurb], -halfL, -w + 0.15f);
            AssertVec(byCorner[BayCorner.FrontCurb], halfL, -w + 0.15f);
            Assert.That(l.Cones.All(c => !Collision.Overlaps(c.Base,
                new OrientedRect(l.Curb.Center, l.Curb.HalfLength, l.Curb.HalfWidth - 0.001f, 0f))),
                "dubalar kaldırımın üstünde değil");
        }

        [Test]
        public void Curb_OutsideBay_OnRightSideOfTraffic()
        {
            var l = Layout();
            Assert.That(l.Curb.Center.Y, Is.LessThan(-l.BayWidth));
            Assert.That(l.Curb.Center.Y + l.Curb.HalfWidth, Is.EqualTo(-l.BayWidth).Within(1e-4f));
            Assert.That(l.Curb.HalfLength * 2f, Is.EqualTo(30f).Within(1e-3f));
        }

        [Test]
        public void StartPose_AheadOfBay_NoContact()
        {
            var l = Layout();
            var body = Car().Body;
            var rearBumper = VehicleGeometry.RearBumperCenter(body, l.StartPose);
            Assert.That(rearBumper.X, Is.EqualTo(l.BayLength / 2f + 1f).Within(1e-4f));
            Assert.That(l.StartPose.Heading, Is.EqualTo(0f));
            Assert.That(l.StartPose.RearAxle.Y, Is.GreaterThan(0f), "şeritte, alanın yol tarafında");
            Assert.That(TouchesAnything(VehicleGeometry.Footprint(body, l.StartPose), l), Is.False);
        }

        [Test]
        public void CarCenteredInBay_TouchesNothing()
        {
            var l = Layout();
            var body = Car().Body;
            // Gövde merkezi alan merkezinde: arka dingil = merkez − (boy/2 − arka çıkıntı)
            var rearAxle = l.Bay.Center - new Vector2(body.Length / 2f - body.RearOverhang, 0f);
            var fp = VehicleGeometry.Footprint(body, new VehiclePose(rearAxle, 0f));
            AssertVec(fp.Center, l.Bay.Center.X, l.Bay.Center.Y);
            Assert.That(TouchesAnything(fp, l), Is.False);
        }

        [Test]
        public void ViewBounds_CoverBayAndStartCar()
        {
            var l = Layout();
            foreach (var corner in VehicleGeometry.Footprint(Car().Body, l.StartPose).GetCorners()
                         .Concat(l.Bay.GetCorners()))
            {
                Assert.That(corner.X, Is.InRange(l.ViewMin.X, l.ViewMax.X));
                Assert.That(corner.Y, Is.InRange(l.ViewMin.Y, l.ViewMax.Y));
            }
        }

        [TestCase("\"rearCurb\"", "\"nowhere\"")]
        [TestCase("\"frontCurb\"]", "\"rearCurb\"]")]
        [TestCase("\"value\": 1.5,", "\"value\": 0.9,")]
        public void InvalidData_Throws(string find, string replace)
        {
            var json = TestData.ReadManeuverJson("parallel-park");
            Assert.That(json, Does.Contain(find));
            Assert.Throws<DataException>(() => ParallelParkLoader.Load(json.Replace(find, replace)));
        }

        private static void AssertVec(Vector2 v, float x, float y)
        {
            Assert.That(v.X, Is.EqualTo(x).Within(1e-4f), "x");
            Assert.That(v.Y, Is.EqualTo(y).Within(1e-4f), "y");
        }
    }
}
