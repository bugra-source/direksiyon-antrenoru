using Ehliyet.Core.Audio;
using Ehliyet.Core.Vehicles;
using Ehliyet.Game.Simulation;
using UnityEngine;

namespace Ehliyet.Game.Audio
{
    /// <summary>
    /// Motor sesini çalar: döngüyü ve tek seferlik sesleri (marş, kavrama, stop) açılışta Core'da üretir,
    /// perde ve düzeyi her karede <see cref="EngineSoundModel"/>'den alır. Simülasyonu yalnız okur.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public sealed class EngineAudio : MonoBehaviour
    {
        [SerializeField] private SimulationRunner runner;
        [SerializeField] private TextAsset soundJson;
        [Tooltip("Marş sesinin uzunluğu; yokuş verisindeki marş süresiyle aynı tutulur.")]
        [SerializeField] private float starterSoundTime = 0.8f;

        private AudioSource _source;
        private EngineSoundModel _model;
        private AudioSource _effects;
        private AudioClip _starter;
        private AudioClip _bite;
        private AudioClip _stall;
        private bool _wasCranking;

        private void Start()
        {
            var def = EngineSoundLoader.Load(soundJson.text, soundJson.name);
            _model = new EngineSoundModel(def);

            var sampleRate = AudioSettings.outputSampleRate;
            var clip = Clip("EngineLoop", EngineLoopSynth.Generate(def, sampleRate), sampleRate);
            _starter = Clip("Starter", EngineEventSynth.Starter(def, sampleRate, starterSoundTime), sampleRate);
            _bite = Clip("Bite", EngineEventSynth.Bite(def, sampleRate), sampleRate);
            _stall = Clip("Stall", EngineEventSynth.Stall(def, sampleRate), sampleRate);

            // Tek seferlik sesler ayrı kaynakta: döngünün perde ve düzeyinden etkilenmez.
            _effects = gameObject.AddComponent<AudioSource>();
            _effects.playOnAwake = false;
            _effects.spatialBlend = 0f;

            _source = GetComponent<AudioSource>();
            _source.clip = clip;
            _source.loop = true;
            _source.spatialBlend = 0f;
            _source.volume = 0f;
            _source.Play();

            runner.WasReset += HandleReset;
            runner.VehicleEventsRaised += HandleEvents;
        }

        private void OnDestroy()
        {
            if (runner == null || _model == null) return;
            runner.WasReset -= HandleReset;
            runner.VehicleEventsRaised -= HandleEvents;
        }

        private static AudioClip Clip(string clipName, float[] samples, int sampleRate)
        {
            var clip = AudioClip.Create(clipName, samples.Length, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private void HandleReset()
        {
            _model.Reset();
            _effects.Stop();
            _wasCranking = false;
        }

        private void HandleEvents(VehicleEvents events)
        {
            if ((events & VehicleEvents.Stalled) != 0) _effects.PlayOneShot(_stall);
        }

        private void LateUpdate()
        {
            var state = runner.Car.State;
            _model.Step(Time.deltaTime, state.EngineSpeed, state.EngineRunning, state.ClutchEngagement, state.Speed);
            _source.pitch = _model.Pitch;
            _source.volume = _model.Volume;

            if (_model.BiteStarted) _effects.PlayOneShot(_bite);

            var cranking = runner.IsCranking;
            if (cranking && !_wasCranking) _effects.PlayOneShot(_starter);
            _wasCranking = cranking;
        }
    }
}
