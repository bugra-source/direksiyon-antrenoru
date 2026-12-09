using System.IO;
using System.Linq;
using Ehliyet.Core.Countries;
using Ehliyet.Core.Data;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.Countries
{
    public class ManeuverCatalogTests
    {
        private static string Json() => File.ReadAllText("Assets/Data/Countries/TR/country.json");

        private static JObject Parsed() => JObject.Parse(Json());

        [Test]
        public void RealFile_ListsParkThenHill()
        {
            var catalog = ManeuverCatalogLoader.Load(Json());

            Assert.That(catalog.CountryId, Is.EqualTo("TR"));
            Assert.That(catalog.Maneuvers.Select(m => m.Id), Is.EqualTo(new[] { "parallel-park", "hill-start", "emergency-stop" }));
            Assert.That(catalog.Find("hill-start").SceneName, Is.EqualTo("HillStart"));
            Assert.That(catalog.Find("parallel-park").SceneName, Is.EqualTo("ParallelPark"));
            Assert.That(catalog.Find("emergency-stop").SceneName, Is.EqualTo("EmergencyStop"));
        }

        [Test]
        public void EveryNameKey_ExistsInTurkishFile()
        {
            var strings = (JObject)JObject.Parse(File.ReadAllText("Assets/Data/Localization/tr.json"))["strings"];
            foreach (var entry in ManeuverCatalogLoader.Load(Json()).Maneuvers)
                Assert.That(strings.ContainsKey(entry.NameKey), Is.True, entry.NameKey);
        }

        [Test]
        public void EveryScene_IsInBuildSettings()
        {
            var settings = File.ReadAllText("ProjectSettings/EditorBuildSettings.asset");
            foreach (var entry in ManeuverCatalogLoader.Load(Json()).Maneuvers)
                Assert.That(settings, Does.Contain("Assets/Scenes/" + entry.SceneName + ".unity"), entry.SceneName);
        }

        [Test]
        public void UnknownManeuver_Throws()
        {
            var catalog = ManeuverCatalogLoader.Load(Json());

            Assert.Throws<DataException>(() => catalog.Find("yok"));
        }

        [Test]
        public void DuplicateId_Throws()
        {
            var root = Parsed();
            root["maneuvers"][1]["id"] = "parallel-park";

            Assert.Throws<DataException>(() => ManeuverCatalogLoader.Load(root.ToString()));
        }

        [Test]
        public void MissingScene_Throws()
        {
            var root = Parsed();
            ((JObject)root["maneuvers"][0]).Remove("scene");

            Assert.Throws<DataException>(() => ManeuverCatalogLoader.Load(root.ToString()));
        }

        [Test]
        public void MissingCountryId_Throws()
        {
            var root = Parsed();
            root.Remove("id");

            Assert.Throws<DataException>(() => ManeuverCatalogLoader.Load(root.ToString()));
        }

        [Test]
        public void EmptyList_Throws()
        {
            var root = Parsed();
            root["maneuvers"] = new JArray();

            Assert.Throws<DataException>(() => ManeuverCatalogLoader.Load(root.ToString()));
        }
    }
}
