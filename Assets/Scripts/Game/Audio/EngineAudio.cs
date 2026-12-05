using Ehliyet.Core.Audio;
using Ehliyet.Game.Simulation;
using UnityEngine;

namespace Ehliyet.Game.Audio
{
    /// <summary>
    /// Motor sesini çalar: döngüyü açılışta Core'da üretir, perde ve düzeyi her karede
    /// <see cref="EngineSoundModel"/>'den alır. Simülasyonu yalnız okur.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public sealed class EngineAudio : MonoBehaviour
    {
        [SerializeField] private SimulationRunner runner;
        [SerializeField] private TextAsset soundJson;

        private AudioSource _source;
        private EngineSoundModel _model;

        private void Start()
        {
            var def = EngineSoundLoader.Load(soundJson.text, soundJson.name);
            _model = new EngineSoundModel(def);

            var sampleRate = AudioSettings.outputSampleRate;
            var samples = EngineLoopSynth.Generate(def, sampleRate);
            var clip = AudioClip.Create("EngineLoop", samples.Length, 1, sampleRate, false);
            clip.SetData(samples, 0);

            _source = GetComponent<AudioSource>();
            _source.clip = clip;
            _source.loop = true;
            _source.spatialBlend = 0f;
            _source.volume = 0f;
            _source.Play();

            runner.WasReset += _model.Reset;
        }

        private void OnDestroy()
        {
            if (runner != null && _model != null) runner.WasReset -= _model.Reset;
        }

        private void LateUpdate()
        {
            var state = runner.Car.State;
            _model.Step(Time.deltaTime, state.EngineSpeed, state.EngineRunning, state.ClutchEngagement, state.Speed);
            _source.pitch = _model.Pitch;
            _source.volume = _model.Volume;
        }
    }
}
