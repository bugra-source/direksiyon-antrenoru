using System.Collections.Generic;
using Ehliyet.Core.Assist;
using Ehliyet.Core.Maneuvers;
using Ehliyet.Core.Vehicles;
using Ehliyet.Core.World;
using Ehliyet.Game.Cameras;
using Ehliyet.Game.Settings;

namespace Ehliyet.Game.Maneuvers
{
    /// <summary>Paralel park: veriden alan/duba/kaldırım yerleşimi, sürünme yardımcısı, üstten kamera.</summary>
    public sealed class ParallelParkScene : ManeuverScene
    {
        public ParallelParkDefinition Park => (ParallelParkDefinition)Definition;
        public ParallelParkLayout Layout { get; private set; }

        public override TransmissionType AssistTransmission => TransmissionType.Automatic;
        public override float ContactFrameHeight => Park.CurbHeight;

        protected override ManeuverDefinition LoadDefinition(string json, string label) =>
            ParallelParkLoader.Load(json, label);

        public override IReadOnlyList<Obstacle> Build(BodyDefinition body)
        {
            Layout = ParallelParkLayout.Build(Park, body);
            StartPose = Layout.StartPose;
            ViewMin = Layout.ViewMin;
            ViewMax = Layout.ViewMax;
            return Layout.CreateObstacles();
        }

        public override IDriveAssist CreateAssist() => new CreepDriveAssist(Park.CreepAssist);

        public override ICameraMode CreateCameraMode(CameraSettings settings) => new TopDownCameraMode(settings);
    }
}
