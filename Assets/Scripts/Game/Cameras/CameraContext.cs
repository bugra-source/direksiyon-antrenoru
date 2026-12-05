using Ehliyet.Core.Vehicles;
using UnityEngine;

namespace Ehliyet.Game.Cameras
{
    /// <summary>Kamera modunun her karede okuduğu bilgiler. Modlar simülasyonu değiştiremez.</summary>
    public readonly struct CameraContext
    {
        public readonly Camera Camera;
        /// <summary>Manevra alanının sınırları (Core düzlemi).</summary>
        public readonly System.Numerics.Vector2 ViewMin;
        public readonly System.Numerics.Vector2 ViewMax;
        public readonly BodyDefinition Body;
        /// <summary>Aracın çizim için ara değerlenmiş konumu.</summary>
        public readonly VehiclePose VehiclePose;

        public CameraContext(Camera camera, System.Numerics.Vector2 viewMin, System.Numerics.Vector2 viewMax,
            BodyDefinition body, VehiclePose vehiclePose)
        {
            Camera = camera;
            ViewMin = viewMin;
            ViewMax = viewMax;
            Body = body;
            VehiclePose = vehiclePose;
        }
    }
}
