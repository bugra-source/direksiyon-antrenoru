using System;
using System.Collections.Generic;
using Ehliyet.Core.Data;

namespace Ehliyet.Core.Vehicles
{
    public enum TransmissionType { Manual, Automatic }

    /// <summary>
    /// Bir taşıtın tüm sabitleri (veri dosyasından, SI birimlerinde).
    /// Kodda ayar sabiti yoktur; her şey buradan okunur.
    /// </summary>
    public sealed class VehicleDefinition
    {
        public string Id { get; init; }
        public string VehicleClass { get; init; }
        public TransmissionType Transmission { get; init; }
        public BodyDefinition Body { get; init; }
        /// <summary>Kabin ölçüleri; veride yoksa null (kabin görünümü olmayan taşıt).</summary>
        public CabinDefinition Cabin { get; init; }
        public SteeringDefinition Steering { get; init; }
        public SignalDefinition Signal { get; init; }
        public EngineDefinition Engine { get; init; }
        /// <summary>Yalnız manuelde; otomatikte null.</summary>
        public ClutchDefinition Clutch { get; init; }
        /// <summary>Yalnız manuelde; otomatikte null.</summary>
        public ManualGearboxDefinition ManualGearbox { get; init; }
        /// <summary>Yalnız otomatikte; manuelde null.</summary>
        public AutomaticGearboxDefinition AutomaticGearbox { get; init; }
        /// <summary>Çekiş sınırı (şimdilik yalnız manuelde); null ise sınırsız tutunma.</summary>
        public TyreDefinition Tyres { get; init; }
        /// <summary>Yalnız otomatikte; manuelde null.</summary>
        public TorqueConverterDefinition TorqueConverter { get; init; }
        public BrakesDefinition Brakes { get; init; }
        public ResistanceDefinition Resistance { get; init; }
        public SimulationDefinition Simulation { get; init; }
        /// <summary>Okunan her sabitin künyesi (kaynak + durum).</summary>
        public IReadOnlyList<SourcedParam> Params { get; init; } = Array.Empty<SourcedParam>();
    }

    public sealed class BodyDefinition
    {
        /// <summary>Dingil mesafesi (m).</summary>
        public float Wheelbase { get; init; }
        /// <summary>Ön dingilden ön tampona (m).</summary>
        public float FrontOverhang { get; init; }
        /// <summary>Arka dingilden arka tampona (m).</summary>
        public float RearOverhang { get; init; }
        public float Width { get; init; }
        /// <summary>Gövde yüksekliği (m); görsel ve kamera için.</summary>
        public float Height { get; init; }
        public float TrackWidth { get; init; }
        public float WheelRadius { get; init; }
        /// <summary>Lastik genişliği (m); kaldırım teması tekerden ölçülür.</summary>
        public float TyreWidth { get; init; }
        /// <summary>Yolcular dahil kütle (kg).</summary>
        public float Mass { get; init; }

        public float Length => Wheelbase + FrontOverhang + RearOverhang;
    }

    public sealed class SteeringDefinition
    {
        /// <summary>Ön teker azami açısı (rad), bisiklet modelinde ön dingil ortası.</summary>
        public float MaxWheelAngle { get; init; }
        /// <summary>Teker açısının azami değişim hızı (rad/s).</summary>
        public float WheelAngleRate { get; init; }
    }

    public sealed class SignalDefinition
    {
        /// <summary>Teker sinyal yönüne bu açıyı (rad) geçince kol kurulur.</summary>
        public float ArmWheelAngle { get; init; }
        /// <summary>Kurulu kolda teker bu açıya (rad) dönünce sinyal kapanır.</summary>
        public float CancelWheelAngle { get; init; }
        /// <summary>Bir yanıp sönme süresi (s).</summary>
        public float BlinkPeriod { get; init; }
    }

