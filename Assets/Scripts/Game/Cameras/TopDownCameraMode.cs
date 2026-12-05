using Ehliyet.Game.Common;
using Ehliyet.Game.Settings;
using UnityEngine;

namespace Ehliyet.Game.Cameras
{
    /// <summary>
    /// Hoca görünümü: üstten ortografik kamera. Manevra alanını ekran oranına sığdırır.
    /// Ekranın üstü Core +y (Unity +z), sağı +x.
    /// </summary>
    public sealed class TopDownCameraMode : ICameraMode
    {
        private readonly CameraSettings _settings;

        private Camera _camera;
        private int _mask;

        public TopDownCameraMode(CameraSettings settings) => _settings = settings;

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
            // Her karede hesaplanır: ekran oranı değişebilir (telefonu döndürme, Game penceresi).
            var min = context.ViewMin;
            var max = context.ViewMax;
            var halfWidth = (max.X - min.X) * 0.5f + _settings.topDownMargin;
            var halfHeight = (max.Y - min.Y) * 0.5f + _settings.topDownMargin;

            // orthographicSize ekranın dikey yarı boyudur. İçerik, üstte ve altta kontrollere
            // ayrılan şeritlerin arasına sığmalı; dar ekranda genişlik belirleyici olur.
            var top = _settings.topDownTopInset;
            var bottom = _settings.topDownBottomInset;
            var size = Mathf.Max(halfHeight / (1f - top - bottom), halfWidth / context.Camera.aspect);
            context.Camera.orthographicSize = size;

            // İçeriğin merkezi boş şeridin ortasına gelsin.
            var center = (min + max) * 0.5f;
            center.Y += size * (top - bottom);
            context.Camera.transform.position = CoreToUnity.Position(center, _settings.topDownHeight);
        }
    }
}
