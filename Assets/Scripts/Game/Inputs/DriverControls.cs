using Ehliyet.Core.Vehicles;
using UnityEngine;

namespace Ehliyet.Game.Inputs
{
    public struct PedalValues
    {
        public float Throttle;
        public float Brake;
        public float Clutch;
    }

    /// <summary>
    /// Tüm girdi kaynaklarının yazdığı ortak sürücü durumu.
    /// Direksiyon ve el freni ortak; pedallarda klavye ve dokunmanın büyüğü alınır.
    /// Vites, marş ve "baştan" tek seferlik komuttur: ilk simülasyon adımında tüketilir.
    /// </summary>
    public sealed class DriverControls
    {
        private float _steer;
        private GearPosition? _pendingGear;
        private bool _pendingStart;
        private bool _pendingReset;

        /// <summary>-1 (sol) .. +1 (sağ).</summary>
        public float Steer
        {
            get => _steer;
            set => _steer = Mathf.Clamp(value, -1f, 1f);
        }

        public PedalValues Keyboard;
        public PedalValues Touch;
        public bool Handbrake { get; set; }

        /// <summary>Kolay şemadaki hareket komutu: -1 (geri) .. 0 (dur) .. +1 (ileri).</summary>
        public float KeyboardMove;
        public float TouchMove;
        public float Move => Mathf.Clamp(TouchMove != 0f ? TouchMove : KeyboardMove, -1f, 1f);

        public float Throttle => Mathf.Clamp01(Mathf.Max(Keyboard.Throttle, Touch.Throttle));
        public float Brake => Mathf.Clamp01(Mathf.Max(Keyboard.Brake, Touch.Brake));
        public float Clutch => Mathf.Clamp01(Mathf.Max(Keyboard.Clutch, Touch.Clutch));

        public void RequestGear(GearPosition gear) => _pendingGear = gear;
        public void RequestStartEngine() => _pendingStart = true;
        public void RequestReset() => _pendingReset = true;

        public bool ConsumeReset()
        {
            var value = _pendingReset;
            _pendingReset = false;
            return value;
        }

        /// <summary>Bir simülasyon adımının girdisi; tek seferlik komutlar temizlenir.</summary>
        public DriverInputs ConsumeForStep()
        {
            var inputs = new DriverInputs
            {
                Steer = Steer,
                Throttle = Throttle,
                Brake = Brake,
                ClutchPedal = Clutch,
                Handbrake = Handbrake,
                RequestedGear = _pendingGear,
                StartEngine = _pendingStart,
            };
            _pendingGear = null;
            _pendingStart = false;
            return inputs;
        }

        /// <summary>Baştan: direksiyon ortalanır, pedallar ve bekleyen komutlar sıfırlanır.</summary>
        public void Clear()
        {
            _steer = 0f;
            Keyboard = default;
            Touch = default;
            KeyboardMove = 0f;
            TouchMove = 0f;
            Handbrake = false;
            _pendingGear = null;
            _pendingStart = false;
        }
    }
}
