using System.IO;
using Ehliyet.Core.Data;
using Ehliyet.Core.Localization;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.Localization
{
    public class JsonLocalizerTests
    {
        private const string Json = @"{ ""culture"": ""tr-TR"", ""strings"": { ""a"": ""Merhaba"", ""n"": ""{0:0.0} m"" } }";

        [Test]
        public void Get_FoundAndMissing()
        {
            var l = JsonLocalizer.Load(Json);
            Assert.That(l.Get("a"), Is.EqualTo("Merhaba"));
            Assert.That(l.Get("yok"), Is.EqualTo("[yok]"));
            Assert.That(l.Format("yok", 1), Is.EqualTo("[yok]"));
        }

        [Test]
        public void Format_UsesFileCulture()
        {
            var l = JsonLocalizer.Load(Json);
            Assert.That(l.Format("n", 2.5f), Is.EqualTo("2,5 m"), "Türkçe ondalık ayracı virgül");
        }

        [TestCase(@"{ ""strings"": {} }")]
        [TestCase(@"{ ""culture"": ""tr-TR"" }")]
        [TestCase(@"{ ""culture"": ""tr-TR"", ""strings"": { ""a"": 1 } }")]
        public void InvalidFile_Throws(string json)
        {
            Assert.Throws<DataException>(() => JsonLocalizer.Load(json));
        }

        [Test]
        public void TurkishFile_Loads_AndContainsHudKeys()
        {
            var l = JsonLocalizer.Load(File.ReadAllText("Assets/Data/Localization/tr.json"));
            foreach (var key in new[]
                     {
                         "maneuver.parallel_park.name", "control.throttle", "control.clutch", "gear.reverse",
                         "hud.speed", "hud.fps", "contact.cone", "contact.curb",
                     })
                Assert.That(l.Get(key), Does.Not.StartWith("["), key);
            Assert.That(l.Format("hud.speed", 12.6f), Is.EqualTo("13 km/sa"));
        }
    }
}
