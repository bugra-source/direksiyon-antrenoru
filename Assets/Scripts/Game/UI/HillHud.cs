using Ehliyet.Core.Assist;
using Ehliyet.Core.Common;
using Ehliyet.Core.Maneuvers;
using Ehliyet.Game.Maneuvers;
using Ehliyet.Game.Simulation;
using UnityEngine;
using UnityEngine.UI;

namespace Ehliyet.Game.UI
{
    /// <summary>
    /// Yokuş yönergeleri: bekleme sayacı, bölge ipucu, devir çubuğu, geri kaçırma ve sonuç.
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

        [Header("Devir çubuğu")]
        [SerializeField] private RectTransform rpmFill;
        [Tooltip("Çubuğun dolu sayıldığı devir (yalnız gösterim).")]
        [SerializeField] private float rpmBarMax = 4000f;

        [Header("Renkler")]
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color successColor = new Color(0.35f, 0.85f, 0.45f, 1f);
        [SerializeField] private Color failColor = new Color(0.95f, 0.35f, 0.3f, 1f);

        private void Start()
        {
            var localizer = runner.Localizer;
            skipButton.GetComponentInChildren<Text>().text = localizer.Get("control.skip_wait");
            skipButton.onClick.AddListener(() => scene.Session.SkipWait());
        }

        private void LateUpdate()
        {
            var localizer = runner.Localizer;
            var session = scene.Session;
            var assist = scene.Assist;

            instructionText.text = Instruction(session, assist);
            instructionText.color = session.Phase == HillPhase.Passed ? successColor
                : session.Phase == HillPhase.Failed ? failColor : normalColor;

            var controls = runner.Controls;
            var hint = assist == null || assist.IsPreparing
                ? HillHint.None
                : HillCoach.Hint(scene.Hill, session.Phase, controls.HillClutch, controls.HillGas,
                    controls.HillBrake, runner.Car.State.Speed);
            tipText.text = hint == HillHint.None ? string.Empty : localizer.Get("hill.tip." + TipKey(hint));

            rollbackText.text = localizer.Format("hill.rollback", Units.MToCm(session.Rollback),
                Units.MToCm(session.MaxRollback));
            rollbackText.color = session.Rollback > session.MaxRollback ? failColor : normalColor;

            if (skipButton.gameObject.activeSelf != session.CanSkipWait)
                skipButton.gameObject.SetActive(session.CanSkipWait);

            var rpm = Units.RadPerSecToRpm(runner.Car.State.EngineSpeed);
            rpmFill.anchorMax = new Vector2(Mathf.Clamp01(rpm / rpmBarMax), rpmFill.anchorMax.y);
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

        private static string TipKey(HillHint hint)
        {
            switch (hint)
            {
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
