using System;
using Ehliyet.Core.Maneuvers;
using Ehliyet.Core.Vehicles;
using Ehliyet.Game.Inputs;
using Ehliyet.Game.Simulation;
using UnityEngine;
using UnityEngine.UI;

namespace Ehliyet.Game.UI
{
    /// <summary>Vites, marş, el freni ve baştan düğmeleri. Taşıtta olmayan kontrolleri gizler.</summary>
    public sealed class DriveButtons : MonoBehaviour
    {
        [Serializable]
        private struct GearButton
        {
            public Button button;
            public GearKind kind;
        }

        [SerializeField] private SimulationRunner runner;
        [SerializeField] private TouchDriverInput touchInput;
        [SerializeField] private GearButton[] gearButtons;
        [SerializeField] private Button startButton;
        [SerializeField] private Button handbrakeButton;
        [SerializeField] private Button resetButton;
        [Tooltip("Yalnız manuelde görünenler (ör. debriyaj pedalı).")]
        [SerializeField] private GameObject[] manualOnly;
        [Tooltip("Yalnız tam kontrolde görünenler (pedallar, marş, el freni).")]
        [SerializeField] private GameObject[] fullControlOnly;
        [Tooltip("Yalnız kolay şemada görünenler (hareket sürgüsü).")]
        [SerializeField] private GameObject[] assistOnly;
        [Tooltip("Yokuş şemasında gizlenenler (direksiyon).")]
        [SerializeField] private GameObject[] hiddenOnHill = new GameObject[0];
        [Tooltip("Yalnız yokuş şemasında görünenler (kaydırıcı).")]
        [SerializeField] private GameObject[] hillOnly = new GameObject[0];
        [Tooltip("Yalnız ani fren şemasında görünenler (gaz sürgüsü, FREN).")]
        [SerializeField] private GameObject[] emergencyOnly = new GameObject[0];

        [Header("Renkler")]
        [SerializeField] private Color normalColor = new Color(0.12f, 0.16f, 0.27f, 0.9f);
        [SerializeField] private Color activeColor = new Color(0.98f, 0.75f, 0.14f, 1f);

        private void Start()
        {
            var automatic = runner.Vehicle.Transmission == TransmissionType.Automatic;

            var full = runner.Scheme == ControlScheme.Pedals;
            foreach (var item in fullControlOnly)
                item.SetActive(full);
            foreach (var item in assistOnly)
                item.SetActive(runner.Scheme == ControlScheme.Creep);
            foreach (var item in manualOnly)
                item.SetActive(full && !automatic);
            var hill = runner.Scheme == ControlScheme.Hill;
            var emergency = runner.Scheme == ControlScheme.Emergency;
            // Yokuşta ve ani frende direksiyon yok.
            foreach (var item in hiddenOnHill)
                item.SetActive(!hill && !emergency);
            foreach (var item in hillOnly)
                item.SetActive(hill);
            foreach (var item in emergencyOnly)
                item.SetActive(emergency);

            foreach (var entry in gearButtons)
            {
                var gear = ToGear(entry.kind);
                var available = full && (automatic ? entry.kind != GearKind.Forward
                    : entry.kind != GearKind.Drive && entry.kind != GearKind.Park);
                entry.button.gameObject.SetActive(available);
                entry.button.GetComponentInChildren<Text>().text = GearLabels.Get(runner.Localizer, gear);
                entry.button.onClick.AddListener(() => runner.Controls.RequestGear(gear));
            }

            startButton.onClick.AddListener(runner.Controls.RequestStartEngine);
            handbrakeButton.onClick.AddListener(() => runner.Controls.Handbrake = !runner.Controls.Handbrake);
            resetButton.onClick.AddListener(() =>
            {
                touchInput.ResetPedals();
                runner.Controls.RequestReset();
            });
        }

        private void LateUpdate()
        {
            var current = runner.Car.State.Gear.Kind;
            foreach (var entry in gearButtons)
                Highlight(entry.button, entry.kind == current);
            Highlight(handbrakeButton, runner.Controls.Handbrake);
        }

        // Seçili düğme: amber zemin, koyu yazı (okunurluk).
        private void Highlight(Button button, bool active)
        {
            button.image.color = active ? activeColor : normalColor;
            button.GetComponentInChildren<Text>().color = active ? normalColor : Color.white;
        }

        // Geçici kontrollerde tek ileri vites var (park manevrası).
        private static GearPosition ToGear(GearKind kind)
        {
            switch (kind)
            {
                case GearKind.Park: return GearPosition.Park;
                case GearKind.Reverse: return GearPosition.Reverse;
                case GearKind.Drive: return GearPosition.Drive;
                case GearKind.Forward: return GearPosition.Forward(1);
                default: return GearPosition.Neutral;
            }
        }
    }
}
