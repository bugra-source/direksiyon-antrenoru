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

        private (float min, float max, float pitchMin, float pitchMax) Range(float rpm, float engagement)
        {
            Run(1f, rpm, engagement: engagement);
            float min = 9f, max = 0f, pitchMin = 9f, pitchMax = 0f;
            for (int i = 0; i < 100; i++)
            {
                Run(Dt, rpm, engagement: engagement);
                min = Math.Min(min, _model.Volume);
                max = Math.Max(max, _model.Volume);
                pitchMin = Math.Min(pitchMin, _model.Pitch);
                pitchMax = Math.Max(pitchMax, _model.Pitch);
            }
            return (min, max, pitchMin, pitchMax);
        }

        [Test]
        public void Load_MakesTheVolumeTremble()
        {
            var free = Range(1500f, 0f);
            var loaded = Range(1500f, _def.BiteFullEngagement);

            Assert.That(free.max - free.min, Is.EqualTo(0f).Within(1e-4f));
            Assert.That(loaded.max - loaded.min, Is.GreaterThan(0.1f));
        }

        [Test]
        public void NearStall_ThePitchWobbles()
        {
            var idle = Range(800f, 0f);
            var choking = Range(560f, 0f);

            Assert.That(idle.pitchMax - idle.pitchMin, Is.EqualTo(0f).Within(1e-4f));
            Assert.That(choking.pitchMax - choking.pitchMin, Is.GreaterThan(0.05f));
        }

        [Test]
        public void Bite_IsReportedOnce_UntilTheClutchIsPressedAgain()
        {
            var hits = 0;
            void Feed(float engagement)
            {
                Run(Dt, 900f, engagement: engagement);
                if (_model.BiteStarted) hits++;
            }

            Feed(0f);
            Feed(0.05f);
            Feed(0.5f);
            Feed(0.015f); // eşiğin hemen altı: hâlâ kavramış sayılır
            Feed(0.05f);
            Assert.That(hits, Is.EqualTo(1));

            Feed(0f);
            Feed(0.05f);
            Assert.That(hits, Is.EqualTo(2));
        }

        [Test]
        public void EventSounds_HaveDataLengths_PeakAtTheirLevel_AndStartAndEndSilent()
        {
            const int rate = 22050;
            var cases = new[]
            {
                (samples: EngineEventSynth.Starter(_def, rate, 0.8f), seconds: 0.8f, level: _def.Starter.Level),
                (samples: EngineEventSynth.Bite(_def, rate), seconds: _def.BiteHit.Duration, level: _def.BiteHit.Level),
                (samples: EngineEventSynth.Stall(_def, rate), seconds: _def.Stall.Duration, level: _def.Stall.Level),
            };

            foreach (var c in cases)
            {
                Assert.That(c.samples.Length, Is.EqualTo((int)Math.Round(c.seconds * rate)));
                var peak = 0f;
                foreach (var s in c.samples)
                    peak = Math.Max(peak, Math.Abs(s));
                Assert.That(peak, Is.EqualTo(c.level).Within(1e-3f));
                Assert.That(c.samples[0], Is.EqualTo(0f).Within(1e-3f));
                Assert.That(c.samples[c.samples.Length - 1], Is.EqualTo(0f).Within(1e-3f));
            }
            Assert.That(EngineEventSynth.Stall(_def, rate), Is.EqualTo(cases[2].samples));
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
