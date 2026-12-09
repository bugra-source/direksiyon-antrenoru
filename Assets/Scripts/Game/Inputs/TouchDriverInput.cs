using Ehliyet.Game.Settings;
using Ehliyet.Game.UI;
using UnityEngine;

namespace Ehliyet.Game.Inputs
{
    /// <summary>Ekrandaki sürgüleri ortak sürücü durumuna yazar (geçici kontroller).</summary>
    public sealed class TouchDriverInput : MonoBehaviour, IDriverInputSource
    {
        [SerializeField] private SteerSlider steer;
        [SerializeField] private PedalSlider throttle;
        [SerializeField] private PedalSlider brake;
        [SerializeField] private PedalSlider clutch;
        [SerializeField] private MoveSlider move;
        [Header("Yalnız yokuş sahnesinde")]
        [SerializeField] private HillSlider hillClutch;
        [SerializeField] private HillSlider hillGas;
        [SerializeField] private TapButton hillBrake;
        [Header("Yalnız ani fren sahnesinde")]
        [SerializeField] private HillSlider emergencyGas;
        [SerializeField] private HoldButton emergencyBrake;
        [SerializeField] private InputTuning tuning;

        public void Poll(float deltaTime, DriverControls controls)
        {
            if (steer.TryConsume(out var value)) controls.Steer = value;

            throttle.Tick(deltaTime, tuning.pedalFallRate);
            brake.Tick(deltaTime, tuning.pedalFallRate);
            clutch.Tick(deltaTime, tuning.clutchReleaseRate);

            controls.Touch = new PedalValues
            {
                Throttle = throttle.Value,
                Brake = brake.Value,
                Clutch = clutch.isActiveAndEnabled ? clutch.Value : 0f,
            };
            controls.TouchMove = move.isActiveAndEnabled ? move.Value : 0f;
            PollHill(controls);
            PollEmergency(controls);
            move.Draw(controls.ShownMove ?? move.Value);
            steer.Display(controls.Steer);
        }

        private void PollHill(DriverControls controls)
        {
            if (hillClutch == null) return;
            if (hillClutch.TryConsume(out var clutch)) controls.HillClutch = clutch;
            controls.TouchGas = hillGas.isActiveAndEnabled ? hillGas.Value : 0f;
            if (hillBrake.TryConsume()) controls.HillBrake = !controls.HillBrake;
            hillClutch.Display(controls.HillClutch);
            hillGas.Display(controls.ShownGas ?? controls.HillGas);
        }

        private void PollEmergency(DriverControls controls)
        {
            if (emergencyGas == null) return;
            controls.TouchGas = emergencyGas.isActiveAndEnabled ? emergencyGas.Value : 0f;
            controls.TouchEmergencyBrake = emergencyBrake.isActiveAndEnabled && emergencyBrake.IsHeld;
            emergencyGas.Display(controls.ShownGas ?? controls.HillGas);
        }

        public void ResetPedals()
        {
            throttle.ResetValue();
            brake.ResetValue();
            clutch.ResetValue();
            move.ResetValue();
            if (hillClutch != null) hillClutch.ResetValue();
            if (hillGas != null) hillGas.ResetValue();
            if (emergencyGas != null) emergencyGas.ResetValue();
        }
    }
}
