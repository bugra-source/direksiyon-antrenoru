using System;

namespace Ehliyet.Core.Common
{
    /// <summary>
    /// Birim dönüşümleri. Core içi her şey SI'dir (m, s, rad, m/s, rad/s);
    /// derece, dev/dk ve km/sa yalnız veri girişinde ve gösterimde kullanılır.
    /// Buradaki çarpanlar fiziksel tanımdır, ayar sabiti değildir.
    /// </summary>
    public static class Units
    {
        public const float Pi = (float)Math.PI;

        public static float DegToRad(float degrees) => degrees * (Pi / 180f);
        public static float RadToDeg(float radians) => radians * (180f / Pi);

        /// <summary>Devir/dakika → rad/s.</summary>
        public static float RpmToRadPerSec(float rpm) => rpm * (2f * Pi / 60f);
        public static float RadPerSecToRpm(float radPerSec) => radPerSec * (60f / (2f * Pi));

        public static float KmhToMps(float kmh) => kmh / 3.6f;
        public static float MpsToKmh(float mps) => mps * 3.6f;

        /// <summary>Metre → santimetre (gösterim).</summary>
        public static float MToCm(float metres) => metres * 100f;
    }
}
