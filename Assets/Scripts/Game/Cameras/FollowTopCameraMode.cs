using Ehliyet.Game.Common;
using Ehliyet.Game.Settings;
using UnityEngine;

namespace Ehliyet.Game.Cameras
{
    /// <summary>
    /// Hoca görünümü, uzun düz yol: üstten ortografik kamera aracı izler (ani fren). Ekranın sağı Core +x;
    /// araç ekranın solunda durur ki ilerisi görünsün.
    /// </summary>
    public sealed class FollowTopCameraMode : ICameraMode
    {
        private readonly CameraSettings _settings;

        private Camera _camera;
        private int _mask;

        public FollowTopCameraMode(CameraSettings settings) => _settings = settings;

        public void Enter(CameraRig rig)
        {
            var camera = rig.Camera;
            _camera = camera;
            _mask = camera.cullingMask;
            camera.cullingMask = _mask & ~(1 << CameraLayers.CabinInterior);
            camera.orthographic = true;
            camera.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        }

        public void Exit()
        {
            if (_camera != null) _camera.cullingMask = _mask;
        }

        public void LateTick(in CameraContext context)
        {
            var size = _settings.followHalfHeight;
            context.Camera.orthographicSize = size;

            // Araç, ekranın solundan belli oranda içeride; ilerisi görünür.
            var halfWidth = size * context.Camera.aspect;
            var center = context.VehiclePose.RearAxle;
            center.X += halfWidth * _settings.followLookAhead;
            center.Y = 0f;
            context.Camera.transform.position = CoreToUnity.Position(center, _settings.topDownHeight);
        }
    }
}
