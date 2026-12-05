using Ehliyet.Game.Maneuvers;
using Ehliyet.Game.Simulation;
using UnityEngine;
using UnityEngine.UI;

namespace Ehliyet.Game.UI
{
    /// <summary>
    /// Canlı hata sayacı (prototip): mavi / sarı / kırmızı sayısı ve sınırları, altında hoca uyarısı
    /// sayısı. Sınırlar ve renkler rules.json'dan.
    /// </summary>
    public sealed class ErrorCounterHud : MonoBehaviour
    {
        [SerializeField] private SimulationRunner runner;
        [SerializeField] private ManeuverScene scene;
        [SerializeField] private Text blueText;
        [SerializeField] private Text yellowText;
        [SerializeField] private Text redText;
        [SerializeField] private Text coachText;

        private void LateUpdate()
        {
            var localizer = runner.Localizer;
            var ledger = scene.Ledger;
            var limits = scene.ExamRules.Limits;

            blueText.text = localizer.Format("counter.blue", ledger.Blue, limits.Blue);
            yellowText.text = localizer.Format("counter.yellow", ledger.Yellow, limits.Yellow);
            redText.text = localizer.Format("counter.red", ledger.Red, limits.Red);
            coachText.text = ledger.IsExamOver
                ? localizer.Get("counter.exam_over")
                : localizer.Format("counter.coach", ledger.CoachWarnings);
        }
    }
}
