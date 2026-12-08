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
    /// Yokuş yönergeleri: bekleme sayacı, sıradaki adım, geri kaçırma, sonuç; kaydırıcı işaretleri,
    /// fren düğmesinin görünümü ve ibreli devir çubuğu.
    /// </summary>
    public sealed class HillHud : MonoBehaviour
    {
        [SerializeField] private SimulationRunner runner;
        [SerializeField] private HillStartScene scene;

        [Header("Metinler")]
        [SerializeField] private Text instructionText;
        [SerializeField] private Text tipText;
        [SerializeField] private Text rollbackText;
        [SerializeField] private Button skipButton;
        [SerializeField] private Button demoButton;
        [Tooltip("Hoca gösteriminin komut kaydı (hill-start-demo.json).")]
        [SerializeField] private TextAsset demoJson;

        [Tooltip("Patinaj uyarısının ekranda kalma süresi (s).")]
        [SerializeField] private float wheelSpinTipTime = 3f;

        [Header("Debriyaj kaydırıcısı işaretleri")]
        [SerializeField] private HillSlider clutchSlider;
        [SerializeField] private RectTransform biteBand;
        [SerializeField] private RectTransform holdLine;

        [Header("Fren düğmesi")]
        [SerializeField] private Image brakeImage;
        [SerializeField] private Text brakeText;

        [Header("Devir çubuğu")]
        [SerializeField] private RectTransform rpmNeedle;
        [SerializeField] private RectTransform stallZone;
        [SerializeField] private RectTransform launchTick;
        [SerializeField] private Image biteLamp;
        [Tooltip("Çubuğun dolu sayıldığı devir (yalnız gösterim).")]
        [SerializeField] private float rpmBarMax = 4000f;

        [Header("Renkler")]
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color successColor = new Color(0.35f, 0.85f, 0.45f, 1f);
        [SerializeField] private Color failColor = new Color(0.95f, 0.35f, 0.3f, 1f);
        [SerializeField] private Color brakeOnColor = new Color(0.82f, 0.18f, 0.16f, 1f);
        [SerializeField] private Color brakeOffColor = new Color(0.12f, 0.16f, 0.27f, 0.95f);
        [SerializeField] private Color lampOnColor = new Color(0.98f, 0.75f, 0.14f, 1f);
        [SerializeField] private Color lampOffColor = new Color(0.12f, 0.16f, 0.27f, 0.9f);

        private readonly StringBuilder _checklist = new StringBuilder();

        private void Start()
        {
            var localizer = runner.Localizer;
            skipButton.GetComponentInChildren<Text>().text = localizer.Get("control.skip_wait");
            skipButton.onClick.AddListener(() => scene.Session.SkipWait());
            var demo = InputRecording.FromJson(demoJson.text, demoJson.name);
            demoButton.GetComponentInChildren<Text>().text = localizer.Get("hill.demo");
            demoButton.onClick.AddListener(() => runner.StartReplay(demo));
            PlaceMarks();
        }

        private void LateUpdate()
        {
            var localizer = runner.Localizer;
            var session = scene.Session;
            var assist = scene.Assist;
            var mode = ModeContext.Instance.Mode;

            // Gösterimin başarısı sürücünün değil: ayrı metin, başarı rengi yok.
            var demoPassed = session.Phase == HillPhase.Passed && (runner.IsReplaying || runner.ReplayEnded);
            instructionText.text = !demoPassed ? Instruction(session, assist)
                : localizer.Get(runner.ReplayEnded ? "demo.hill.your_turn" : "demo.hill.passed");
            // Hoca modunda kalkıştan önce yönerge satırı kontrol listesidir (gösterimde de işaretlenir).
            if (mode.ShowCoaching && scene.NeedsGlanceButtons) instructionText.text = Checklist(session);
            instructionText.color = demoPassed ? normalColor
                : session.Phase == HillPhase.Passed ? successColor
                : session.Phase == HillPhase.Failed ? failColor : normalColor;

            var controls = runner.Controls;
            var hint = assist == null || assist.IsPreparing
                ? HillHint.None
                : HillCoach.Hint(scene.Hill, session.Phase, controls.HillClutch, controls.HillGas,
                    controls.HillBrake, runner.Car.State.Speed, session.PendingChecks);
            tipText.text = hint == HillHint.None ? string.Empty : localizer.Get("hill.tip." + TipKey(hint));
            // Patinaj yalnız hoca uyarısı: sınav hatası sayılmaz (resmî kural doğrulanmadı).
            if (session.TimeSinceWheelSpin < wheelSpinTipTime) tipText.text = localizer.Get("hill.tip.wheelspin");
            if (session.Failure == HillFailure.Stalled) tipText.text = localizer.Get("hill.tip.after_stall");
            // Gösterimde ipucu yerine hocanın o an yaptığı anlatılır.
            if (runner.IsReplaying && runner.ReplayTextKey != null) tipText.text = localizer.Get(runner.ReplayTextKey);
            else if (runner.ReplayEnded) tipText.text = string.Empty;
            // Pratik ve Sınav'da sıradaki-adım ipuçları yok; yalnız durum ve hata satırı kalır.
            if (!mode.ShowCoaching) tipText.text = string.Empty;

            rollbackText.text = localizer.Format("hill.rollback", Units.MToCm(session.Rollback),
                Units.MToCm(session.MaxRollback));
            rollbackText.color = session.Rollback > session.MaxRollback ? failColor : normalColor;

            var canSkip = session.CanSkipWait && mode.AllowSkipWait && !runner.IsReplaying;
            if (skipButton.gameObject.activeSelf != canSkip)
                skipButton.gameObject.SetActive(canSkip);
            var showDemo = mode.ShowCoaching && !runner.IsReplaying;
            if (demoButton.gameObject.activeSelf != showDemo)
                demoButton.gameObject.SetActive(showDemo);

            brakeImage.color = controls.HillBrake ? brakeOnColor : brakeOffColor;
            brakeText.text = localizer.Get(controls.HillBrake ? "control.brake_pressed" : "control.brake_released");

            var state = runner.Car.State;
            SetX(rpmNeedle, BarPosition(state.EngineSpeed));
            var biting = state.EngineRunning && state.ClutchEngagement > scene.Hill.Controls.EngagedClutch;
            biteLamp.color = biting ? lampOnColor : lampOffColor;
            biteLamp.GetComponentInChildren<Text>().color = biting ? lampOffColor : new Color(1f, 1f, 1f, 0.45f);
        }

        // Kavrama bölgesi, tutma noktası, stop bölgesi ve kalkış devri veriden yerleşir.
        private void PlaceMarks()
        {
            var controls = scene.Hill.Controls;
            biteBand.anchorMin = new Vector2(biteBand.anchorMin.x, clutchSlider.AnchorFor(controls.BiteZone[0]));
            biteBand.anchorMax = new Vector2(biteBand.anchorMax.x, clutchSlider.AnchorFor(controls.BiteZone[1]));
            var hold = clutchSlider.AnchorFor(controls.HoldPoint);
            holdLine.anchorMin = new Vector2(holdLine.anchorMin.x, hold);
            holdLine.anchorMax = new Vector2(holdLine.anchorMax.x, hold);

            stallZone.anchorMax = new Vector2(BarPosition(runner.Vehicle.Engine.StallSpeed), stallZone.anchorMax.y);
            SetX(launchTick, BarPosition(controls.LaunchSpeed));
        }

        private float BarPosition(float engineSpeed) =>
            Mathf.Clamp01(Units.RadPerSecToRpm(engineSpeed) / rpmBarMax);

        private static void SetX(RectTransform mark, float x)
        {
            mark.anchorMin = new Vector2(x, mark.anchorMin.y);
            mark.anchorMax = new Vector2(x, mark.anchorMax.y);
        }

        private string Instruction(HillStartSession session, HillDriveAssist assist)
        {
            var localizer = runner.Localizer;
            switch (session.Phase)
            {
                case HillPhase.Passed:
                    return localizer.Get("hill.passed");
                case HillPhase.Failed:
                    return localizer.Get("hill.failed." + FailureKey(session.Failure));
            }

            if (assist != null && assist.IsPreparing) return localizer.Get("hill.preparing");
            if (session.Phase == HillPhase.Go) return localizer.Get("hill.go");
            return localizer.Format(session.StartedEarly ? "hill.early" : "hill.wait",
                Mathf.CeilToInt(session.RemainingWait));
        }

        private string Checklist(HillStartSession session)
        {
            var checks = scene.Hill.Checks;
            _checklist.Length = 0;
            ChecklistFormat.Append(_checklist, runner.Localizer, checks.StartSignal, checks.StartMirrors,
                checks.StartShoulder, scene.Observations, session.GoMark, "check.go_start");
            return _checklist.ToString();
        }

        private string TipKey(HillHint hint)
        {
            switch (hint)
            {
                case HillHint.Signal:
                    return scene.Hill.Checks.StartSignal == SignalSide.Left ? "signal_left" : "signal_right";
                case HillHint.Mirrors: return "mirrors";
                case HillHint.Shoulder:
                    return scene.Hill.Checks.StartShoulder == Glance.LeftShoulder ? "shoulder_left" : "shoulder_right";
                case HillHint.PressBrake: return "press_brake";
                case HillHint.WaitOnBrake: return "wait_on_brake";
                case HillHint.ClutchToBite: return "clutch_to_bite";
                case HillHint.ClutchTooFar: return "clutch_too_far";
                case HillHint.AddGas: return "add_gas";
                case HillHint.ReleaseBrake: return "release_brake";
                case HillHint.RollingBack: return "rolling_back";
                default: return "release_slowly";
            }
        }

        private static string FailureKey(HillFailure failure)
        {
            switch (failure)
            {
                case HillFailure.Rollback: return "rollback";
                case HillFailure.Stalled: return "stalled";
                case HillFailure.EarlyStart: return "early_start";
                default: return "handbrake";
            }
        }
    }
}
