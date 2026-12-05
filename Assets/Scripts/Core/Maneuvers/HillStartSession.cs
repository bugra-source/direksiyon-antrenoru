using System;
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

    /// <summary>
    /// Bir yokuş kalkış denemesi: bekle → kalk → sonuç. Süre, geri kaçırma sınırı ve el freni yasağı
    /// kurallardan; mesafe eşikleri sahne verisinden. Geri kaçırma, durulan noktadan ölçülür.
    /// </summary>
    public sealed class HillStartSession
    {
        private readonly HillStartDefinition _scene;
        private readonly HillStartRules _rules;
        private float _stopPoint;
        private bool _used;

        public HillStartSession(HillStartDefinition scene, HillStartRules rules)
        {
            _scene = scene ?? throw new ArgumentNullException(nameof(scene));
            _rules = rules ?? throw new ArgumentNullException(nameof(rules));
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
        /// <summary>Bu denemedeki son patinajdan beri geçen süre (s); hiç olmadıysa sonsuz. Yalnız hoca uyarısı.</summary>
        public float TimeSinceWheelSpin { get; private set; }

        /// <summary>Tekrar denemelerde bekleme atlanabilir; ilk denemede kural olduğu gibi uygulanır.</summary>
        public bool CanSkipWait => Phase == HillPhase.Waiting && Attempt > 0;

        public void SkipWait()
        {
            if (!CanSkipWait) return;
            RemainingWait = 0f;
            StartedEarly = false;
            Phase = HillPhase.Go;
        }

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
                RemainingWait = _rules.WaitTime;
                // Yeniden durduğu yer yeni ölçüm noktası.
                if (Math.Abs(state.Speed) <= _scene.StationarySpeed)
                    _stopPoint = state.SignedDistance;
                return;
            }

            if (Math.Abs(state.Speed) > _scene.StationarySpeed) return;

            RemainingWait = Math.Max(0f, RemainingWait - dt);
            if (RemainingWait <= 0f)
            {
                StartedEarly = false;
                Phase = HillPhase.Go;
            }
        }

        private void Fail(HillFailure failure)
        {
            Failure = failure;
            Phase = HillPhase.Failed;
        }

        private void Clear()
        {
            Phase = HillPhase.Waiting;
            Failure = HillFailure.None;
            RemainingWait = _rules.WaitTime;
            Rollback = 0f;
            StartedEarly = false;
            TimeSinceWheelSpin = float.PositiveInfinity;
            _stopPoint = 0f;
            _used = false;
        }
    }
}
