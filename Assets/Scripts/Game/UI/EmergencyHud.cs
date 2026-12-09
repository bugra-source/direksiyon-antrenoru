using System.Text;
using Ehliyet.Core.Assist;
using Ehliyet.Core.Common;
using Ehliyet.Core.Exam;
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
        [SerializeField] private Text tipText;
        [SerializeField] private Button demoButton;
        [Tooltip("Hoca gösteriminin komut kaydı (emergency-stop-demo.json).")]
        [SerializeField] private TextAsset demoJson;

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
            var demo = InputRecording.FromJson(demoJson.text, demoJson.name);
            demoButton.GetComponentInChildren<Text>().text = localizer.Get("emergency.demo");
            demoButton.onClick.AddListener(() => runner.StartReplay(demo));
        }

        private void LateUpdate()
        {
            var localizer = runner.Localizer;
            var session = scene.Session;
            var state = runner.Car.State;

            var mode = ModeContext.Instance.Mode;
            // Gösterimin başarısı sürücünün değil: ayrı metin, başarı rengi yok.
            var demoPassed = session.Phase == EmergencyPhase.Passed && (runner.IsReplaying || runner.ReplayEnded);
            instructionText.text = !demoPassed ? Instruction(session, state)
                : localizer.Get(runner.ReplayEnded ? "demo.emergency.your_turn" : "demo.emergency.passed");
            instructionText.color = demoPassed ? normalColor
                : session.Phase == EmergencyPhase.Passed ? successColor
                : session.Phase == EmergencyPhase.Failed ? failColor : normalColor;

            // Sıradaki-adım ipucu yalnız Hoca modunda; gösterimde hocanın o an yaptığı anlatılır.
            tipText.text = mode.ShowCoaching ? Tip(session, state) : string.Empty;
            if (runner.IsReplaying && runner.ReplayTextKey != null) tipText.text = localizer.Get(runner.ReplayTextKey);
            else if (runner.ReplayEnded) tipText.text = string.Empty;
            var showDemo = mode.ShowCoaching && !runner.IsReplaying;
            if (demoButton.gameObject.activeSelf != showDemo) demoButton.gameObject.SetActive(showDemo);

            speedText.text = localizer.Format("hud.speed", Mathf.Abs(Units.MpsToKmh(state.Speed)));
            signalText.gameObject.SetActive(session.Phase == EmergencyPhase.Signaled);
            statsText.text = scene.ResultNote(localizer);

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

        private string Tip(EmergencyStopSession session, VehicleState state)
        {
            if (!state.EngineRunning || state.Gear != GearPosition.Drive) return string.Empty;
            var localizer = runner.Localizer;
            var checks = scene.Emergency.Checks;
            var hint = EmergencyCoach.Hint(session.Phase, Mathf.Abs(state.Speed), session.TriggerSpeed,
                session.HasBraked, session.PendingChecks);
            switch (hint)
            {
                case EmergencyHint.Accelerate:
                    return localizer.Format("emergency.tip.accelerate", Units.MpsToKmh(session.TriggerSpeed));
                case EmergencyHint.HoldSpeed: return localizer.Get("emergency.tip.hold_speed");
                case EmergencyHint.BrakeNow: return localizer.Get("emergency.tip.brake_now");
                case EmergencyHint.Signal:
                    return localizer.Get(checks.StartSignal == SignalSide.Left
                        ? "emergency.tip.signal_left" : "emergency.tip.signal_right");
                case EmergencyHint.Mirrors: return localizer.Get("emergency.tip.mirrors");
                case EmergencyHint.Shoulder:
                    return localizer.Get(checks.StartShoulder == Glance.LeftShoulder
                        ? "emergency.tip.shoulder_left" : "emergency.tip.shoulder_right");
                case EmergencyHint.Go: return localizer.Get("emergency.tip.go");
                default: return string.Empty;
            }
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
