using System.Text;
using Ehliyet.Core.Exam;
using Ehliyet.Game.Maneuvers;
using Ehliyet.Game.Modes;
using Ehliyet.Game.Simulation;
using UnityEngine;
using UnityEngine.UI;

namespace Ehliyet.Game.UI
{
    /// <summary>
    /// Sınav modunda deneme bitince (ya da hata sınırı aşılınca) GEÇTİ / KALDI paneli: renkli hata listesi,
    /// "Tekrar" ve "Menü". Diğer modlarda hiç görünmez. Sonuç "Baştan"da silinir.
    /// </summary>
    public sealed class ExamResultPanel : MonoBehaviour
    {
        [SerializeField] private SimulationRunner runner;
        [SerializeField] private ManeuverScene scene;
        [SerializeField] private GameObject root;
        [SerializeField] private Text titleText;
        [SerializeField] private Text reasonText;
        [SerializeField] private Text entriesText;
        [SerializeField] private Button retryButton;
        [SerializeField] private Color passedColor = new Color(0.35f, 0.85f, 0.45f, 1f);
        [SerializeField] private Color failedColor = new Color(0.95f, 0.35f, 0.3f, 1f);

        private readonly StringBuilder _lines = new StringBuilder();
        private bool _enabledForMode;

        private void Start()
        {
            _enabledForMode = ModeContext.Instance.Mode.ShowExamResult;
            retryButton.GetComponentInChildren<Text>().text = runner.Localizer.Get("result.retry");
            retryButton.onClick.AddListener(runner.Controls.RequestReset);
            runner.WasReset += Hide;
            Hide();
        }

        private void OnDestroy()
        {
            if (runner != null) runner.WasReset -= Hide;
        }

        private void Hide() => root.SetActive(false);

        private void LateUpdate()
        {
            if (!_enabledForMode || root.activeSelf) return;
            var ledger = scene.Ledger;
            if (!scene.IsAttemptEnded && !ledger.IsExamOver) return;
            Show(ExamVerdict.Evaluate(scene.IsAttemptComplete, ledger), ledger);
        }

        private void Show(ExamVerdict verdict, ErrorLedger ledger)
        {
            var localizer = runner.Localizer;
            titleText.text = localizer.Get(verdict.Passed ? "result.passed" : "result.failed");
            titleText.color = verdict.Passed ? passedColor : failedColor;
            reasonText.text = verdict.Passed ? string.Empty
                : localizer.Get(verdict.Reason == VerdictReason.LimitExceeded
                    ? "result.reason.limit_exceeded" : "result.reason.not_completed");

            _lines.Length = 0;
            foreach (var entry in ledger.Entries)
                _lines.AppendLine(ExamResultFormat.Line(entry, localizer.Get(entry.TextKey)));
            entriesText.text = ledger.Entries.Count == 0 ? localizer.Get("result.no_errors") : _lines.ToString();
            var note = scene.ResultNote(localizer);
            if (note.Length > 0) entriesText.text += "\n" + note;
            root.SetActive(true);
        }
    }
}
