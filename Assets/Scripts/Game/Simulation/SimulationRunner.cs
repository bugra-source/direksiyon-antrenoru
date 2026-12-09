using System;
using Ehliyet.Core.Assist;
using Ehliyet.Core.Exam;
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

        [Header("Kayıt (geliştirici)")]
        [Tooltip("Açıksa her denemenin girdileri uygulama klasörüne JSON olarak yazılır.")]
        [SerializeField] private bool saveRecordings;

        private IDriveAssist _assist;
        private readonly InputRecorder _recorder = new InputRecorder();
        private InputPlayback _playback;
        private bool _showingReplay;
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

        /// <summary>Hoca gösterimi oynuyor; sürücü girdisi yok sayılır ("Baştan" gösterimi bitirir).</summary>
        public bool IsReplaying => _playback != null;
        /// <summary>Gösterimde o anki yönergenin metin anahtarı; yoksa null.</summary>
        public string ReplayTextKey { get; private set; }

        /// <summary>Gösterim bitti, sonucu ekranda; "Baştan" ile sürücünün denemesi başlar.</summary>
        public bool ReplayEnded => _showingReplay && _playback == null;

        /// <summary>Gösterimde şu an bakılan ayna ya da omuz (yalnız görsel); yoksa null.</summary>
        public Glance? ReplayGlance { get; private set; }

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
            scene.InitSignal(Vehicle.Signal);
            var obstacles = scene.Build(Vehicle.Body);
            Car = new Car(Vehicle, scene.Road);
            World = new DrivingWorld(Car, obstacles);
            _bodyPitch = new BodyPitchModel(pitchPerAcceleration * Mathf.Deg2Rad, pitchFrequency, pitchDamping,
                maxPitch * Mathf.Deg2Rad);
            _stallShudder = new StallShudderModel(stallShake * Mathf.Deg2Rad, stallShakePeriod, stallShakeDecay);
            _sources = GetComponents<IDriverInputSource>();
            ResetToStart();
        }

        /// <summary>Aracı başa alır ve kaydı sürücü yerine oynatır. Yalnız kolay şemalarda.</summary>
        public void StartReplay(InputRecording recording)
        {
            if (Scheme == ControlScheme.Pedals || recording.VehicleId != Vehicle.Id ||
                !Mathf.Approximately(recording.Step, performance.fixedStep))
            {
                Debug.LogError("Kayıt bu sahneyle uyumlu değil (şema, taşıt ya da adım farklı).");
                return;
            }
            scene.BeginReplay();
            ResetToStart();
            // Yokuşta "Baştan" motoru çalışır bırakır; gösterim hep sıfır araçla başlar (marş dahil).
            if (Scheme == ControlScheme.Hill)
            {
                RebuildCar();
                _previousPose = _currentPose = RenderPose = Car.State.Pose;
            }
            _showingReplay = true;
            _playback = new InputPlayback(recording);
        }

        public void ResetToStart()
        {
            SaveRecording();
            _recorder.Clear();
            if (_showingReplay) scene.DiscardReplay();
            _showingReplay = false;
            _playback = null;
            ReplayTextKey = null;
            ReplayGlance = null;
            Controls.Clear();
            _assist?.Reset();
            // Parkta ve ani frende araç sıfırdan kurulur (Teleport motoru, vitesi ve direksiyonu sıfırlamaz):
            // kayıt ve gösterim hep aynı durumdan başlar, aynı sonucu verir.
            if (Scheme == ControlScheme.Creep || Scheme == ControlScheme.Emergency) RebuildCar();
            else World.Teleport(scene.StartPose);
            scene.ResetObservations();
            scene.OnReset();
            scene.Ledger.Reset();
            _bodyPitch.Reset();
            _stallShudder.Reset();
            _previousPose = _currentPose = RenderPose = Car.State.Pose;
            _accumulator = 0f;
            WasReset?.Invoke();
        }

        private void RebuildCar()
        {
            Car = new Car(Vehicle, scene.Road);
            World = new DrivingWorld(Car, World.Obstacles);
            World.Teleport(scene.StartPose);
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
                if (_playback != null)
                {
                    if (_playback.TryNext(out var segment))
                    {
                        Show(segment);
                        if (_playback.IsSegmentStart) Apply(segment);
                        ReplayGlance = segment.Glance;
                        ReplayTextKey = segment.TextKey;
                        inputs = _assist.Compute(step, ReplayCommand(segment), segment.Steer, Car.State);
                    }
                    else
                    {
                        _playback = null;
                        ReplayTextKey = null;
                        ReplayGlance = null;
                        Controls.ShownMove = null;
                        Controls.ShownGas = null;
                        Controls.ShownEmergencyBrake = null;
                        inputs = _assist.Compute(step, Command(), inputs.Steer, Car.State);
                    }
                }
                else if (_assist != null)
                {
                    var command = Command();
                    if (Scheme == ControlScheme.Creep) _recorder.Add(inputs.Steer, command.Move);
                    inputs = _assist.Compute(step, command, inputs.Steer, Car.State);
                }
                var speed = Car.State.Speed;
                World.Step(step, inputs);
                scene.StepSignal(step, Car.State.WheelAngle);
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

        private void SaveRecording()
        {
            if (!saveRecordings || !_recorder.HasMovement) return;
            // Her kayıt ayrı dosya: eskisinin üstüne yazılmaz.
            var path = System.IO.Path.Combine(Application.persistentDataPath,
                "kayit-" + DateTime.Now.ToString("yyyyMMdd-HHmmss-fff") + ".json");
            System.IO.File.WriteAllText(path, _recorder.Build(Vehicle.Id, performance.fixedStep).ToJson());
            Debug.Log("Girdi kaydı: " + path);
        }

        // Sürgüler ve fren düğmesi gösterimi izlesin.
        private void Show(InputSegment segment)
        {
            if (Scheme == ControlScheme.Hill)
            {
                Controls.HillClutch = segment.Clutch;
                Controls.HillBrake = segment.Brake;
                Controls.ShownGas = segment.Gas;
                return;
            }
            if (Scheme == ControlScheme.Emergency)
            {
                Controls.ShownGas = segment.Gas;
                Controls.ShownEmergencyBrake = segment.Brake;
                return;
            }
            Controls.Steer = segment.Steer;
            Controls.ShownMove = segment.Move;
        }

        // Gösterimin tek seferlik olayları sürücününkiyle aynı yoldan sahneye gider.
        private void Apply(InputSegment segment)
        {
            if (segment.Signal != null) scene.SetSignal(segment.Signal.Value);
            if (segment.Glance != null) scene.RecordGlance(segment.Glance.Value);
            if (segment.Finish) scene.Finish();
        }

        private AssistCommand ReplayCommand(InputSegment segment)
        {
            switch (Scheme)
            {
                case ControlScheme.Hill:
                    return AssistCommand.Hill(segment.Clutch, segment.Gas, segment.Brake);
                case ControlScheme.Emergency:
                    return AssistCommand.Emergency(segment.Gas, segment.Brake);
                default:
                    return AssistCommand.Creep(segment.Move);
            }
        }

        private AssistCommand Command()
        {
            switch (Scheme)
            {
                case ControlScheme.Hill:
                    return AssistCommand.Hill(Controls.HillClutch, Controls.HillGas, Controls.HillBrake);
                case ControlScheme.Emergency:
                    return AssistCommand.Emergency(Controls.HillGas, Controls.EmergencyBrake);
                default:
                    return AssistCommand.Creep(Controls.Move);
            }
        }

        private static VehiclePose Interpolate(VehiclePose a, VehiclePose b, float t)
        {
            var position = System.Numerics.Vector2.Lerp(a.RearAxle, b.RearAxle, t);
            var heading = a.Heading + BicycleModel.WrapAngle(b.Heading - a.Heading) * t;
            return new VehiclePose(position, heading);
        }
    }
}
