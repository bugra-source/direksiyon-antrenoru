using System.Text;
using Ehliyet.Core.Assist;
using Ehliyet.Core.Common;
using Ehliyet.Game.Maneuvers;
using Ehliyet.Game.Simulation;
using UnityEngine;
using UnityEngine.UI;

namespace Ehliyet.Game.UI
{
    /// <summary>
    /// Park durumu: giriş denemesi ve hamle sayacı, kaldırım mesafesi, hoca uyarıları, "Bitirdim"
    /// düğmesi ve sonuç. İhlaller sınav hatası değil hoca uyarısıdır (renk grupları doğrulanmadı).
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
            if (session.Finished)
                _text.AppendLine(localizer.Get(session.Succeeded ? "park.success" : "park.finished_with_warnings"));
            foreach (var code in session.Violations)
                _text.AppendLine(localizer.Format("coach.warning",
                    localizer.Get(scene.ExamRules.FindError(code).TextKey)));
            if (runner.IsReplaying && runner.ReplayTextKey != null)
                _text.Insert(0, localizer.Get(runner.ReplayTextKey) + "\n");
            warningText.text = _text.ToString();
            warningText.color = session.Succeeded ? successColor : warningColor;

            var canFinish = session.CanFinish && !runner.IsReplaying;
            if (finishButton.gameObject.activeSelf != canFinish)
                finishButton.gameObject.SetActive(canFinish);
            if (demoButton.gameObject.activeSelf == runner.IsReplaying)
                demoButton.gameObject.SetActive(!runner.IsReplaying);
        }
    }
}
