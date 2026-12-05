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

        public void SetMode(ICameraMode mode)
        {
            _mode?.Exit();
            _mode = mode;
            _mode?.Enter(this);
        }

        // Şimdilik tek mod; kabin ve aynalar Gün 5'te.
        private void Start() => SetMode(new TopDownCameraMode(settings));

        private void OnDestroy() => SetMode(null);

        private void LateUpdate()
        {
            if (_mode == null) return;
            var context = new CameraContext(targetCamera, runner.Layout, runner.Vehicle.Body, runner.RenderPose);
            _mode.LateTick(context);
        }
    }
}
