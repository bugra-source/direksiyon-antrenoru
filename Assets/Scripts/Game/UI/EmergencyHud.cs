using System.Text;
using Ehliyet.Core.Common;
using Ehliyet.Core.Maneuvers;
using Ehliyet.Core.Vehicles;
using Ehliyet.Game.Maneuvers;
using Ehliyet.Game.Modes;
using Ehliyet.Game.Simulation;
using UnityEngine;
using UnityEngine.UI;

namespace Ehliyet.Game.UI
{
    /// <summary>
    /// Ani fren yönergeleri: hız göstergesi, "DUR!" işareti, durum satırı, duruş sonrası tepki ve
    /// durma mesafesi (öğretici ölçü; sınav ölçütü değil) ve FREN düğmesinin görünümü.
    /// </summary>
    public sealed class EmergencyHud : MonoBehaviour
    {
        [SerializeField] private SimulationRunner runner;
        [SerializeField] private EmergencyStopScene scene;

        [Header("Metinler")]
        [SerializeField] private Text instructionText;
        [SerializeField] private Text speedText;
        [SerializeField] private Text signalText;
        [SerializeField] private Text statsText;

        [Header("FREN düğmesi")]
        [SerializeField] private Image brakeImage;
        [SerializeField] private Text brakeText;

        [Header("Renkler")]
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color successColor = new Color(0.35f, 0.85f, 0.45f, 1f);
        [SerializeField] private Color failColor = new Color(0.95f, 0.35f, 0.3f, 1f);
        [SerializeField] private Color brakeOnColor = new Color(0.82f, 0.18f, 0.16f, 1f);
        [SerializeField] private Color brakeOffColor = new Color(0.55f, 0.12f, 0.12f, 0.95f);

        private readonly StringBuilder _checklist = new StringBuilder();

        private void Start()
        {
            var localizer = runner.Localizer;
            brakeText.text = localizer.Get("emergency.brake");
            signalText.text = localizer.Get("emergency.signal");
            signalText.gameObject.SetActive(false);
            statsText.text = string.Empty;
        }

        private void LateUpdate()
        {
            var localizer = runner.Localizer;
            var session = scene.Session;
            var state = runner.Car.State;

            instructionText.text = Instruction(session, state);
            instructionText.color = session.Phase == EmergencyPhase.Passed ? successColor
                : session.Phase == EmergencyPhase.Failed ? failColor : normalColor;

            speedText.text = localizer.Format("hud.speed", Mathf.Abs(Units.MpsToKmh(state.Speed)));
            signalText.gameObject.SetActive(session.Phase == EmergencyPhase.Signaled);
            statsText.text = Stats(session);

            brakeImage.color = runner.Controls.EmergencyBrake ? brakeOnColor : brakeOffColor;
        }

        private string Instruction(EmergencyStopSession session, VehicleState state)
        {
            var localizer = runner.Localizer;
            switch (session.Phase)
            {
                case EmergencyPhase.Passed:
                    return localizer.Get("emergency.passed");
                case EmergencyPhase.Failed:
                    return localizer.Get("emergency.failed." +
                                         (session.Failure == EmergencyFailure.Stalled ? "stalled" : "not_stopped"));
                case EmergencyPhase.Signaled:
                    return localizer.Get("emergency.signal");
                case EmergencyPhase.Stopped:
                    // Hoca modunda kalkıştan önce yönerge satırı kontrol listesidir.
                    return ModeContext.Instance.Mode.ShowCoaching && scene.NeedsGlanceButtons
                        ? Checklist(session)
                        : localizer.Get("emergency.stopped");
            }

            if (!state.EngineRunning || state.Gear != GearPosition.Drive) return localizer.Get("emergency.preparing");
            return Mathf.Abs(state.Speed) < session.TriggerSpeed
                ? localizer.Format("emergency.accelerate", Units.MpsToKmh(session.TriggerSpeed))
                : localizer.Get("emergency.hold_speed");
        }

        // Tepki süresi ve durma mesafesi öğretici ölçüdür; sınav hatası değildir.
        private string Stats(EmergencyStopSession session)
        {
            if (session.Phase != EmergencyPhase.Stopped && session.Phase != EmergencyPhase.Passed &&
                session.Phase != EmergencyPhase.Failed)
                return string.Empty;
            var localizer = runner.Localizer;
            if (!session.HasBraked)
                return session.Phase == EmergencyPhase.Failed ? string.Empty : localizer.Get("emergency.no_brake");
            return localizer.Format("emergency.reaction", session.ReactionTime) + "   " +
                   localizer.Format("emergency.stop_distance", session.StopDistance);
        }

        private string Checklist(EmergencyStopSession session)
        {
            var checks = scene.Emergency.Checks;
            _checklist.Length = 0;
            ChecklistFormat.Append(_checklist, runner.Localizer, checks.StartSignal, checks.StartMirrors,
                checks.StartShoulder, scene.Observations, session.GoMark, "check.go_start");
            return _checklist.ToString();
        }
    }
}
