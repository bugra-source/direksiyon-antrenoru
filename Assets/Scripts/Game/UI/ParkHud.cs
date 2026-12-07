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
    /// Park durumu: giriş denemesi ve hamle sayacı, kaldırım mesafesi, ihlaller, "Bitirdim"
    /// düğmesi ve sonuç. Rengi doğrulanmış ihlal sınav hatası, diğeri hoca uyarısı olarak yazılır.
    /// </summary>
    public sealed class ParkHud : MonoBehaviour
    {
        [SerializeField] private SimulationRunner runner;
        [SerializeField] private ParallelParkScene scene;
        [SerializeField] private Text statusText;
        [SerializeField] private Text warningText;
        [SerializeField] private Button finishButton;
        [SerializeField] private Button demoButton;
        [Tooltip("Hoca gösteriminin girdi kaydı (parallel-park-demo.json).")]
        [SerializeField] private TextAsset demoJson;
        [SerializeField] private Color warningColor = new Color(0.98f, 0.75f, 0.14f, 1f);
        [SerializeField] private Color successColor = new Color(0.35f, 0.85f, 0.45f, 1f);

        private readonly StringBuilder _text = new StringBuilder();

        private void Start()
        {
            finishButton.GetComponentInChildren<Text>().text = runner.Localizer.Get("park.finish");
            finishButton.onClick.AddListener(scene.Finish);

            var demo = InputRecording.FromJson(demoJson.text, demoJson.name);
            demoButton.GetComponentInChildren<Text>().text = runner.Localizer.Get("park.demo");
            demoButton.onClick.AddListener(() => runner.StartReplay(demo));
            runner.ReplayFinished += scene.Finish;
        }

        private void OnDestroy()
        {
            if (runner != null) runner.ReplayFinished -= scene.Finish;
        }

        // "✓ Sol sinyal · Sol ayna · ..." (yapılanlar işaretli); hangi kontroller istendiği veriden.
        private void AppendExitChecklist()
        {
            var checks = scene.Park.Checks;
            var log = scene.Observations;
            var mark = scene.Session.ExitMark;

            Item("signal_" + Side(checks.ExitSignal), log.Signal == checks.ExitSignal, true);
            foreach (var mirror in checks.ExitMirrors)
                Item(mirror == Glance.LeftMirror ? "mirror_left"
                    : mirror == Glance.RightMirror ? "mirror_right" : "mirror_interior",
                    log.GlancedSince(mirror, mark), false);
            Item(checks.ExitShoulder == Glance.LeftShoulder ? "shoulder_left" : "shoulder_right",
                log.GlancedSince(checks.ExitShoulder, mark), false);
            Item("go", false, false);
            _text.AppendLine();
        }

        private void Item(string key, bool done, bool first)
        {
            if (!first) _text.Append(" · ");
            // Satır, madde adının ortasından bölünmesin (bölünmez boşluk).
            if (done) _text.Append("✓\u00A0");
            _text.Append(runner.Localizer.Get("park.exit.check." + key).Replace(' ', '\u00A0'));
        }

        private static string Side(SignalSide side) => side == SignalSide.Left ? "left" : "right";

        private static string ViolationKey(ErrorDefinition error)
        {
            if (!error.IsExamError) return "coach.warning";
            switch (error.Color)
            {
                case ErrorColor.Red: return "violation.red";
                case ErrorColor.Yellow: return "violation.yellow";
                default: return "violation.blue";
            }
        }

        private void LateUpdate()
        {
            var localizer = runner.Localizer;
            var session = scene.Session;
            var rules = scene.ExamRules.ParallelPark;

            var status = localizer.Format("park.status", session.EntryAttempts, rules.MaxEntryAttempts,
                session.MovesInside, rules.MaxMovesInside);
            if (session.IsInside)
                status += "  ·  " + localizer.Format("park.curb", Units.MToCm(session.CurbDistance),
                    Units.MToCm(rules.MaxCurbDistance));
            statusText.text = status;

            _text.Length = 0;
            var coaching = ModeContext.Instance.Mode.ShowCoaching && !runner.IsReplaying;
            if (session.Phase == ParkPhase.Done)
                _text.AppendLine(localizer.Get(session.Succeeded ? "park.success" : "park.finished_with_warnings"));
            else if (session.Phase == ParkPhase.Exiting)
            {
                _text.AppendLine(localizer.Get("park.exit.instruction"));
                if (coaching) AppendExitChecklist();
            }
            else if (coaching && !session.ApproachChecked &&
                     scene.Signal.Side != scene.Park.Checks.ApproachSignal)
                _text.AppendLine(localizer.Get("park.hint.signal_" + Side(scene.Park.Checks.ApproachSignal)));
            foreach (var code in session.Violations)
            {
                var error = scene.ExamRules.FindError(code);
                _text.AppendLine(localizer.Format(ViolationKey(error), localizer.Get(error.TextKey)));
            }
            if (runner.IsReplaying && runner.ReplayTextKey != null)
                _text.Insert(0, localizer.Get(runner.ReplayTextKey) + "\n");
            warningText.text = _text.ToString();
            warningText.color = session.Succeeded ? successColor : warningColor;

            var canFinish = session.CanFinish && !runner.IsReplaying;
            if (finishButton.gameObject.activeSelf != canFinish)
                finishButton.gameObject.SetActive(canFinish);
            // "Hoca göstersin" yalnız yönerge veren modda (Hoca).
            // Çıkış sırasında alt sıra ayna düğmelerinin.
            var showDemo = coaching && session.Phase != ParkPhase.Exiting;
            if (demoButton.gameObject.activeSelf != showDemo)
                demoButton.gameObject.SetActive(showDemo);
        }
    }
}
