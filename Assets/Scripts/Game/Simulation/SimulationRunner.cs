using System;
using Ehliyet.Core.Assist;
using Ehliyet.Core.Localization;
using Ehliyet.Core.Maneuvers;
using Ehliyet.Core.Vehicles;
using Ehliyet.Core.World;
using Ehliyet.Game.Inputs;
using Ehliyet.Game.Maneuvers;
using Ehliyet.Game.Settings;
using UnityEngine;

namespace Ehliyet.Game.Simulation
{
    /// <summary>
    /// Veriyi yükler, Core dünyasını kurar ve sabit adımla (50 Hz) ilerletir.
    /// Çizim fizikten bağımsız: <see cref="RenderPose"/> son iki adım arasında ara değerlenir.
    /// Kamera ve görünüm bu sınıfı yalnız okur; sürüş kodu kameradan habersizdir.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public sealed class SimulationRunner : MonoBehaviour
    {
        [Header("Veri (TextAsset)")]
        [SerializeField] private TextAsset manualVehicleJson;
        [SerializeField] private TextAsset automaticVehicleJson;
        [SerializeField] private TextAsset localizationJson;

        [Header("Manevra")]
        [SerializeField] private ManeuverScene scene;

        [Header("Ayarlar")]
        [SerializeField] private TransmissionType transmission = TransmissionType.Manual;
        [SerializeField] private PerformanceSettings performance;
        [Tooltip("Sahnenin kolay şeması yerine tüm pedallar. Menü gelene kadar yalnız buradan açılır.")]
        [SerializeField] private bool fullControl;

        [Header("Gövde sallanması (yalnız görsel)")]
        [Tooltip("1 m/s² ivmede gövde yunuslaması (derece).")]
        [SerializeField] private float pitchPerAcceleration = 1.1f;
        [Tooltip("Süspansiyonun salınım frekansı (Hz).")]
        [SerializeField] private float pitchFrequency = 2.2f;
        [SerializeField] private float pitchDamping = 0.25f;
        [SerializeField] private float maxPitch = 6f;
        [Tooltip("Stop sarsıntısı: ilk salınımın genliği (derece), süresi (s) ve sönmesi (s).")]
        [SerializeField] private float stallShake = 2.5f;
        [SerializeField] private float stallShakePeriod = 0.13f;
        [SerializeField] private float stallShakeDecay = 0.2f;

        private IDriveAssist _assist;
        private BodyPitchModel _bodyPitch;
        private StallShudderModel _stallShudder;

        private IDriverInputSource[] _sources;
        private VehiclePose _previousPose;
        private VehiclePose _currentPose;
        private float _accumulator;

        /// <summary>Etkin kontrol şeması: manevra verisindeki; <c>fullControl</c> açıksa pedallar.</summary>
        public ControlScheme Scheme { get; private set; }

        public VehicleDefinition Vehicle { get; private set; }
        public ManeuverScene Scene => scene;
        public ManeuverDefinition Maneuver => scene.Definition;
        public Car Car { get; private set; }
        public DrivingWorld World { get; private set; }
        public ILocalizer Localizer { get; private set; }
        public DriverControls Controls { get; } = new DriverControls();

        /// <summary>Çizim için ara değerlenmiş konum.</summary>
        public VehiclePose RenderPose { get; private set; }

        /// <summary>Gövdenin o anki yunuslaması (rad, burun yukarı pozitif); yalnız çizim için.</summary>
        public float BodyPitch => _bodyPitch.Pitch + _stallShudder.Offset;

        /// <summary>Yardımcı şu an marşa basıyor (ses için).</summary>
        public bool IsCranking => _assist is HillDriveAssist hill && hill.IsCranking;

        /// <summary>Bir simülasyon adımında araç olayı oluştuğunda (ses, ipucu, HUD).</summary>
        public event Action<VehicleEvents> VehicleEventsRaised;

        /// <summary>Araç başlangıca döndürüldüğünde (HUD, görünüm sıfırlama).</summary>
        public event Action WasReset;

        private void Awake()
        {
            Application.targetFrameRate = performance.targetFrameRate;

            var maneuver = scene.Load();
            Scheme = fullControl ? ControlScheme.Pedals : maneuver.ControlScheme;
            var assisted = Scheme != ControlScheme.Pedals;

            // Kolay şemada aktarma tipini sahne belirler; vites seçimi yalnız tam kontrolde geçerli.
            var type = assisted ? scene.AssistTransmission : transmission;
            var vehicleJson = type == TransmissionType.Automatic ? automaticVehicleJson : manualVehicleJson;
            Vehicle = VehicleDefinitionLoader.Load(vehicleJson.text, vehicleJson.name);
            _assist = assisted ? scene.CreateAssist() : null;
            Localizer = JsonLocalizer.Load(localizationJson.text, localizationJson.name);
            var obstacles = scene.Build(Vehicle.Body);
            Car = new Car(Vehicle, scene.Road);
            World = new DrivingWorld(Car, obstacles);
            _bodyPitch = new BodyPitchModel(pitchPerAcceleration * Mathf.Deg2Rad, pitchFrequency, pitchDamping,
                maxPitch * Mathf.Deg2Rad);
            _stallShudder = new StallShudderModel(stallShake * Mathf.Deg2Rad, stallShakePeriod, stallShakeDecay);
            _sources = GetComponents<IDriverInputSource>();
            ResetToStart();
        }

        public void ResetToStart()
        {
            Controls.Clear();
            _assist?.Reset();
            World.Teleport(scene.StartPose);
            scene.OnReset();
            scene.Ledger.Reset();
            _bodyPitch.Reset();
            _stallShudder.Reset();
            _previousPose = _currentPose = RenderPose = Car.State.Pose;
            _accumulator = 0f;
            WasReset?.Invoke();
        }

        private void Update()
        {
            var delta = Mathf.Min(Time.deltaTime, performance.maxFrameDelta);
            foreach (var source in _sources)
                source.Poll(delta, Controls);

            if (Controls.ConsumeReset())
            {
                ResetToStart();
                return;
            }

            var step = performance.fixedStep;
            _accumulator += delta;
            while (_accumulator >= step)
            {
                _accumulator -= step;
                _previousPose = _currentPose;
                var inputs = Controls.ConsumeForStep();
                if (_assist != null)
                    inputs = _assist.Compute(step, Command(), inputs.Steer, Car.State);
                var speed = Car.State.Speed;
                World.Step(step, inputs);
                if (World.ContactsBegan.Count > 0) scene.OnContacts(World.ContactsBegan);
                _bodyPitch.Step(step, (Car.State.Speed - speed) / step);
                if (Car.State.Has(VehicleEvents.Stalled)) _stallShudder.Start();
                _stallShudder.Step(step);
                scene.OnStep(step, Car.State, inputs);
                scene.SyncLedger();
                _currentPose = Car.State.Pose;
                if (Car.State.Events != VehicleEvents.None)
                    VehicleEventsRaised?.Invoke(Car.State.Events);
            }

            RenderPose = Interpolate(_previousPose, _currentPose, _accumulator / step);
        }

        private AssistCommand Command() => Scheme == ControlScheme.Hill
            ? AssistCommand.Hill(Controls.HillClutch, Controls.HillGas, Controls.HillBrake)
            : AssistCommand.Creep(Controls.Move);

        private static VehiclePose Interpolate(VehiclePose a, VehiclePose b, float t)
        {
            var position = System.Numerics.Vector2.Lerp(a.RearAxle, b.RearAxle, t);
            var heading = a.Heading + BicycleModel.WrapAngle(b.Heading - a.Heading) * t;
            return new VehiclePose(position, heading);
        }
    }
}
