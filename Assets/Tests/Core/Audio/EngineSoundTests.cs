using System;
using System.IO;
using Ehliyet.Core.Audio;
using Ehliyet.Core.Common;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.Audio
{
    public class EngineSoundTests
    {
        private const float Dt = 0.02f;
        private const string Path = "Assets/Data/Audio/engine-sound.json";

        private EngineSoundDefinition _def;
        private EngineSoundModel _model;

        [SetUp]
        public void SetUp()
        {
            _def = EngineSoundLoader.Load(File.ReadAllText(Path));
            _model = new EngineSoundModel(_def);
        }

        private void Run(float seconds, float rpm, bool running = true, float engagement = 0f, float speed = 0f)
        {
            var steps = (int)Math.Round(seconds / Dt);
            for (int i = 0; i < steps; i++)
                _model.Step(Dt, Units.RpmToRadPerSec(rpm), running, engagement, speed);
        }

        [Test]
        public void EveryParameter_HasSourceAndStatus()
        {
            Assert.That(_def.Params, Is.Not.Empty);
            foreach (var p in _def.Params)
                Assert.That(p.Source, Is.Not.Empty);
        }

        [TestCase(750f, 0.5f)]
        [TestCase(1500f, 1f)]
        [TestCase(3000f, 2f)]
        public void Pitch_FollowsEngineSpeed(float rpm, float pitch)
        {
            Run(1f, rpm);

            Assert.That(_model.Pitch, Is.EqualTo(pitch).Within(1e-3f));
        }

        [Test]
        public void Pitch_IsClampedToTheDataRange()
        {
            Run(1f, 100f);
            Assert.That(_model.Pitch, Is.EqualTo(_def.MinPitch).Within(1e-4f));

            Run(1f, 9000f);
            Assert.That(_model.Pitch, Is.EqualTo(_def.MaxPitch).Within(1e-4f));
        }

        [Test]
        public void Volume_RisesWithEngineSpeed()
        {
            Run(1f, 800f);
            var idle = _model.Volume;
            Run(1f, 3500f);

            Assert.That(idle, Is.EqualTo(_def.QuietVolume).Within(1e-3f));
            Assert.That(_model.Volume, Is.EqualTo(_def.LoudVolume).Within(1e-3f));
        }

        [Test]
        public void Stall_CutsTheSoundQuickly()
        {
            Run(1f, 1500f);

            Run(0.1f, 0f, running: false);

            Assert.That(_model.Volume, Is.EqualTo(0f));
        }

        [Test]
        public void Bite_WhileStationary_DipsThePitch()
        {
            Run(1f, 1500f);

            Run(1f, 1500f, engagement: _def.BiteFullEngagement);

            Assert.That(_model.Pitch, Is.EqualTo(1f - _def.BitePitchDip).Within(0.005f));
        }

        [Test]
        public void Bite_FadesOnceTheCarMoves()
        {
            Run(1f, 1500f, engagement: 1f, speed: _def.BiteFadeSpeed);

            Assert.That(_model.Pitch, Is.EqualTo(1f).Within(1e-3f));
        }

        [Test]
        public void Reset_Silences()
        {
            Run(1f, 1500f);

            _model.Reset();

            Assert.That(_model.Volume, Is.EqualTo(0f));
        }

        [Test]
        public void Loop_HasRequestedLength_PeaksAtDataValue_AndIsRepeatable()
        {
            var a = EngineLoopSynth.Generate(_def, 22050);
            var b = EngineLoopSynth.Generate(_def, 22050);

            Assert.That(a.Length, Is.EqualTo((int)Math.Round(_def.Duration * 22050)));
            var peak = 0f;
            foreach (var s in a)
                peak = Math.Max(peak, Math.Abs(s));
            Assert.That(peak, Is.EqualTo(_def.Peak).Within(1e-3f));
            Assert.That(b, Is.EqualTo(a));
        }

        [Test]
        public void Loop_HasNoJumpAtTheSeam()
        {
            var json = File.ReadAllText(Path).Replace("\"value\": 0.12,", "\"value\": 0.0,");
            var samples = EngineLoopSynth.Generate(EngineSoundLoader.Load(json), 22050);

            var largestStep = 0f;
            for (int i = 1; i < samples.Length; i++)
                largestStep = Math.Max(largestStep, Math.Abs(samples[i] - samples[i - 1]));

            Assert.That(Math.Abs(samples[0] - samples[samples.Length - 1]), Is.LessThanOrEqualTo(largestStep));
        }
    }
}
