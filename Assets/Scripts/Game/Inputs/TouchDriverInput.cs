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
        [Tooltip("Yalnız yokuş sahnesinde.")]
        [SerializeField] private HillSlider hill;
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
            controls.TouchMove = move.isActiveAndEnabled ? move.Value
                : hill != null && hill.isActiveAndEnabled ? hill.Value : 0f;
            if (hill != null) hill.Display(controls.Move);
            move.Draw();
            steer.Display(controls.Steer);
        }

        public void ResetPedals()
        {
            throttle.ResetValue();
            brake.ResetValue();
            clutch.ResetValue();
            move.ResetValue();
            if (hill != null) hill.ResetValue();
        }
    }
}
