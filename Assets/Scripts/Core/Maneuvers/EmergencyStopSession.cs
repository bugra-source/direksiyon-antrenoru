using System;
using System.Collections.Generic;
using Ehliyet.Core.Exam;
using Ehliyet.Core.Vehicles;

namespace Ehliyet.Core.Maneuvers
{
    public enum EmergencyPhase
    {
        /// <summary>Tetik hızına çıkılıyor; hızda alınan yol "DUR!" mesafesine ulaşınca işaret verilir.</summary>
        Approach,
        /// <summary>"DUR!" verildi; sürücü frenleyip duracak.</summary>
        Signaled,
        /// <summary>Durdu; kalkış kontrolleri ve kalkış bekleniyor.</summary>
        Stopped,
        Passed,
        Failed
    }

    public enum EmergencyFailure
    {
        None,
        /// <summary>Frene basıldıktan sonra sınırdan uzun yol gitti ya da frene basmadan yolun sonuna vardı.</summary>
        NotStopped,
        Stalled
    }

    /// <summary>Ani fren hatalarının kural kodları (rules.json ve dil dosyasıyla aynı).</summary>
    public static class EmergencyCodes
    {
        public const string NotStopped = "emergency.not_stopped";
        public const string Stalled = "emergency.stalled";
        public const string StartSignal = "emergency.start_signal";
        public const string StartMirrors = "emergency.start_mirrors";
        public const string Shoulder = "emergency.shoulder";

        public static string For(EmergencyFailure failure)
        {
            switch (failure)
            {
                case EmergencyFailure.NotStopped: return NotStopped;
                case EmergencyFailure.Stalled: return Stalled;
                default: throw new ArgumentOutOfRangeException(nameof(failure));
            }
        }
    }

    /// <summary>
    /// Bir ani fren denemesi: hızlan → "DUR!" → fren → dur → (kontroller) kalk. "DUR!" mesafesi tohumlu
    /// rastgeledir (testler belirlenimci; <see cref="Restart"/> aynı akıştan yeni değer çeker).
    /// Resmî ölçüt yalnız durabilmektir; tepki süresi (<see cref="ReactionTime"/>) ve durma mesafesi
    /// (<see cref="StopDistance"/>) öğretici ölçüdür. Durma mesafesi sınırı kurallardadır (B için doğrulanamadı).
    /// Duruştan sonraki kalkış kontrolleri (sinyal, aynalar, omuz) kalkış anında bir kez değerlendirilir;
    /// bakışlar duruştan sonrakiler sayılır. Eksik kontrol denemeyi bitirmez, yalnız kayda yazılır.
    /// Frene hiç basmadan duruş da duruştur (tepki süresi yok).
    /// </summary>
    public sealed class EmergencyStopSession
    {
        private readonly EmergencyStopDefinition _scene;
        private readonly EmergencyStopRules _rules;
        private readonly ObservationLog _observations;
        private readonly ObservationRequirement _start;
        private readonly Random _random;
        private readonly List<string> _log = new List<string>();
        private readonly List<string> _pending = new List<string>();

        private bool _used;
        private bool _hasPrevious;
        private float _previousDistance;
        private float _armedDistance;
        private float _brakePoint;
        private float _stopPoint;
        private int _goMark;

        /// <param name="seed">"DUR!" mesafesini çeken rastgele akışın tohumu.</param>
        public EmergencyStopSession(EmergencyStopDefinition scene, EmergencyStopRules rules,
            ObservationLog observations, int seed)
        {
            _scene = scene ?? throw new ArgumentNullException(nameof(scene));
            _rules = rules ?? throw new ArgumentNullException(nameof(rules));
            _observations = observations ?? throw new ArgumentNullException(nameof(observations));
            _random = new Random(seed);
            _start = new ObservationRequirement
            {
                Signal = scene.Checks.StartSignal,
                SignalCode = EmergencyCodes.StartSignal,
                Mirrors = scene.Checks.StartMirrors,
                MirrorsCode = EmergencyCodes.StartMirrors,
                Shoulder = scene.Checks.StartShoulder,
                ShoulderCode = EmergencyCodes.Shoulder,
            };
            Clear(null);
        }

        public EmergencyPhase Phase { get; private set; }
        public EmergencyFailure Failure { get; private set; }
        /// <summary>0 = ilk deneme.</summary>
        public int Attempt { get; private set; }
        /// <summary>Bu denemede tetik hızında alınması gereken yol (m); "DUR!" bundan sonra gelir.</summary>
        public float SignalDistance { get; private set; }
        /// <summary>Tetik hızında şimdiye dek alınan yol (m), en çok <see cref="SignalDistance"/>.</summary>
        public float ArmedDistance => Math.Min(_armedDistance, SignalDistance);
        public float TriggerSpeed => _rules.TriggerSpeed;
        public float MaxStopDistance => _rules.MaxStopDistance;
        /// <summary>"DUR!" verildi (duruş ve sonrası dahil).</summary>
        public bool SignalRaised => Phase != EmergencyPhase.Approach;
        /// <summary>"DUR!"un verildiği yer (m); işaret verilmediyse -1.</summary>
        public float SignalPoint { get; private set; }
        /// <summary>"DUR!"tan beri geçen süre (s).</summary>
        public float TimeSinceSignal { get; private set; }
        public bool HasBraked { get; private set; }
        /// <summary>"DUR!"tan frene basışa kadar (s); frene basılmadıysa 0. Öğretici ölçü.</summary>
        public float ReactionTime { get; private set; }
        /// <summary>Frene basıldığı andaki hız (m/s).</summary>
        public float BrakeSpeed { get; private set; }
        /// <summary>Frene basıldığı yerden durulan yere (ya da şimdiye) yol (m); frene basılmadıysa 0.</summary>
        public float StopDistance { get; private set; }
        /// <summary>Kalkış kontrolleri değerlendirildi.</summary>
        public bool StartChecked { get; private set; }
        /// <summary>Bakışlar bu yer iminden beri sayılır (duruş anı).</summary>
        public int GoMark => _goMark;
        /// <summary>Hata sayacı için olay kaydı (kural kodları).</summary>
        public IReadOnlyList<string> Log => _log;

