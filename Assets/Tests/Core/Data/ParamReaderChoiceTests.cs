using Ehliyet.Core.Data;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.Data
{
    public class ParamReaderChoiceTests
    {
        private static readonly string[] Sides = { "left", "right" };

        private static JObject Leaf(string value) => JObject.Parse(
            "{\"x\":{\"value\":" + value + ",\"unit\":\"side\",\"source\":\"s\",\"status\":\"tahmin\"}}");

        [Test]
        public void ReadsAChoice_AndRecordsItsSource()
        {
            var reader = new ParamReader();

            var value = reader.ReadChoice(Leaf("\"right\""), "x", Sides);

            Assert.That(value, Is.EqualTo("right"));
            Assert.That(reader.Params.Count, Is.EqualTo(1));
            Assert.That(reader.Params[0].Status, Is.EqualTo(ParamStatus.Tahmin));
        }

        [TestCase("\"up\"")]
        [TestCase("1")]
        [TestCase("null")]
        public void UnknownChoice_Throws(string value)
        {
            Assert.Throws<DataException>(() => new ParamReader().ReadChoice(Leaf(value), "x", Sides));
        }

        [Test]
        public void ReadsAChoiceList()
        {
            var values = new ParamReader().ReadChoiceList(Leaf("[\"left\",\"right\"]"), "x", Sides);

            Assert.That(values, Is.EqualTo(new[] { "left", "right" }));
        }

        [TestCase("[]")]
        [TestCase("[\"left\",\"left\"]")]
        [TestCase("[\"left\",\"up\"]")]
        [TestCase("\"left\"")]
        public void BadChoiceList_Throws(string value)
        {
            Assert.Throws<DataException>(() => new ParamReader().ReadChoiceList(Leaf(value), "x", Sides));
        }

        [Test]
        public void ChoiceWithoutSource_Throws()
        {
            var json = JObject.Parse("{\"x\":{\"value\":\"left\",\"unit\":\"side\",\"status\":\"tahmin\"}}");

            Assert.Throws<DataException>(() => new ParamReader().ReadChoice(json, "x", Sides));
        }
    }
}
