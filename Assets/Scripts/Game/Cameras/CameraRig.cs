using Ehliyet.Game.Common;
using Ehliyet.Game.Settings;
using Ehliyet.Game.Simulation;
using UnityEngine;

namespace Ehliyet.Game.Cameras
{
    /// <summary>
    /// Etkin kamera modunu yürütür. Simülasyonu yalnız okur; sürüş kodu bu sınıfı bilmez.
    /// </summary>
    public sealed class CameraRig : MonoBehaviour
    {
        [SerializeField] private SimulationRunner runner;
        [SerializeField] private Camera targetCamera;
        [SerializeField] private CameraSettings settings;

        private ICameraMode _mode;

        public Camera Camera => targetCamera;
        public CameraSettings Settings => settings;

        public void SetMode(ICameraMode mode)
        {
            _mode?.Exit();
            _mode = mode;
            _mode?.Enter(this);
        }

        // Başlangıç modunu manevra sahnesi seçer; kabini olan sahnede ViewController değiştirir.
        private void Start() => SetMode(runner.Scene.CreateCameraMode(settings));

        private void OnDestroy() => SetMode(null);

        private void LateUpdate()
        {
            if (_mode == null) return;
            var context = new CameraContext(targetCamera, runner.Scene.ViewMin, runner.Scene.ViewMax,
                runner.Vehicle.Body, runner.RenderPose, runner.BodyPitch,
                BodyFrame.Create(runner.Scene, runner.RenderPose, runner.BodyPitch, runner.Vehicle.Body));
            _mode.LateTick(context);
        }
    }
}
