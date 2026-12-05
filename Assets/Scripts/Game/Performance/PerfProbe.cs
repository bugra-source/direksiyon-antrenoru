using System.Globalization;
using Ehliyet.Core.Assist;
using Ehliyet.Game.Cameras;
using Ehliyet.Game.Settings;
using Ehliyet.Game.Simulation;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Ehliyet.Game.Performance
{
    /// <summary>
    /// Telefon ölçümü (yalnız <see cref="PerformanceSettings.perfLoop"/> açıkken): hoca gösterimini
    /// arka arkaya oynatır ve aralıklarla logcat'e "PERF" satırı yazar. Ekran kapanmaz.
    /// </summary>
    public sealed class PerfProbe : MonoBehaviour
    {
        [SerializeField] private SimulationRunner runner;
        [SerializeField] private PerformanceSettings performance;
        [SerializeField] private ViewController view;
        [SerializeField] private MirrorRenderer mirrors;
        [Tooltip("Tekrar tekrar oynatılacak girdi kaydı.")]
        [SerializeField] private TextAsset demoJson;

        private readonly FrameStats _stats = new FrameStats();
        private InputRecording _demo;
        private float _pause;
        private float _elapsed;
        private float _reportLeft;
        private int _mirrorRenders;

        private void Start()
        {
            if (!performance.perfLoop)
            {
                enabled = false;
                return;
            }
            _demo = InputRecording.FromJson(demoJson.text, demoJson.name);
            _pause = performance.perfLoopPause;
            _reportLeft = performance.perfReportSeconds;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;

            var urp = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            Debug.Log("PERF start device=" + SystemInfo.deviceModel + " gpu=" + SystemInfo.graphicsDeviceName +
                      " screen=" + Screen.width + "x" + Screen.height +
                      " renderScale=" + (urp != null ? urp.renderScale.ToString(CultureInfo.InvariantCulture) : "-") +
                      " targetFps=" + performance.targetFrameRate);
        }

        private void Update()
        {
            Loop(Time.deltaTime);
            Measure(Time.unscaledDeltaTime);
        }

        private void Loop(float delta)
        {
            if (runner.IsReplaying) return;
            _pause -= delta;
            if (_pause > 0f) return;
            _pause = performance.perfLoopPause;
            runner.StartReplay(_demo);
        }

        private void Measure(float delta)
        {
            _elapsed += delta;
            _stats.Add(delta);
            _reportLeft -= delta;
            if (_reportLeft > 0f) return;
            _reportLeft += performance.perfReportSeconds;

            var renders = mirrors.RenderCount - _mirrorRenders;
            _mirrorRenders = mirrors.RenderCount;
            Debug.Log(string.Format(CultureInfo.InvariantCulture,
                "PERF t={0:F0} avg={1:F1} worst1s={2:F1} p99ms={3:F1} view={4} mirrors={5} mirrorHz={6:F1}",
                _elapsed, _stats.AverageFps, _stats.WorstSecondFps, _stats.Percentile99Ms,
                view != null && view.IsCabin ? "cabin" : "top", mirrors.ActiveNames,
                renders / performance.perfReportSeconds));
            _stats.Reset();
        }
    }
}
