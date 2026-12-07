using System;
using System.IO;
using System.Linq;
using Ehliyet.Core.Audio;
using Ehliyet.Core.Data;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.Audio
{
    public class ClickSoundTests
    {
        private static string Json() => File.ReadAllText("Assets/Data/Audio/signal-sound.json");

        [Test]
        public void RendersTheConfiguredLength_WithinThePeak()
        {
            var def = ClickSound.Load(Json());

            var samples = ClickSound.Render(def);

            Assert.That(samples.Length, Is.EqualTo((int)Math.Round(def.Duration * def.SampleRate)));
            Assert.That(samples.Max(s => Math.Abs(s)), Is.LessThanOrEqualTo(def.Peak));
            Assert.That(samples.Max(s => Math.Abs(s)), Is.GreaterThan(def.Peak * 0.5f));
        }

        [Test]
        public void FadesOut()
        {
            var samples = ClickSound.Render(ClickSound.Load(Json()));
            var quarter = samples.Length / 4;

            var start = samples.Take(quarter).Max(s => Math.Abs(s));
            var end = samples.Skip(samples.Length - quarter).Max(s => Math.Abs(s));

            Assert.That(end, Is.LessThan(start * 0.1f));
        }

        [TestCase("\"value\": 1600", "\"value\": 20000")]
        [TestCase("\"value\": 0.04", "\"value\": 0")]
        [TestCase("\"value\": 0.5", "\"value\": 2")]
        public void BadValue_Throws(string from, string to)
        {
            Assert.Throws<DataException>(() => ClickSound.Load(Json().Replace(from, to)));
        }
    }
}
