using System;
using Ehliyet.Game.Modes;
using Ehliyet.Game.Simulation;
using UnityEngine;
using UnityEngine.UI;

namespace Ehliyet.Game.Cameras
{
    /// <summary>
    /// Kabin ve dış görünüm (parkta üstten, yokuşta yandan) arasında geçiş. Sahne kabinle açılır.
    /// Sürüş kodu bu sınıfı bilmez; görünüme bağlı parçalar <see cref="Changed"/>'i dinler.
    /// </summary>
    [DefaultExecutionOrder(10)] // CameraRig başlangıç modunu kurduktan sonra
    public sealed class ViewController : MonoBehaviour
    {
        [SerializeField] private SimulationRunner runner;
        [SerializeField] private CameraRig rig;
        [SerializeField] private Button toggleButton;
        private ICameraMode _cabin;
        private ICameraMode _top;
        private bool _locked;

        public bool IsCabin { get; private set; }

        /// <summary>Kabin kamerası; bu sahnede kabin yoksa null (omuza bakma bunu döndürür).</summary>
        public CabinCameraMode CabinMode => _cabin as CabinCameraMode;

        /// <summary>Görünüm değişince (ilk açılış dahil).</summary>
        public event Action Changed;

        private void Start()
        {
            var cabin = runner.Vehicle.Cabin;
            _cabin = cabin == null ? null : runner.Scene.CreateCabinMode(rig.Settings, cabin);
            if (_cabin == null)
            {
                toggleButton.gameObject.SetActive(false);
                return;
            }
            _top = runner.Scene.CreateCameraMode(rig.Settings);
            // Açılış görünümü ve kilit moddan (Hoca: üstten, Pratik: kabin, Sınav: kabin + üstten kilitli).
            var mode = ModeContext.Instance.Mode;
            _locked = mode.ViewLocked;
            toggleButton.onClick.AddListener(Toggle);
            Show(mode.StartView == Ehliyet.Core.Modes.StartView.Cabin);
        }

        public void Toggle()
        {
            if (IsCabin && _locked) return;
            Show(!IsCabin);
        }

        private void Show(bool cabin)
        {
            IsCabin = cabin;
            rig.SetMode(cabin ? _cabin : _top);

            var locked = cabin && _locked;
            toggleButton.interactable = !locked;
            var outside = runner.Scene.OutsideViewKey;
            var key = locked ? outside + "_locked" : cabin ? outside : "view.cabin";
            toggleButton.GetComponentInChildren<Text>().text = runner.Localizer.Get(key);
            Changed?.Invoke();
        }
    }
}
