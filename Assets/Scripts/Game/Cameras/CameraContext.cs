using Ehliyet.Core.Maneuvers;
using Ehliyet.Core.Vehicles;
using UnityEngine;

namespace Ehliyet.Game.Cameras
{
    /// <summary>Kamera modunun her karede okuduğu bilgiler. Modlar simülasyonu değiştiremez.</summary>
    public readonly struct CameraContext
    {
        public readonly Camera Camera;
        public readonly ParallelParkLayout Layout;
        public readonly BodyDefinition Body;
        /// <summary>Aracın çizim için ara değerlenmiş konumu.</summary>
        public readonly VehiclePose VehiclePose;

        public CameraContext(Camera camera, ParallelParkLayout layout, BodyDefinition body, VehiclePose vehiclePose)
        {
            Camera = camera;
            Layout = layout;
            Body = body;
            VehiclePose = vehiclePose;
        }
    }
}
