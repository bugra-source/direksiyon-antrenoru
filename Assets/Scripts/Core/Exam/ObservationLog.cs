using System.Collections.Generic;
using Ehliyet.Core.Vehicles;

namespace Ehliyet.Core.Exam
{
    /// <summary>Sürücünün bir kontrol bakışı.</summary>
    public enum Glance { LeftMirror, InteriorMirror, RightMirror, LeftShoulder, RightShoulder }

    /// <summary>Kayıttaki bir olay: bakış ya da sinyal değişimi.</summary>
    public readonly struct Observation
    {
        public Observation(float time, Glance? glance, SignalSide? signal)
        {
            Time = time;
            Glance = glance;
            Signal = signal;
        }

        /// <summary>Denemenin başından beri simülasyon süresi (s).</summary>
        public float Time { get; }
        public Glance? Glance { get; }
        public SignalSide? Signal { get; }
    }

    /// <summary>
    /// Bir denemenin bakış ve sinyal kaydı. "Şu andan beri bakıldı mı" sorusu işaretle (<see cref="Mark"/>)
    /// sorulur; böylece aynı adımda olanların sırası da korunur.
    /// </summary>
    public sealed class ObservationLog
    {
        private readonly List<Observation> _entries = new List<Observation>();

        public float Time { get; private set; }
        public SignalSide Signal { get; private set; }
        public IReadOnlyList<Observation> Entries => _entries;

        /// <summary>Şimdiki yer imi: bundan sonra kaydedilenler "beri" sayılır.</summary>
        public int Mark => _entries.Count;

        public void Advance(float dt) => Time += dt;

        public void RecordGlance(Glance glance) => _entries.Add(new Observation(Time, glance, null));

        /// <summary>Yalnız değişim kaydedilir.</summary>
        public void RecordSignal(SignalSide side)
        {
            if (side == Signal) return;
            Signal = side;
            _entries.Add(new Observation(Time, null, side));
        }

        public bool GlancedSince(Glance glance, int mark)
        {
            for (var i = System.Math.Max(0, mark); i < _entries.Count; i++)
                if (_entries[i].Glance == glance)
                    return true;
            return false;
        }

        public void Clear()
        {
            _entries.Clear();
            Time = 0f;
            Signal = SignalSide.None;
        }
    }
}
