using Ehliyet.Core.Vehicles;
using Ehliyet.Game.Common;
using Ehliyet.Game.Settings;
using UnityEngine;

namespace Ehliyet.Game.Cameras
{
    /// <summary>Sürücü gözünden perspektif görünüm; göz noktası taşıt verisinden.</summary>
    public sealed class CabinCameraMode : ICameraMode
    {
        private readonly CameraSettings _settings;
        private readonly CabinDefinition _cabin;

        private Camera _camera;
        private int _mask;
        private float _near;
        private float _far;
        private Color _background;

        /// <summary>Başın yatay dönüşü (derece; sol negatif). Omuza bakmayı <see cref="ShoulderLook"/> sürer.</summary>
        public float HeadYaw { get; set; }

        public CabinCameraMode(CameraSettings settings, CabinDefinition cabin)
        {
            _settings = settings;
            _cabin = cabin;
        }

        public void Enter(CameraRig rig)
        {
            _camera = rig.Camera;
            _mask = _camera.cullingMask;
            _near = _camera.nearClipPlane;
            _far = _camera.farClipPlane;
            _background = _camera.backgroundColor;

            _camera.orthographic = false;
            _camera.cullingMask = _mask & ~(1 << CameraLayers.OwnCarExterior);
            _camera.nearClipPlane = _settings.cabinNearClip;
            _camera.farClipPlane = _settings.cabinFarClip;
            _camera.backgroundColor = _settings.cabinSkyColor;
        }

        public void Exit()
        {
            if (_camera == null) return;
            _camera.cullingMask = _mask;
            _camera.nearClipPlane = _near;
            _camera.farClipPlane = _far;
            _camera.backgroundColor = _background;
        }

        public void LateTick(in CameraContext context)
        {
            // Yatay görüş açısı sabit kalsın (ekran oranı değişse de yanlar aynı görünür).
            var half = Mathf.Tan(_settings.cabinHorizontalFov * 0.5f * Mathf.Deg2Rad) / context.Camera.aspect;
            context.Camera.fieldOfView = 2f * Mathf.Atan(half) * Mathf.Rad2Deg;
            context.Camera.transform.SetPositionAndRotation(
                context.Frame.ToWorld(BodyFrame.Local(_cabin.Eye)),
                context.Frame.Rotation * Quaternion.Euler(_settings.cabinLookDown, HeadYaw, 0f));
        }
    }
}
