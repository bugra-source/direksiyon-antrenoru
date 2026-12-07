using Ehliyet.Core.Exam;
using Ehliyet.Game.Cameras;
using Ehliyet.Game.Simulation;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Ehliyet.Game.UI
{
    /// <summary>
    /// Kabindeki ayna çerçevesine dokunmak "aynaya bak" demektir: bakış kaydedilir ve ayna kısa süre
    /// büyür. Büyüme çerçevenin köşesinden (pivot) ekranın içine doğrudur; çizim çözünürlüğü değişmez.
    /// </summary>
    public sealed class MirrorTap : MonoBehaviour, IPointerDownHandler
    {
        [SerializeField] private SimulationRunner runner;
        [SerializeField] private CameraRig rig;
        [SerializeField] private Glance glance;

        private float _zoomLeft;
        private bool _shownInReplay;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!runner.IsReplaying) runner.Scene.RecordGlance(glance);
            Zoom();
        }

        private void Zoom()
        {
            _zoomLeft = rig.Settings.mirrorZoomSeconds;
            transform.localScale = Vector3.one * rig.Settings.mirrorZoomScale;
        }

        private void Update()
        {
            // Hoca gösterimi bu aynaya baktığında da büyür.
            var shown = runner.ReplayGlance == glance;
            if (shown && !_shownInReplay) Zoom();
            _shownInReplay = shown;

            if (_zoomLeft <= 0f) return;
            _zoomLeft -= Time.unscaledDeltaTime;
            if (_zoomLeft <= 0f) transform.localScale = Vector3.one;
        }

        private void OnDisable()
        {
            _zoomLeft = 0f;
            _shownInReplay = false;
            transform.localScale = Vector3.one;
        }
    }
}
