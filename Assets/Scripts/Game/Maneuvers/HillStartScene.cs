using System;
using System.Collections.Generic;
using Ehliyet.Core.Assist;
using Ehliyet.Core.Common;
using Ehliyet.Core.Exam;
using Ehliyet.Core.Maneuvers;
using Ehliyet.Core.Vehicles;
using Ehliyet.Core.World;
using Ehliyet.Game.Cameras;
using Ehliyet.Game.Common;
using Ehliyet.Game.Modes;
using Ehliyet.Game.Settings;
using UnityEngine;

namespace Ehliyet.Game.Maneuvers
{
    /// <summary>
    /// Yokuş kalkış: +x yönünde sabit eğimli düz yol, tek kaydırıcılı yardımcı, bekleme/sonuç takibi,
    /// yandan ve kabin kamerası. Direksiyon yok; araç manuel modeldir.
    /// </summary>
    public sealed class HillStartScene : ManeuverScene
    {
        public HillStartDefinition Hill => (HillStartDefinition)Definition;
        public HillStartRules Rules { get; private set; }
        public HillStartSession Session { get; private set; }
        /// <summary>Kolay şema yardımcısı; tam kontrolde null.</summary>
        public HillDriveAssist Assist { get; private set; }
        /// <summary>Başlangıçta ön ve arka tamponun x konumu (m).</summary>
        public float StartFrontBumper { get; private set; }
        public float StartRearBumper { get; private set; }

        public override bool IsAttemptEnded => Session.Phase == HillPhase.Passed || Session.Phase == HillPhase.Failed;
        public override bool IsAttemptComplete => Session.Phase == HillPhase.Passed;

        public override TransmissionType AssistTransmission => TransmissionType.Manual;
        public override string OutsideViewKey => "view.side";
        public override bool NeedsGlanceButtons => Session.Phase == HillPhase.Go && !Session.StartChecked;
        public override IRoadGrade Road => new ConstantGradeRoad(System.Numerics.Vector2.UnitX, Hill.Grade);

        protected override ManeuverDefinition LoadDefinition(string json, string label) =>
            HillStartLoader.Load(json, label);

        public override IReadOnlyList<Obstacle> Build(BodyDefinition body)
        {
            Rules = ExamRules.HillStart;
            // Sınav modu kuraldaki bekleme süresini (30 sn), diğerleri alıştırma süresini kullanır.
            var mode = ModeContext.Instance.Mode;
            Session = new HillStartSession(Hill, Rules, Observations,
                mode.UseExamWaitTime ? (float?)null : Hill.PracticeWaitTime, mode.SkipWaitFromStart);

            StartPose = new VehiclePose(System.Numerics.Vector2.Zero, 0f);
            StartRearBumper = -body.RearOverhang;
            StartFrontBumper = body.Length - body.RearOverhang;

            // Görülmesi gereken: geri kaçırma sınırından bitiş çizgisine kadar.
            var halfLane = Hill.LaneWidth * 0.5f;
            ViewMin = new System.Numerics.Vector2(StartRearBumper - Rules.MaxRollback, -halfLane);
            ViewMax = new System.Numerics.Vector2(StartFrontBumper + Hill.FinishDistance, halfLane);
            return Array.Empty<Obstacle>();
        }

        protected override IReadOnlyList<string> ErrorLog => Session.Log;

        public override IDriveAssist CreateAssist() => Assist = new HillDriveAssist(Hill.Controls);

        public override ICameraMode CreateCameraMode(CameraSettings settings) => new SideCameraMode(settings);

        public override ICameraMode CreateCabinMode(CameraSettings settings, CabinDefinition cabin) =>
            new CabinCameraMode(settings, cabin);

        public override void OnReset() => Session.Restart();

        // Gösterim deneme sayılmaz; sonuçlanmamış deneme de gösterime geçince sayılmaz.
        public override void BeginReplay()
        {
            if (Session.Phase != HillPhase.Passed && Session.Phase != HillPhase.Failed) Session.Discard();
        }

        public override void DiscardReplay() => Session.Discard();

        public override void OnStep(float dt, in VehicleState state, in DriverInputs inputs) =>
            Session.Step(dt, state, inputs.Handbrake);

        /// <summary>Yolun verilen x konumundaki yüksekliği.</summary>
        public float HeightAt(float x) => x * Hill.Grade;

        public float PitchDegrees => Units.RadToDeg(Mathf.Atan(Hill.Grade));

        public override void PlaceVehicle(in VehiclePose pose, out Vector3 position, out Quaternion rotation)
        {
            position = CoreToUnity.Position(pose.RearAxle, HeightAt(pose.RearAxle.X));
            // Yerel x ekseninde negatif dönüş burnu kaldırır.
            rotation = CoreToUnity.Yaw(pose.Heading) * Quaternion.Euler(-PitchDegrees, 0f, 0f);
        }
    }
}
