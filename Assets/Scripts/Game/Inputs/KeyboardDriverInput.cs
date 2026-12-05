using Ehliyet.Core.Maneuvers;
using Ehliyet.Core.Vehicles;
using Ehliyet.Game.Settings;
using Ehliyet.Game.Simulation;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Ehliyet.Game.Inputs
{
    /// <summary>Editörde deneme için klavye girdisi; tuş eşlemesi DrivingControls.inputactions'ta.</summary>
    public sealed class KeyboardDriverInput : MonoBehaviour, IDriverInputSource
    {
        [SerializeField] private InputActionAsset actions;
        [SerializeField] private InputTuning tuning;
        [SerializeField] private SimulationRunner runner;

        private InputActionMap _map;
        private InputAction _steer, _throttle, _brake, _clutch, _handbrake, _start, _center, _reset;
        private InputAction _gearForward, _gearNeutral, _gearReverse, _gearPark;

        private void Awake()
        {
            _map = actions.FindActionMap("Driving", true);
            _steer = _map.FindAction("Steer", true);
            _throttle = _map.FindAction("Throttle", true);
            _brake = _map.FindAction("Brake", true);
            _clutch = _map.FindAction("Clutch", true);
            _handbrake = _map.FindAction("Handbrake", true);
            _start = _map.FindAction("StartEngine", true);
            _center = _map.FindAction("CenterSteer", true);
            _reset = _map.FindAction("Reset", true);
            _gearForward = _map.FindAction("GearForward", true);
            _gearNeutral = _map.FindAction("GearNeutral", true);
            _gearReverse = _map.FindAction("GearReverse", true);
            _gearPark = _map.FindAction("GearPark", true);
        }

        private void OnEnable() => _map.Enable();
        private void OnDisable() => _map.Disable();

        public void Poll(float deltaTime, DriverControls controls)
        {
            var steer = _steer.ReadValue<float>();
            if (steer != 0f) controls.Steer += steer * tuning.steerRate * deltaTime;
            if (_center.WasPressedThisFrame()) controls.Steer = 0f;

            var direction = (_throttle.IsPressed() ? 1f : 0f) - (_brake.IsPressed() ? 1f : 0f);
            // Park: gaz tuşu ileri, fren tuşu geri; bırakınca dur.
            // Yokuş: tuşlar kaydırıcıyı yükseltir/indirir, bırakınca olduğu yerde kalır.
            controls.KeyboardMove = runner.Scheme == ControlScheme.Hill
                ? Mathf.Clamp01(controls.KeyboardMove + direction * tuning.keyboardHillRate * deltaTime)
                : direction;

            var pedals = controls.Keyboard;
            pedals.Throttle = Ramp(pedals.Throttle, _throttle.IsPressed() ? tuning.keyboardThrottleLimit : 0f,
                tuning.pedalRiseRate, tuning.pedalFallRate, deltaTime);
            pedals.Brake = Ramp(pedals.Brake, _brake.IsPressed() ? 1f : 0f,
                tuning.pedalRiseRate, tuning.pedalFallRate, deltaTime);
            pedals.Clutch = Ramp(pedals.Clutch, _clutch.IsPressed() ? 1f : 0f,
                tuning.clutchPressRate, tuning.clutchReleaseRate, deltaTime);
            controls.Keyboard = pedals;

            if (_handbrake.WasPressedThisFrame()) controls.Handbrake = !controls.Handbrake;
            if (_start.WasPressedThisFrame()) controls.RequestStartEngine();
            if (_reset.WasPressedThisFrame()) controls.RequestReset();

            var automatic = runner.Vehicle.Transmission == TransmissionType.Automatic;
            if (_gearForward.WasPressedThisFrame())
                controls.RequestGear(automatic ? GearPosition.Drive : GearPosition.Forward(1));
            if (_gearNeutral.WasPressedThisFrame()) controls.RequestGear(GearPosition.Neutral);
            if (_gearReverse.WasPressedThisFrame()) controls.RequestGear(GearPosition.Reverse);
            if (automatic && _gearPark.WasPressedThisFrame()) controls.RequestGear(GearPosition.Park);
        }

        private static float Ramp(float current, float target, float riseRate, float fallRate, float deltaTime)
        {
            var rate = target > current ? riseRate : fallRate;
            return Mathf.MoveTowards(current, target, rate * deltaTime);
        }
    }
}
