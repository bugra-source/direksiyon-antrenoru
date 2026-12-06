using System;
using Ehliyet.Game.Simulation;
using UnityEngine;
using UnityEngine.UI;

namespace Ehliyet.Game.Cameras
{
    /// <summary>
    /// Kabin ve üstten görünüm arasında geçiş ("Üstten bak" aç/kapa). Sahne kabinle açılır.
    /// Sürüş kodu bu sınıfı bilmez; görünüme bağlı parçalar <see cref="Changed"/>'i dinler.
    /// </summary>
    [DefaultExecutionOrder(10)] // CameraRig başlangıç modunu kurduktan sonra
    public sealed class ViewController : MonoBehaviour
    {
        [SerializeField] private SimulationRunner runner;
        [SerializeField] private CameraRig rig;
        [SerializeField] private Button toggleButton;
        [Tooltip("Sınav modu: kabindeyken üstten bakılamaz. Menü gelene kadar yalnız buradan.")]
        [SerializeField] private bool topViewLocked;

        private ICameraMode _cabin;
        private ICameraMode _top;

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
            toggleButton.onClick.AddListener(Toggle);
            Show(true);
        }

        public void Toggle()
        {
            if (IsCabin && topViewLocked) return;
            Show(!IsCabin);
        }

        private void Show(bool cabin)
        {
            IsCabin = cabin;
            rig.SetMode(cabin ? _cabin : _top);

            var locked = cabin && topViewLocked;
            toggleButton.interactable = !locked;
            var key = locked ? "view.top_locked" : cabin ? "view.top" : "view.cabin";
            toggleButton.GetComponentInChildren<Text>().text = runner.Localizer.Get(key);
            Changed?.Invoke();
        }
    }
}
