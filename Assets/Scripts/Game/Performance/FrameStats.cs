using System;
using System.Collections.Generic;

namespace Ehliyet.Game.Performance
{
    /// <summary>
    /// Bir ölçüm aralığının kare süreleri: ortalama fps, en kötü 1 saniyelik fps ve %99 kare süresi.
    /// </summary>
    public sealed class FrameStats
    {
        private readonly List<float> _frames = new List<float>();
        private float _total;
        private float _windowTime;
        private int _windowFrames;
        private float _worst = float.MaxValue;

        public float AverageFps => _total > 0f ? _frames.Count / _total : 0f;

        /// <summary>Art arda gelen 1 saniyelik dilimlerin en yavaşı.</summary>
        public float WorstSecondFps => _worst < float.MaxValue ? _worst : AverageFps;

        public float Percentile99Ms
        {
            get
            {
                if (_frames.Count == 0) return 0f;
                var sorted = _frames.ToArray();
                Array.Sort(sorted);
                var index = (int)Math.Ceiling(sorted.Length * 0.99) - 1;
                return sorted[index] * 1000f;
            }
        }

        public void Add(float frameSeconds)
        {
            _frames.Add(frameSeconds);
            _total += frameSeconds;
            _windowTime += frameSeconds;
            _windowFrames++;
            // Kayan nokta birikimi yüzünden tam 1 s'lik dilim bir kare uzamasın.
            if (_windowTime < 0.999f) return;
            _worst = Math.Min(_worst, _windowFrames / _windowTime);
            _windowTime = 0f;
            _windowFrames = 0;
        }

        public void Reset()
        {
            _frames.Clear();
            _total = 0f;
            _windowTime = 0f;
            _windowFrames = 0;
            _worst = float.MaxValue;
        }
    }
}
