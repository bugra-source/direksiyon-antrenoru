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
        /// <summary>Hoca gösteriminde oynatılan hareket komutu; yalnız sürgüde göstermek için.</summary>
        public float? ShownMove;
        /// <summary>Yokuş gösteriminde oynatılan gaz; yalnız kaydırıcıda göstermek için.</summary>
        public float? ShownGas;

        // Yokuş şeması. Debriyaj bırakıldığı yerde kalır; gaz yaylıdır; fren aç/kapa (başta basılı).
        private float _hillClutch;
        /// <summary>0 pedal tam basılı .. 1 bırakılmış.</summary>
        public float HillClutch
        {
            get => _hillClutch;
            set => _hillClutch = Mathf.Clamp01(value);
        }
        public float KeyboardGas;
        public float TouchGas;
        public float HillGas => Mathf.Clamp01(Mathf.Max(KeyboardGas, TouchGas));
        public bool HillBrake { get; set; } = true;

        // Ani fren şeması: gaz sürgüsü yokuştakiyle ortak (HillGas); FREN düğmesi basılı tutulunca etkin.
        public bool KeyboardEmergencyBrake;
        public bool TouchEmergencyBrake;
        /// <summary>Hoca gösteriminde oynatılan FREN durumu; yalnız düğmede göstermek için.</summary>
        public bool? ShownEmergencyBrake;
        public bool EmergencyBrake => ShownEmergencyBrake ?? (TouchEmergencyBrake || KeyboardEmergencyBrake);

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
            ShownMove = null;
            ShownGas = null;
            HillClutch = 0f;
            KeyboardGas = 0f;
            TouchGas = 0f;
            HillBrake = true;
            KeyboardEmergencyBrake = false;
            TouchEmergencyBrake = false;
            ShownEmergencyBrake = null;
            Handbrake = false;
            _pendingGear = null;
            _pendingStart = false;
        }
    }
}