    public sealed class EngineDefinition
    {
        /// <summary>Rölanti (rad/s).</summary>
        public float IdleSpeed { get; init; }
        /// <summary>Bu devrin altına inerse motor stop eder (rad/s; yalnız manuelde).</summary>
        public float StallSpeed { get; init; }
        /// <summary>Devir kesici (rad/s).</summary>
        public float MaxSpeed { get; init; }
        /// <summary>Tam gazda tork eğrisi: (rad/s, Nm), x artan.</summary>
        public (float speed, float torque)[] TorqueCurve { get; init; }
        /// <summary>Motor + volan eylemsizliği (kg·m²).</summary>
        public float Inertia { get; init; }
        /// <summary>Sabit iç sürtünme torku (Nm).</summary>
        public float FrictionTorque { get; init; }
        /// <summary>Devirle artan iç sürtünme (Nm·s/rad).</summary>
        public float FrictionPerSpeed { get; init; }
        /// <summary>Rölanti regülatörü kazancı (Nm·s/rad).</summary>
        public float IdleGovernorGain { get; init; }
        /// <summary>Rölanti regülatörünün verebileceği azami tork (Nm).</summary>
        public float IdleGovernorMaxTorque { get; init; }
    }

    public sealed class ClutchDefinition
    {
        /// <summary>Pedal bu orandan (1 = tam basılı) aşağı inince kavrama başlar.</summary>
        public float EngagementStartPedal { get; init; }
        /// <summary>Pedal bu orana inince kavrama tamdır.</summary>
        public float FullEngagementPedal { get; init; }
        /// <summary>Tam kavramada iletilebilecek azami tork (Nm).</summary>
        public float MaxTorque { get; init; }
    }

    public sealed class ManualGearboxDefinition
    {
        /// <summary>İleri vites oranları (1., 2., …).</summary>
        public float[] ForwardRatios { get; init; }
        /// <summary>Geri vites oranı (pozitif yazılır; yön kodda).</summary>
        public float ReverseRatio { get; init; }
        public float FinalDrive { get; init; }
        /// <summary>Vites değiştirmek için debriyaj pedalının en az bu oranda basılı olması gerekir.</summary>
        public float ShiftMinClutchPedal { get; init; }
        /// <summary>Hareket yönünün tersine vitese (R ↔ ileri) bu hızın üstünde geçilemez (m/s).</summary>
        public float DirectionChangeMaxSpeed { get; init; }
    }

    public sealed class AutomaticGearboxDefinition
    {
        public float[] ForwardRatios { get; init; }
        public float ReverseRatio { get; init; }
        public float FinalDrive { get; init; }
        /// <summary>i. vitesten i+1'e geçiş hızları (m/s); uzunluk = vites sayısı − 1.</summary>
        public float[] UpshiftSpeeds { get; init; }
        /// <summary>i+1. vitesten i'ye iniş hızları (m/s); uzunluk = vites sayısı − 1.</summary>
        public float[] DownshiftSpeeds { get; init; }
        /// <summary>P, R ve D arasında bu hızın üstünde geçilemez (m/s).</summary>
        public float DirectionChangeMaxSpeed { get; init; }
    }

    public sealed class TorqueConverterDefinition
    {
        /// <summary>T = K · ω_motor · (ω_motor − ω_türbin) (Nm·s²/rad²).</summary>
        public float CapacityFactor { get; init; }
    }

    public sealed class BrakesDefinition
    {
        /// <summary>Fren pedalı tam basılıyken toplam fren kuvveti (N).</summary>
        public float MaxForce { get; init; }
        /// <summary>El freni kuvveti (N).</summary>
        public float HandbrakeForce { get; init; }
    }

    public sealed class ResistanceDefinition
    {
        /// <summary>Yuvarlanma direnci katsayısı (boyutsuz).</summary>
        public float RollingCoefficient { get; init; }
        /// <summary>½·ρ·Cd·A (N·s²/m²).</summary>
        public float AeroDrag { get; init; }
    }

    public sealed class TyreDefinition
    {
        /// <summary>Kaymadan iletilebilecek azami sürtünme katsayısı.</summary>
        public float PeakFriction { get; init; }
        /// <summary>Patinajda kalan sürtünme katsayısı.</summary>
        public float SlidingFriction { get; init; }
        /// <summary>Çeker dingile düşen ağırlık payı (0..1).</summary>
        public float DrivenAxleLoadShare { get; init; }
        /// <summary>Çeker tekerlekler ve diferansiyelin toplam eylemsizliği (kg·m²).</summary>
        public float DrivenWheelInertia { get; init; }
    }

    public sealed class SimulationDefinition
    {
        /// <summary>Step içindeki azami alt adım süresi (s).</summary>
        public float MaxSubstep { get; init; }
    }
}
