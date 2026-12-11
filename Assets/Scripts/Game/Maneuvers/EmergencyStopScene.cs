using System;
using System.Collections.Generic;
using Ehliyet.Core.Assist;
using Ehliyet.Core.Exam;
using Ehliyet.Core.Maneuvers;
using Ehliyet.Core.Vehicles;
using Ehliyet.Core.World;
using Ehliyet.Game.Cameras;
using Ehliyet.Game.Settings;

namespace Ehliyet.Game.Maneuvers
{
    /// <summary>
    /// Ani fren: +x yönünde düz yol, gaz sürgüsü + FREN düğmesi, "DUR!" ve duruş takibi.
    /// Direksiyon yok; araç otomatik modeldir. Hoca görünümü aracı üstten izler, kabin görünümü ortak.
    /// </summary>
    public sealed class EmergencyStopScene : ManeuverScene
    {
        public EmergencyStopDefinition Emergency => (EmergencyStopDefinition)Definition;
        public EmergencyStopRules Rules { get; private set; }
        public EmergencyStopSession Session { get; private set; }
        /// <summary>Kolay şema yardımcısı; tam kontrolde null.</summary>
        public EmergencyDriveAssist Assist { get; private set; }
        /// <summary>Başlangıçta ön ve arka tamponun x konumu (m).</summary>
        public float StartFrontBumper { get; private set; }
        public float StartRearBumper { get; private set; }

        public override bool IsAttemptEnded =>
            Session.Phase == EmergencyPhase.Passed || Session.Phase == EmergencyPhase.Failed;
        public override bool IsAttemptComplete => Session.Phase == EmergencyPhase.Passed;

        public override TransmissionType AssistTransmission => TransmissionType.Automatic;
        public override string OutsideViewKey => "view.top";
        public override bool NeedsGlanceButtons => Session.Phase == EmergencyPhase.Stopped && !Session.StartChecked;

        protected override ManeuverDefinition LoadDefinition(string json, string label) =>
            EmergencyStopLoader.Load(json, label);

        public override IReadOnlyList<Obstacle> Build(BodyDefinition body)
        {
            Rules = ExamRules.EmergencyStop;
            // "DUR!" mesafesi her açılışta farklı; oturum tohumlu olduğu için testlerde belirlenimci.
            Session = new EmergencyStopSession(Emergency, Rules, Observations, Environment.TickCount);

            StartPose = new VehiclePose(System.Numerics.Vector2.Zero, 0f);
            StartRearBumper = -body.RearOverhang;
            StartFrontBumper = body.Length - body.RearOverhang;

            var halfLane = Emergency.LaneWidth * 0.5f;
            ViewMin = new System.Numerics.Vector2(StartRearBumper, -halfLane);
            ViewMax = new System.Numerics.Vector2(Emergency.RoadLength, halfLane);
            return Array.Empty<Obstacle>();
        }

        protected override IReadOnlyList<string> ErrorLog => Session.Log;

        public override IDriveAssist CreateAssist() => Assist = new EmergencyDriveAssist(Emergency.Controls);

        public override ICameraMode CreateCameraMode(CameraSettings settings) => new FollowTopCameraMode(settings);

        public override ICameraMode CreateCabinMode(CameraSettings settings, CabinDefinition cabin) =>
            new CabinCameraMode(settings, cabin);

        // Hoca gösterimi kayıtla aynı "DUR!" mesafesiyle başlar (kayıt o mesafeye göre alındı).
        private bool _demoSignal;

        public override void OnReset()
        {
            Session.Restart(_demoSignal ? Emergency.DemoSignalDistance : (float?)null);
            _demoSignal = false;
        }

        // Gösterim deneme sayılmaz; sonuçlanmamış deneme de gösterime geçince sayılmaz.
        public override void BeginReplay()
        {
            if (!IsAttemptEnded) Session.Discard();
            _demoSignal = true;
        }

        // Tepki süresi ve durma mesafesi öğretici ölçüdür; sınav hatası değildir.
        public override string ResultNote(Ehliyet.Core.Localization.ILocalizer localizer)
        {
            if (Session.Phase != EmergencyPhase.Stopped && Session.Phase != EmergencyPhase.Passed &&
                Session.Phase != EmergencyPhase.Failed)
                return string.Empty;
            if (!Session.HasBraked)
                return Session.Phase == EmergencyPhase.Failed ? string.Empty : localizer.Get("emergency.no_brake");
            return localizer.Format("emergency.reaction", Session.ReactionTime) + "   " +
                   localizer.Format("emergency.stop_distance", Session.StopDistance);
        }

        public override void DiscardReplay() => Session.Discard();

        public override void OnStep(float dt, in VehicleState state, in DriverInputs inputs)
        {
            // FREN düğmesi: yardımcı bilir (yumuşak fren ve tutma freni düğme değildir); tam kontrolde pedal.
            var brake = Assist != null ? Assist.BrakeApplied : inputs.Brake >= 0.9f;
            Session.Step(dt, state, brake);
            // Başarısız denemede araç "Baştan"a kadar yuvarlanmasın (bir sonraki adımda fren).
            if (Assist != null) Assist.Halted = Session.Phase == EmergencyPhase.Failed;
        }
    }
}
