using System;
using System.Collections.Generic;
using Ehliyet.Core.Exam;
using Ehliyet.Core.Vehicles;

namespace Ehliyet.Core.Maneuvers
{
    public enum HillPhase
    {
        /// <summary>Yokuşta bekleme; geri sayım yalnız araç dururken işler.</summary>
        Waiting,
        /// <summary>Süre doldu, kalkılabilir.</summary>
        Go,
        Passed,
        Failed
    }

    public enum HillFailure
    {
        None,
        Rollback,
        Stalled,
        /// <summary>Bekleme bitmeden bitiş çizgisine kadar gidildi.</summary>
        EarlyStart,
        Handbrake
    }

    /// <summary>Yokuş hatalarının kural kodları (rules.json ve dil dosyasıyla aynı).</summary>
    public static class HillCodes
    {
        public const string Rollback = "hill.rollback";
        public const string Stalled = "hill.stalled";
        public const string EarlyStart = "hill.early_start";
        public const string Handbrake = "hill.handbrake";
        public const string WheelSpin = "hill.wheelspin";
        public const string Signal = "hill.signal";
        public const string StartMirrors = "hill.start_mirrors";
        public const string Shoulder = "hill.shoulder";

        public static string For(HillFailure failure)
        {
            switch (failure)
            {
                case HillFailure.Rollback: return Rollback;
                case HillFailure.Stalled: return Stalled;
                case HillFailure.EarlyStart: return EarlyStart;
                case HillFailure.Handbrake: return Handbrake;
                default: throw new ArgumentOutOfRangeException(nameof(failure));
            }
        }
    }

    /// <summary>
    /// Bir yokuş kalkış denemesi: bekle → kalk → sonuç. Süre (alıştırmada kısaltılabilir), geri kaçırma
    /// sınırı ve el freni yasağı kurallardan; mesafe eşikleri sahne verisinden. Geri kaçırma, durulan noktadan ölçülür.
    /// Kalkış kontrolleri (sinyal, aynalar, omuz) bekleme bittikten sonra, araç durduğu noktadan
    /// <see cref="HillStartDefinition.EarlyStartDistance"/> kadar ilerlediği an bir kez değerlendirilir;
    /// bakışlar bekleme bittikten sonrakiler sayılır. Eksik kontrol denemeyi bitirmez, yalnız kayda yazılır.
    /// </summary>
    public sealed class HillStartSession
    {
        private readonly HillStartDefinition _scene;
        private readonly HillStartRules _rules;
        private readonly float _waitTime;
        private float _stopPoint;
        private bool _used;
        private readonly bool _skipWaitFromStart;
        private bool _wasSpinning;
        private readonly List<string> _log = new List<string>();
        private readonly ObservationLog _observations;
        private readonly ObservationRequirement _start;
        private readonly List<string> _pending = new List<string>();
        private int _goMark;

        /// <param name="waitTime">Bekleme süresi (s); verilmezse sınav kuralındaki süre.</param>
        /// <param name="skipWaitFromStart">Bekleme ilk denemede de atlanabilir (Sınav modu).</param>
        public HillStartSession(HillStartDefinition scene, HillStartRules rules, ObservationLog observations,
            float? waitTime = null, bool skipWaitFromStart = false)
        {
            _skipWaitFromStart = skipWaitFromStart;
            _scene = scene ?? throw new ArgumentNullException(nameof(scene));
            _rules = rules ?? throw new ArgumentNullException(nameof(rules));
            _waitTime = waitTime ?? rules.WaitTime;
            _observations = observations ?? throw new ArgumentNullException(nameof(observations));
            _start = new ObservationRequirement
            {
                Signal = scene.Checks.StartSignal,
                SignalCode = HillCodes.Signal,
                Mirrors = scene.Checks.StartMirrors,
                MirrorsCode = HillCodes.StartMirrors,
                Shoulder = scene.Checks.StartShoulder,
                ShoulderCode = HillCodes.Shoulder,
            };
            Clear();
        }

        public HillPhase Phase { get; private set; }
        public HillFailure Failure { get; private set; }
        /// <summary>Kalan bekleme (s).</summary>
        public float RemainingWait { get; private set; }
        /// <summary>Bu denemedeki en uzun geri kaçırma (m).</summary>
        public float Rollback { get; private set; }
        /// <summary>Bekleme sırasında ileri gidildi ve sayım baştan başladı.</summary>
        public bool StartedEarly { get; private set; }
        /// <summary>0 = ilk deneme.</summary>
        public int Attempt { get; private set; }
        public float MaxRollback => _rules.MaxRollback;
        /// <summary>Kalkış kontrolleri değerlendirildi (araç kalktı).</summary>
        public bool StartChecked { get; private set; }
        /// <summary>Bakışlar bu yer iminden beri sayılır (beklemenin bittiği an).</summary>
        public int GoMark => _goMark;

