using System.Linq;
using Ehliyet.Core.Data;
using Ehliyet.Core.Exam;
using Ehliyet.Core.Maneuvers;
using Ehliyet.Core.Vehicles;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.Maneuvers
{
    public class ParallelParkChecksLoaderTests
    {
        private static JObject Root() => JObject.Parse(TestData.ReadManeuverJson("parallel-park"));

        [Test]
        public void ChecksAndExitThresholds_AreRead_AsEstimates()
        {
            var def = ParallelParkLoader.Load(TestData.ReadManeuverJson("parallel-park"));

            Assert.That(def.Checks.ApproachSignal, Is.EqualTo(SignalSide.Right));
            Assert.That(def.Checks.ExitSignal, Is.EqualTo(SignalSide.Left));
            Assert.That(def.Checks.ExitMirrors, Is.EqualTo(new[] { Glance.LeftMirror, Glance.InteriorMirror }));
            Assert.That(def.Checks.ExitShoulder, Is.EqualTo(Glance.LeftShoulder));
            Assert.That(def.ExitClearance, Is.EqualTo(0.1f).Within(1e-5f));
            Assert.That(def.ExitForwardDistance, Is.EqualTo(1f).Within(1e-5f));
            var added = def.Params.Where(p => p.Path.StartsWith("checks.") || p.Path.StartsWith("exit.")).ToList();
            Assert.That(added.Count, Is.EqualTo(6));
            Assert.That(added.All(p => p.Status == ParamStatus.Tahmin));
        }

        [Test]
        public void MirrorList_CanBeChangedInData()
        {
            var root = Root();
            root["checks"]["exitMirrors"]["value"] = new JArray("right");

            var def = ParallelParkLoader.Load(root.ToString());

            Assert.That(def.Checks.ExitMirrors, Is.EqualTo(new[] { Glance.RightMirror }));
        }

        [TestCase("checks", "approachSignal", "\"up\"")]
        [TestCase("checks", "exitMirrors", "[]")]
        [TestCase("checks", "exitShoulder", "1")]
        [TestCase("exit", "clearance", "-0.1")]
        [TestCase("exit", "forwardDistance", "0")]
        public void BadValue_Throws(string section, string name, string value)
        {
            var root = Root();
            root[section][name]["value"] = JToken.Parse(value);

            Assert.Throws<DataException>(() => ParallelParkLoader.Load(root.ToString()));
        }
    }
}
