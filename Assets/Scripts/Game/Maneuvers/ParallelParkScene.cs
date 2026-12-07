using System.Collections.Generic;
using Ehliyet.Core.Assist;
using Ehliyet.Core.Exam;
using Ehliyet.Core.Geometry;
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
        public ParallelParkSession Session { get; private set; }

        private readonly ObservationLog _observations = new ObservationLog();
        private BodyDefinition _body;
        private OrientedRect _footprint;

        public override TransmissionType AssistTransmission => TransmissionType.Automatic;
        public override float ContactFrameHeight => Park.CurbHeight;
        public override bool ShowTyreMarks => true;
        public override bool IsAttemptEnded => Session.Phase == ParkPhase.Done;
        public override bool IsAttemptComplete => Session.Phase == ParkPhase.Done;

        protected override ManeuverDefinition LoadDefinition(string json, string label) =>
            ParallelParkLoader.Load(json, label);

        public override IReadOnlyList<Obstacle> Build(BodyDefinition body)
        {
            Layout = ParallelParkLayout.Build(Park, body);
            StartPose = Layout.StartPose;
            ViewMin = Layout.ViewMin;
            ViewMax = Layout.ViewMax;
            _body = body;
            Session = new ParallelParkSession(Park, Layout, ExamRules.ParallelPark, _observations);
            return Layout.CreateObstacles();
        }

        public override void OnReset()
        {
            _observations.Clear();
            Session.Reset();
            _footprint = VehicleGeometry.Footprint(_body, StartPose);
        }

        public override void OnStep(float dt, in VehicleState state, in DriverInputs inputs)
        {
            _footprint = VehicleGeometry.Footprint(_body, state.Pose);
            Session.Step(_footprint, state.Speed, state.SignedDistance);
        }

        public override void OnContacts(IReadOnlyList<Obstacle> began)
        {
            foreach (var obstacle in began)
                Session.OnContact(obstacle.Kind);
        }

        /// <summary>"Bitirdim" düğmesi.</summary>
        public void Finish()
        {
            Session.Finish(_footprint);
            SyncLedger();
        }

        protected override IReadOnlyList<string> ErrorLog => Session.Log;

        public override IDriveAssist CreateAssist() => new CreepDriveAssist(Park.CreepAssist);

        public override ICameraMode CreateCameraMode(CameraSettings settings) => new TopDownCameraMode(settings);

        public override ICameraMode CreateCabinMode(CameraSettings settings, CabinDefinition cabin) =>
            new CabinCameraMode(settings, cabin);
    }
}