        /// <summary>Kalkışa hazırken henüz yapılmamış kontrollerin kodları; diğer aşamalarda boş.</summary>
        public IReadOnlyList<string> PendingChecks
        {
            get
            {
                _pending.Clear();
                if (Phase == HillPhase.Go && !StartChecked)
                    ObservationCheck.Missing(_start, _observations, _goMark, _pending);
                return _pending;
            }
        }
        /// <summary>Hata sayacı için olay kaydı (kural kodları).</summary>
        public IReadOnlyList<string> Log => _log;
        /// <summary>Bu denemedeki son patinajdan beri geçen süre (s); hiç olmadıysa sonsuz. Yalnız hoca uyarısı.</summary>
        public float TimeSinceWheelSpin { get; private set; }

        /// <summary>
        /// Tekrar denemelerde bekleme atlanabilir; ilk denemede kural olduğu gibi uygulanır
        /// (modda <c>skipWaitFromStart</c> açıksa ilk denemede de atlanabilir).
        /// </summary>
        public bool CanSkipWait => Phase == HillPhase.Waiting && (Attempt > 0 || _skipWaitFromStart);

        public void SkipWait()
        {
            if (!CanSkipWait) return;
            RemainingWait = 0f;
            BeginGo();
        }

        /// <summary>Süren denemeyi sayma (ör. hoca gösterimi): sonraki Restart deneme sayısını artırmaz.</summary>
        public void Discard() => _used = false;

        /// <summary>Araç başlangıca yerleştirildiğinde yeni deneme başlar.</summary>
        public void Restart()
        {
            if (_used) Attempt++;
            Clear();
        }

        /// <param name="state">Başlangıçta ışınlanmış aracın durumu (SignedDistance 0'dan sayar).</param>
        public void Step(float dt, in VehicleState state, bool handbrake)
        {
            _used = true;
            TimeSinceWheelSpin = state.Has(VehicleEvents.WheelSpinStarted) || state.WheelSpinning
                ? 0f
                : TimeSinceWheelSpin + dt;
            if (Phase == HillPhase.Passed || Phase == HillPhase.Failed) return;
            var spinStarted = state.Has(VehicleEvents.WheelSpinStarted);
            // Aynı patinaj içindeki titreşimli yeniden tutunmalar tek kayıt.
            if (spinStarted && !_wasSpinning) _log.Add(HillCodes.WheelSpin);
            _wasSpinning = state.WheelSpinning;

            if (handbrake && _rules.HandbrakeForbidden)
            {
                Fail(HillFailure.Handbrake);
                return;
            }
            if (state.Has(VehicleEvents.Stalled))
            {
                Fail(HillFailure.Stalled);
                return;
            }

            Rollback = Math.Max(Rollback, _stopPoint - state.SignedDistance);
            if (Rollback > _rules.MaxRollback)
            {
                Fail(HillFailure.Rollback);
                return;
            }

            var advanced = state.SignedDistance - _stopPoint;
            if (Phase == HillPhase.Go)
            {
                if (!StartChecked && advanced >= _scene.EarlyStartDistance)
                    CheckStart();
                if (advanced >= _scene.FinishDistance)
                    Phase = HillPhase.Passed;
                return;
            }

            StepWaiting(dt, state, advanced);
        }

        private void StepWaiting(float dt, in VehicleState state, float advanced)
        {
            if (advanced >= _scene.FinishDistance)
            {
                Fail(HillFailure.EarlyStart);
                return;
            }

            if (advanced > _scene.EarlyStartDistance)
            {
                StartedEarly = true;
                RemainingWait = _waitTime;
                // Yeniden durduğu yer yeni ölçüm noktası.
                if (Math.Abs(state.Speed) <= _scene.StationarySpeed)
                    _stopPoint = state.SignedDistance;
                return;
            }

            if (Math.Abs(state.Speed) > _scene.StationarySpeed) return;

            RemainingWait = Math.Max(0f, RemainingWait - dt);
            if (RemainingWait <= 0f)
                BeginGo();
        }

        private void BeginGo()
        {
            StartedEarly = false;
            Phase = HillPhase.Go;
            _goMark = _observations.Mark;
        }

        private void CheckStart()
        {
            StartChecked = true;
            ObservationCheck.Missing(_start, _observations, _goMark, _log);
        }

        private void Fail(HillFailure failure)
        {
            Failure = failure;
            Phase = HillPhase.Failed;
            _log.Add(HillCodes.For(failure));
        }

        private void Clear()
        {
            Phase = HillPhase.Waiting;
            Failure = HillFailure.None;
            RemainingWait = _waitTime;
            Rollback = 0f;
            StartedEarly = false;
            TimeSinceWheelSpin = float.PositiveInfinity;
            _stopPoint = 0f;
            _used = false;
            _wasSpinning = false;
            StartChecked = false;
            _goMark = 0;
            _log.Clear();
        }
    }
}
