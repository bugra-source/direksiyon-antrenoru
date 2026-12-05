using Ehliyet.Core.Common;
using Ehliyet.Core.Data;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.Data
{
    public class ParamReaderTests
    {
        private const string Valid = @"{
            ""body"": {
                ""wheelbase"": { ""value"": 2.6, ""unit"": ""m"", ""source"": ""test"", ""status"": ""tahmin"" },
                ""steer"": { ""value"": 30, ""unit"": ""deg"", ""source"": ""test"", ""status"": ""dogrulandi"" },
                ""speed"": { ""value"": 36, ""unit"": ""kmh"", ""source"": ""test"", ""status"": ""eski_metin"" },
                ""ratios"": { ""value"": [3.5, 2], ""unit"": ""ratio"", ""source"": ""test"", ""status"": ""dogrulanamadi"" },
                ""curve"": { ""value"": [[1000, 100], [2000, 150]], ""unit"": [""rpm"", ""Nm""], ""source"": ""test"", ""status"": ""tahmin"" },
                ""id"": ""b-manual""
            }
        }";

        private static (ParamReader reader, Newtonsoft.Json.Linq.JObject body) Body(string json = Valid)
        {
            var reader = new ParamReader();
            var root = ParamReader.ParseRoot(json, "test.json");
            return (reader, reader.Section(root, "body"));
        }

        [Test]
        public void Read_ConvertsToSi()
        {
            var (r, body) = Body();
            Assert.That(r.Read(body, "wheelbase", Dimension.Length), Is.EqualTo(2.6f).Within(1e-6f));
            Assert.That(r.Read(body, "steer", Dimension.Angle), Is.EqualTo(Units.DegToRad(30f)).Within(1e-6f));
            Assert.That(r.Read(body, "speed", Dimension.Speed), Is.EqualTo(10f).Within(1e-5f));
        }

        [Test]
        public void ReadArray_And_Table()
        {
            var (r, body) = Body();
            Assert.That(r.ReadArray(body, "ratios", Dimension.Dimensionless), Is.EqualTo(new[] { 3.5f, 2f }));
            var curve = r.ReadTable(body, "curve", Dimension.AngularSpeed, Dimension.Torque);
            Assert.That(curve.Length, Is.EqualTo(2));
            Assert.That(curve[1].x, Is.EqualTo(Units.RpmToRadPerSec(2000f)).Within(1e-3f));
            Assert.That(curve[1].y, Is.EqualTo(150f));
        }

        [Test]
        public void Read_RecordsProvenance()
        {
            var (r, body) = Body();
            r.Read(body, "wheelbase", Dimension.Length, "body");
            r.Read(body, "steer", Dimension.Angle, "body");
            Assert.That(r.Params.Count, Is.EqualTo(2));
            Assert.That(r.Params[0].Path, Is.EqualTo("body.wheelbase"));
            Assert.That(r.Params[0].Status, Is.EqualTo(ParamStatus.Tahmin));
            Assert.That(r.Params[1].Status, Is.EqualTo(ParamStatus.Dogrulandi));
            Assert.That(r.Params[0].Source, Is.EqualTo("test"));
        }

        [Test]
        public void ReadString_Works()
        {
            var (r, body) = Body();
            Assert.That(r.ReadString(body, "id"), Is.EqualTo("b-manual"));
        }

        [Test]
        public void MissingParameter_Throws()
        {
            var (r, body) = Body();
            var e = Assert.Throws<DataException>(() => r.Read(body, "nope", Dimension.Length, "body"));
            StringAssert.Contains("body.nope", e.Message);
        }

        [Test]
        public void MissingSection_Throws()
        {
            var r = new ParamReader();
            var root = ParamReader.ParseRoot("{}", "t");
            Assert.Throws<DataException>(() => r.Section(root, "body"));
        }

        [Test]
        public void WrongDimension_Throws()
        {
            var (r, body) = Body();
            Assert.Throws<DataException>(() => r.Read(body, "steer", Dimension.Length));
        }

        [TestCase(@"{ ""body"": { ""p"": { ""value"": 1, ""unit"": ""furlong"", ""source"": ""s"", ""status"": ""tahmin"" } } }")]
        [TestCase(@"{ ""body"": { ""p"": { ""value"": 1, ""source"": ""s"", ""status"": ""tahmin"" } } }")]
        [TestCase(@"{ ""body"": { ""p"": { ""value"": 1, ""unit"": ""m"", ""status"": ""tahmin"" } } }")]
        [TestCase(@"{ ""body"": { ""p"": { ""value"": 1, ""unit"": ""m"", ""source"": "" "", ""status"": ""tahmin"" } } }")]
        [TestCase(@"{ ""body"": { ""p"": { ""value"": 1, ""unit"": ""m"", ""source"": ""s"" } } }")]
        [TestCase(@"{ ""body"": { ""p"": { ""value"": 1, ""unit"": ""m"", ""source"": ""s"", ""status"": ""verified"" } } }")]
        [TestCase(@"{ ""body"": { ""p"": { ""value"": ""1"", ""unit"": ""m"", ""source"": ""s"", ""status"": ""tahmin"" } } }")]
        public void InvalidLeaf_Throws(string json)
        {
            var (r, body) = Body(json);
            Assert.Throws<DataException>(() => r.Read(body, "p", Dimension.Length));
        }

        [Test]
        public void InvalidJson_Throws()
        {
            Assert.Throws<DataException>(() => ParamReader.ParseRoot("{ not json", "t"));
            Assert.Throws<DataException>(() => ParamReader.ParseRoot("", "t"));
        }

        [Test]
        public void StatusParser_AllValues()
        {
            Assert.That(ParamStatusParser.TryParse("dogrulandi", out var a) && a == ParamStatus.Dogrulandi);
            Assert.That(ParamStatusParser.TryParse("eski_metin", out var b) && b == ParamStatus.EskiMetin);
            Assert.That(ParamStatusParser.TryParse("dogrulanamadi", out var c) && c == ParamStatus.Dogrulanamadi);
            Assert.That(ParamStatusParser.TryParse("tahmin", out var d) && d == ParamStatus.Tahmin);
            Assert.That(ParamStatusParser.TryParse("Tahmin", out _), Is.False);
        }

        [Test]
        public void UnitTable_RpmAndPerRpm()
        {
            Assert.That(UnitTable.ToSi(800f, "rpm", Dimension.AngularSpeed, "p"),
                Is.EqualTo(Units.RpmToRadPerSec(800f)).Within(1e-4f));
            // 1 Nm/dev-dk = 60/(2π) Nm·s/rad
            Assert.That(UnitTable.ToSi(1f, "Nm_per_rpm", Dimension.TorquePerAngularSpeed, "p"),
                Is.EqualTo(60f / (2f * Units.Pi)).Within(1e-4f));
        }
    }
}