        /// <summary>Durduktan sonra kalkışa hazırken henüz yapılmamış kontrollerin kodları; diğer aşamalarda boş.</summary>
        public IReadOnlyList<string> PendingChecks
        {
            get
            {
                _pending.Clear();
                if (Phase == EmergencyPhase.Stopped && !StartChecked)
                    ObservationCheck.Missing(_start, _observations, _goMark, _pending);
                return _pending;
            }
        }

        /// <summary>Süren denemeyi sayma (ör. hoca gösterimi): sonraki Restart deneme sayısını artırmaz.</summary>
        public void Discard() => _used = false;

        /// <summary>
        /// Araç başlangıca yerleştirildiğinde yeni deneme başlar.
        /// <paramref name="signalDistance"/> verilirse rastgele çekim yapılmaz (hoca gösterimi için).
        /// </summary>
        public void Restart(float? signalDistance = null)
        {
            if (_used) Attempt++;
            Clear(signalDistance);
        }

        /// <param name="state">Başlangıçta ışınlanmış aracın durumu (SignedDistance 0'dan sayar).</param>
        /// <param name="brakePressed">FREN düğmesi basılı mı.</param>
        public void Step(float dt, in VehicleState state, bool brakePressed)
        {
            _used = true;
            if (Phase == EmergencyPhase.Passed || Phase == EmergencyPhase.Failed) return;

            var distance = state.SignedDistance;
            var travelled = _hasPrevious ? Math.Max(0f, distance - _previousDistance) : 0f;
            _hasPrevious = true;
            _previousDistance = distance;

            if (state.Has(VehicleEvents.Stalled))
            {
                Fail(EmergencyFailure.Stalled);
                return;
            }

            switch (Phase)
            {
                case EmergencyPhase.Approach:
                    StepApproach(state, travelled);
                    break;
                case EmergencyPhase.Signaled:
                    StepSignaled(dt, state, brakePressed);
                    break;
                case EmergencyPhase.Stopped:
                    StepStopped(state);
                    break;
            }
        }

        private void StepApproach(in VehicleState state, float travelled)
        {
            if (state.Speed >= _rules.TriggerSpeed)
                _armedDistance += travelled;
            if (_armedDistance < SignalDistance) return;

            Phase = EmergencyPhase.Signaled;
            SignalPoint = state.SignedDistance;
            TimeSinceSignal = 0f;
        }

        private void StepSignaled(float dt, in VehicleState state, bool brakePressed)
        {
            TimeSinceSignal += dt;
            if (brakePressed && !HasBraked)
            {
                HasBraked = true;
                ReactionTime = TimeSinceSignal;
                BrakeSpeed = state.Speed;
                _brakePoint = state.SignedDistance;
            }
            if (HasBraked)
                StopDistance = Math.Max(0f, state.SignedDistance - _brakePoint);

            if (Math.Abs(state.Speed) <= _scene.StationarySpeed)
            {
                Phase = EmergencyPhase.Stopped;
                _stopPoint = state.SignedDistance;
                _goMark = _observations.Mark;
                return;
            }

            // Frene basıldıysa sınır frene basılan yerden; basılmadıysa yolun sonu.
            if (HasBraked ? StopDistance > _rules.MaxStopDistance : state.SignedDistance >= _scene.RoadLength)
                Fail(EmergencyFailure.NotStopped);
        }

        private void StepStopped(in VehicleState state)
        {
            var advanced = state.SignedDistance - _stopPoint;
            if (!StartChecked && advanced >= _scene.EarlyStartDistance)
                CheckStart();
            if (advanced >= _scene.FinishDistance)
                Phase = EmergencyPhase.Passed;
        }

        private void CheckStart()
        {
            StartChecked = true;
            ObservationCheck.Missing(_start, _observations, _goMark, _log);
        }

        private void Fail(EmergencyFailure failure)
        {
            Failure = failure;
            Phase = EmergencyPhase.Failed;
            _log.Add(EmergencyCodes.For(failure));
        }

        private void Clear(float? signalDistance)
        {
            Phase = EmergencyPhase.Approach;
            Failure = EmergencyFailure.None;
            SignalDistance = signalDistance ?? Draw();
            _armedDistance = 0f;
            SignalPoint = -1f;
            TimeSinceSignal = 0f;
            HasBraked = false;
            ReactionTime = 0f;
            BrakeSpeed = 0f;
            StopDistance = 0f;
            _brakePoint = 0f;
            _stopPoint = 0f;
            StartChecked = false;
            _goMark = 0;
            _hasPrevious = false;
            _previousDistance = 0f;
            _used = false;
            _log.Clear();
        }

        private float Draw() =>
            _scene.SignalDistanceMin + (float)_random.NextDouble() * (_scene.SignalDistanceMax - _scene.SignalDistanceMin);
    }
}
