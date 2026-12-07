using Ehliyet.Core.Exam;
using Ehliyet.Game.Cameras;
using Ehliyet.Game.Simulation;
using UnityEngine;
using UnityEngine.UI;

namespace Ehliyet.Game.UI
{
    /// <summary>
    /// Üstten görünümde aynalar ekranda olmadığı için "Sol / İç / Sağ ayna" düğmeleri; yalnız bakışın
    /// sayıldığı aşamada (alandan çıkış) görünür. Kabinde aynaya doğrudan dokunulur (<see cref="MirrorTap"/>).
    /// </summary>
    public sealed class ObservationButtons : MonoBehaviour
    {
        [SerializeField] private SimulationRunner runner;
        [SerializeField] private ViewController view;
        [SerializeField] private TapButton leftMirror;
        [SerializeField] private TapButton interiorMirror;
        [SerializeField] private TapButton rightMirror;
        [Tooltip("Gösterimde bakılan aynanın düğmesi bu renge döner.")]
        [SerializeField] private Color activeColor = Color.white;

        private Color _normalColor;

        private void Start()
        {
            _normalColor = leftMirror.GetComponent<Graphic>().color;
            Label(leftMirror, "view.mirror_left");
            Label(interiorMirror, "view.mirror_interior");
            Label(rightMirror, "view.mirror_right");
            Show(false);
        }

        private void Label(TapButton button, string key) =>
            button.GetComponentInChildren<Text>().text = runner.Localizer.Get(key);

        private void Update()
        {
            Record(leftMirror, Glance.LeftMirror);
            Record(interiorMirror, Glance.InteriorMirror);
            Record(rightMirror, Glance.RightMirror);
            Show(!view.IsCabin && runner.Scene.NeedsGlanceButtons);
            Highlight(leftMirror, Glance.LeftMirror);
            Highlight(interiorMirror, Glance.InteriorMirror);
            Highlight(rightMirror, Glance.RightMirror);
        }

        // Hoca gösteriminin baktığı aynanın düğmesi renk değiştirir (omuz düğmeleri gibi).
        private void Highlight(TapButton button, Glance glance) =>
            button.GetComponent<Graphic>().color = runner.ReplayGlance == glance ? activeColor : _normalColor;

        private void Record(TapButton button, Glance glance)
        {
            if (button.TryConsume() && !runner.IsReplaying)
                runner.Scene.RecordGlance(glance);
        }

        private void Show(bool visible)
        {
            Show(leftMirror, visible);
            Show(interiorMirror, visible);
            Show(rightMirror, visible);
        }

        private static void Show(Component button, bool visible)
        {
            if (button.gameObject.activeSelf != visible) button.gameObject.SetActive(visible);
        }
    }
}
