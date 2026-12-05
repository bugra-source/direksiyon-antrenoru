using System.Collections.Generic;
using Ehliyet.Core.Common;

namespace Ehliyet.Core.Data
{
    /// <summary>Bir birimin fiziksel boyutu; yanlış birimli veriyi yakalamak için.</summary>
    public enum Dimension
    {
        Dimensionless,
        Length,
        Area,
        Mass,
        Time,
        Angle,
        AngularSpeed,
        AngularRate,
        Speed,
        Force,
        Torque,
        Inertia,
        /// <summary>Tork / açısal hız (Nm·s/rad), ör. motor iç sürtünmesi, rölanti regülatörü kazancı.</summary>
        TorquePerAngularSpeed,
        /// <summary>Tork / açısal hız² (Nm·s²/rad²), tork konvertörü kapasite katsayısı.</summary>
        TorquePerAngularSpeedSquared,
        /// <summary>Kuvvet / hız² (N·s²/m²), hava direnci katsayısı (½·ρ·Cd·A).</summary>
        AeroDrag
    }

    /// <summary>
    /// Veri dosyasındaki birim adı → (boyut, SI çarpanı). Core içi her şey SI'dir.
    /// Çarpanlar fiziksel tanımdır (ör. 1 km/sa = 1/3,6 m/s), ayar sabiti değildir.
    /// </summary>
    public static class UnitTable
    {
        private readonly struct UnitInfo
        {
            public readonly Dimension Dimension;
            public readonly float ToSi;
            public UnitInfo(Dimension d, float toSi) { Dimension = d; ToSi = toSi; }
        }

        private static readonly Dictionary<string, UnitInfo> Units_ = new Dictionary<string, UnitInfo>
        {
            { "ratio", new UnitInfo(Dimension.Dimensionless, 1f) },
            { "m", new UnitInfo(Dimension.Length, 1f) },
            { "cm", new UnitInfo(Dimension.Length, 0.01f) },
            { "mm", new UnitInfo(Dimension.Length, 0.001f) },
            { "m2", new UnitInfo(Dimension.Area, 1f) },
            { "kg", new UnitInfo(Dimension.Mass, 1f) },
            { "s", new UnitInfo(Dimension.Time, 1f) },
            { "ms", new UnitInfo(Dimension.Time, 0.001f) },
            { "rad", new UnitInfo(Dimension.Angle, 1f) },
            { "deg", new UnitInfo(Dimension.Angle, Units.DegToRad(1f)) },
            { "rad_per_s", new UnitInfo(Dimension.AngularSpeed, 1f) },
            { "rpm", new UnitInfo(Dimension.AngularSpeed, Units.RpmToRadPerSec(1f)) },
            { "deg_per_s", new UnitInfo(Dimension.AngularRate, Units.DegToRad(1f)) },
            { "mps", new UnitInfo(Dimension.Speed, 1f) },
            { "kmh", new UnitInfo(Dimension.Speed, Units.KmhToMps(1f)) },
            { "N", new UnitInfo(Dimension.Force, 1f) },
            { "Nm", new UnitInfo(Dimension.Torque, 1f) },
            { "kgm2", new UnitInfo(Dimension.Inertia, 1f) },
            { "Nm_per_rad_s", new UnitInfo(Dimension.TorquePerAngularSpeed, 1f) },
            { "Nm_per_rpm", new UnitInfo(Dimension.TorquePerAngularSpeed, 1f / Units.RpmToRadPerSec(1f)) },
            { "Nm_s2_per_rad2", new UnitInfo(Dimension.TorquePerAngularSpeedSquared, 1f) },
            { "N_s2_per_m2", new UnitInfo(Dimension.AeroDrag, 1f) },
        };

        public static bool IsKnown(string unit) => unit != null && Units_.ContainsKey(unit);

        /// <summary>Değeri SI'ye çevirir; birim bilinmiyorsa ya da boyut uymuyorsa DataException.</summary>
        public static float ToSi(float value, string unit, Dimension expected, string path)
        {
            if (unit == null || !Units_.TryGetValue(unit, out var info))
                throw new DataException($"{path}: unknown unit '{unit}'.");
            if (info.Dimension != expected)
                throw new DataException($"{path}: unit '{unit}' is {info.Dimension}, expected {expected}.");
            return value * info.ToSi;
        }
    }
}
