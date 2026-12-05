using System;
using Ehliyet.Core.Geometry;

namespace Ehliyet.Core.Vehicles
{
    /// <summary>
    /// Ortak taşıt arayüzü. Görünümden (üstten / kabin) bağımsızdır; Game yalnız girdiyi verir ve durumu çizer.
    /// B sınıfı otomobil şimdi; motosiklet/kamyon sonra aynı arayüzle.
    /// </summary>
    public interface IVehicle
    {
        VehicleDefinition Definition { get; }
        VehicleState State { get; }

        /// <summary>Simülasyonu dt saniye ilerletir; Core uzun dt'yi kendi içinde alt adımlara böler.</summary>
        void Step(float dt, in DriverInputs inputs);

        /// <summary>Gövde dikdörtgeni (çarpışma için).</summary>
        OrientedRect GetFootprint();

        /// <summary>Teker izlerini diziye yazar (uzunluk ≥ 4); kaldırım teması için.</summary>
        void GetWheelFootprints(OrientedRect[] output);

        /// <summary>Aracı verilen konuma durağan olarak yerleştirir (sahne başlangıcı, yeniden deneme).</summary>
        void Teleport(VehiclePose pose);
    }

    /// <summary>Sürücü girdileri; Game her karede doldurur.</summary>
    public struct DriverInputs
    {
        /// <summary>−1 (tam sol) .. +1 (tam sağ).</summary>
        public float Steer;
        /// <summary>0..1.</summary>
        public float Throttle;
        /// <summary>0..1.</summary>
        public float Brake;
        /// <summary>0 bırakılmış .. 1 tam basılı (otomatikte yok sayılır).</summary>
        public float ClutchPedal;
        public bool Handbrake;
        /// <summary>İstenen vites kolu konumu; null = değiştirme. Kabul edilene kadar her adımda denenir.</summary>
        public GearPosition? RequestedGear;
        /// <summary>Marş düğmesi; basıldığı an (yükselen kenar) değerlendirilir.</summary>
        public bool StartEngine;
        /// <summary>Kontağı kapat; basıldığı an değerlendirilir.</summary>
        public bool StopEngine;
    }

    /// <summary>Bir Step içinde olan şeyler; ses, titreşim, ipucu ve puanlama okur. Her Step'te sıfırlanır.</summary>
    [Flags]
    public enum VehicleEvents
    {
        None = 0,
        EngineStarted = 1 << 0,
        EngineStartRejected = 1 << 1,
        EngineStopped = 1 << 2,
        Stalled = 1 << 3,
        GearChanged = 1 << 4,
        GearRejected = 1 << 5,
        /// <summary>Çeker tekerlekler patinaja geçti.</summary>
        WheelSpinStarted = 1 << 6,
    }

    /// <summary>Aracın anlık görüntüsü (SI).</summary>
    public readonly struct VehicleState
    {
        public readonly VehiclePose Pose;
        /// <summary>m/s, işaretli (ileri pozitif).</summary>
        public readonly float Speed;
        /// <summary>Ön teker açısı (rad), &gt; 0 sağa.</summary>
        public readonly float WheelAngle;
        /// <summary>Motor devri (rad/s).</summary>
        public readonly float EngineSpeed;
        public readonly bool EngineRunning;
        /// <summary>Vites kolu konumu.</summary>
        public readonly GearPosition Gear;
        /// <summary>Otomatikte D'deki ileri vites (1..n); manuelde 0.</summary>
        public readonly int AutomaticGearIndex;
        /// <summary>0 ayrık .. 1 tam kavramış (otomatikte 0).</summary>
        public readonly float ClutchEngagement;
        /// <summary>Son Teleport'tan beri işaretli yol (m): geri kaçırma ölçümü için.</summary>
        public readonly float SignedDistance;
        /// <summary>Aracın yönü boyunca yol eğimi.</summary>
        public readonly float Grade;
        public readonly VehicleEvents Events;
        /// <summary>Çeker tekerlekler patinajda.</summary>
        public readonly bool WheelSpinning;

        public VehicleState(VehiclePose pose, float speed, float wheelAngle, float engineSpeed, bool engineRunning,
            GearPosition gear, int automaticGearIndex, float clutchEngagement, float signedDistance, float grade,
            VehicleEvents events, bool wheelSpinning = false)
        {
            WheelSpinning = wheelSpinning;
            Pose = pose;
            Speed = speed;
            WheelAngle = wheelAngle;
            EngineSpeed = engineSpeed;
            EngineRunning = engineRunning;
            Gear = gear;
            AutomaticGearIndex = automaticGearIndex;
            ClutchEngagement = clutchEngagement;
            SignedDistance = signedDistance;
            Grade = grade;
            Events = events;
        }

        public bool Has(VehicleEvents e) => (Events & e) != 0;
    }
}
