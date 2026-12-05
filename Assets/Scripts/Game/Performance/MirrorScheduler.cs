using System;
using System.Collections.Generic;

namespace Ehliyet.Game.Performance
{
    /// <summary>
    /// Hangi aynanın bu karede çizileceği: her ayna en çok istenen sıklıkta, karede en çok sınır kadar;
    /// sırası gelenlerden en uzun süredir çizilmeyen önce.
    /// </summary>
    public sealed class MirrorScheduler
    {
        // Kayan nokta birikimi yüzünden sırası gelen kare kaçmasın.
        private const float Tolerance = 0.0005f;

        private readonly float _interval;
        private readonly int _maxPerFrame;
        private readonly float[] _waiting;
        private readonly float[] _age; // son çizimden beri geçen süre (öncelik)

        public MirrorScheduler(int mirrorCount, float refreshHz, int maxPerFrame)
        {
            _interval = 1f / Math.Max(1f, refreshHz);
            _maxPerFrame = Math.Max(1, maxPerFrame);
            _waiting = new float[mirrorCount];
            _age = new float[mirrorCount];
            for (var i = 0; i < mirrorCount; i++) _waiting[i] = _interval; // ilk karede çiz
        }

        public void Tick(float deltaTime, List<int> due)
        {
            due.Clear();
            // Takılma sonrası art arda çizim olmasın: birikme iki aralıkla sınırlı.
            for (var i = 0; i < _waiting.Length; i++)
            {
                _waiting[i] = Math.Min(_waiting[i] + deltaTime, 2f * _interval);
                _age[i] += deltaTime;
            }

            while (due.Count < _maxPerFrame)
            {
                var best = -1;
                for (var i = 0; i < _waiting.Length; i++)
                {
                    if (_waiting[i] < _interval - Tolerance || due.Contains(i)) continue;
                    if (best < 0 || _age[i] > _age[best]) best = i;
                }
                if (best < 0) break;
                due.Add(best);
            }
            foreach (var i in due)
            {
                _waiting[i] = Math.Max(0f, _waiting[i] - _interval);
                _age[i] = 0f;
            }
        }
    }
}
