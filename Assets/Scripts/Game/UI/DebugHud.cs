using Ehliyet.Core.Common;
using Ehliyet.Core.Vehicles;
using Ehliyet.Core.World;
using Ehliyet.Game.Simulation;
using UnityEngine;
using UnityEngine.UI;

namespace Ehliyet.Game.UI
{
    /// <summary>Geçici gösterge: manevra adı, hız, devir, vites, fps ve uyarı satırı.</summary>
    public sealed class DebugHud : MonoBehaviour
    {
        [SerializeField] private SimulationRunner runner;
        [SerializeField] private Text titleText;
        [SerializeField] private Text statusText;
        [SerializeField] private Text messageText;
        [SerializeField] private Text fpsText;

        [Tooltip("Geçici uyarının ekranda kalma süresi (s).")]
        [SerializeField] private float messageSeconds = 2.5f;
        [Tooltip("fps ortalamasının yenilenme aralığı (s).")]
        [SerializeField] private float fpsInterval = 0.5f;

        private string _transientKey;
        private float _transientLeft;
        private bool _stalled;
        private int _frames;
        private float _frameTime;

        private void Start()
        {
            titleText.text = runner.Localizer.Get(runner.Maneuver.NameKey);
            runner.VehicleEventsRaised += OnVehicleEvents;
            runner.WasReset += OnReset;
        }

        private void OnDestroy()
        {
            if (runner == null) return;
            runner.VehicleEventsRaised -= OnVehicleEvents;
            runner.WasReset -= OnReset;
        }

        private void LateUpdate()
        {
            UpdateStatus();
            UpdateMessage();
            UpdateFps();
        }

        private void OnVehicleEvents(VehicleEvents events)
        {
            if ((events & VehicleEvents.Stalled) != 0) _stalled = true;
            if ((events & VehicleEvents.EngineStarted) != 0) _stalled = false;
            if ((events & VehicleEvents.EngineStartRejected) != 0) Show("hud.start_rejected");
            if ((events & VehicleEvents.GearRejected) != 0) Show("hud.gear_rejected");
        }

        private void OnReset()
        {
            _stalled = false;
            _transientLeft = 0f;
        }

        private void Show(string key)
        {
            _transientKey = key;
            _transientLeft = messageSeconds;
        }

        private void UpdateStatus()
        {
            var localizer = runner.Localizer;
            var state = runner.Car.State;
            var text = localizer.Format("hud.speed", Mathf.Abs(Units.MpsToKmh(state.Speed)));
            if (runner.Vehicle.Transmission == TransmissionType.Manual)
                text += "    " + localizer.Format("hud.rpm", Units.RadPerSecToRpm(state.EngineSpeed));
            text += "    " + localizer.Format("hud.gear", GearLabels.Get(localizer, state.Gear));
            statusText.text = text;
        }

        // Öncelik: temas > geçici uyarı > motor durumu.
        private void UpdateMessage()
        {
            _transientLeft -= Time.deltaTime;

            string key = null;
            var contacts = runner.World.CurrentContacts;
            if (contacts.Count > 0)
                key = contacts[0].Kind == ObstacleKind.Curb ? "contact.curb" : "contact.cone";
            else if (_transientLeft > 0f)
                key = _transientKey;
            else if (!runner.Car.State.EngineRunning)
                key = _stalled ? "hud.stalled" : "hud.engine_off";

            messageText.text = key == null ? string.Empty : runner.Localizer.Get(key);
        }

        private void UpdateFps()
        {
            _frames++;
            _frameTime += Time.unscaledDeltaTime;
            if (_frameTime < fpsInterval) return;
            fpsText.text = runner.Localizer.Format("hud.fps", _frames / _frameTime);
            _frames = 0;
            _frameTime = 0f;
        }
    }
}
