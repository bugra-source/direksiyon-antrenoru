namespace Ehliyet.Core.Vehicles
{
    /// <summary>Sinyal yönü.</summary>
    public enum SignalSide { None, Left, Right }

    /// <summary>
    /// Sinyal kolu (gerçek araç gibi): aynı yöne tekrar basmak kapatır, öbür yön doğrudan geçer.
    /// Direksiyon sinyal yönüne belirgin kırılınca kol "kurulur"; direksiyon ortaya dönünce (ya da öbür
    /// yana geçince) sinyal kendiliğinden kapanır. Teker açısı + sağ (Core sözleşmesi).
    /// </summary>
    public sealed class TurnSignal
    {
        private readonly SignalDefinition _definition;
        private bool _armed;
        private float _elapsed;

        public TurnSignal(SignalDefinition definition)
        {
            _definition = definition ?? throw new System.ArgumentNullException(nameof(definition));
        }

        public SignalSide Side { get; private set; }

        /// <summary>Sinyal lambası şu an yanıyor mu (yanıp sönmenin ilk yarısı).</summary>
        public bool Lit => Side != SignalSide.None && _elapsed % _definition.BlinkPeriod < _definition.BlinkPeriod * 0.5f;

        public void Toggle(SignalSide side) => Set(Side == side ? SignalSide.None : side);

        /// <summary>Kolu verilen konuma getirir (None = kapat); zaten oradaysa dokunmaz.</summary>
        public void Set(SignalSide side)
        {
            if (side == Side) return;
            Side = side;
            _armed = false;
            _elapsed = 0f;
        }

        /// <returns>Sinyal bu adımda kendiliğinden kapandıysa true.</returns>
        public bool Step(float dt, float wheelAngle)
        {
            if (Side == SignalSide.None) return false;
            _elapsed += dt;

            // Sinyal yönüne doğru açı: pozitif = sinyal tarafına kırık.
            var toward = Side == SignalSide.Right ? wheelAngle : -wheelAngle;
            if (toward >= _definition.ArmWheelAngle)
            {
                _armed = true;
                return false;
            }
            if (!_armed || toward > _definition.CancelWheelAngle) return false;
            Reset();
            return true;
        }

        public void Reset()
        {
            Side = SignalSide.None;
            _armed = false;
            _elapsed = 0f;
        }
    }
}
