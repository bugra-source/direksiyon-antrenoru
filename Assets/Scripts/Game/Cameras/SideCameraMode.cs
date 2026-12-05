using Ehliyet.Game.Settings;
using UnityEngine;

namespace Ehliyet.Game.Cameras
{
    /// <summary>
    /// Yandan ortografik görünüm (yokuş): ekranın sağı Core +x, yukarısı yükseklik. Kamera sabittir ki
    /// geri kaçırma durağan sahneye göre görülsün.
    /// </summary>
    public sealed class SideCameraMode : ICameraMode
    {
        private readonly CameraSettings _settings;

        public SideCameraMode(CameraSettings settings) => _settings = settings;

        public void Enter(CameraRig rig)
        {
            var camera = rig.Camera;
            camera.orthographic = true;
            camera.transform.rotation = Quaternion.identity; // +z yönüne bakar
        }

        public void Exit()
        {
        }

        public void LateTick(in CameraContext context)
        {
            var minX = context.ViewMin.X - _settings.sideMargin;
            var maxX = context.ViewMax.X + _settings.sideMargin;

            // Kaydırıcıların kapladığı yan şeritler dışında kalan alana sığdır.
            var left = _settings.sideLeftInset;
            var right = _settings.sideRightInset;
            var halfWidth = (maxX - minX) * 0.5f / (1f - left - right);
            var size = Mathf.Max(_settings.sideMinHalfHeight, halfWidth / context.Camera.aspect);
            context.Camera.orthographicSize = size;

            var centerX = (minX + maxX) * 0.5f + (right - left) * size * context.Camera.aspect;
            // Başlangıçtaki yol yüzeyi (y = 0) ekranın altından istenen oranda yukarıda.
            var centerY = size * (1f - 2f * _settings.sideGroundFraction) +
                          context.BodyPitch * _settings.sideShakePerRadian;
            context.Camera.transform.position = new Vector3(centerX, centerY, -_settings.sideDistance);
        }
    }
}
