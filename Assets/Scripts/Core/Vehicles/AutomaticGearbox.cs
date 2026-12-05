using System;

namespace Ehliyet.Core.Vehicles
{
    /// <summary>
    /// Otomatik vites kutusu: kol P / R / N / D. D'de ileri vites hıza göre kendiliğinden değişir
    /// (yükseltme / düşürme hızları arasında histerezis). P, R ve D'ye geçiş belirli hızın üstünde reddedilir.
    /// </summary>
    public sealed class AutomaticGearbox
    {
        private readonly AutomaticGearboxDefinition _def;

        /// <summary>Kol konumu.</summary>
        public GearPosition Gear { get; private set; } = GearPosition.Park;

        /// <summary>D'deyken kullanılan ileri vites (1..n); D dışında 1.</summary>
        public int DriveGearIndex { get; private set; } = 1;

        public AutomaticGearbox(AutomaticGearboxDefinition def)
        {
            _def = def;
        }

        public bool IsParked => Gear.Kind == GearKind.Park;

        public float TotalRatio
        {
            get
            {
                switch (Gear.Kind)
                {
                    case GearKind.Drive: return _def.ForwardRatios[DriveGearIndex - 1] * _def.FinalDrive;
                    case GearKind.Reverse: return -_def.ReverseRatio * _def.FinalDrive;
                    default: return 0f;
                }
            }
        }

        public static bool IsValid(GearPosition g) =>
            g.Kind == GearKind.Park || g.Kind == GearKind.Reverse ||
            g.Kind == GearKind.Neutral || g.Kind == GearKind.Drive;

        /// <param name="vehicleSpeed">İşaretli hız (m/s), ileri pozitif.</param>
        public ShiftResult RequestShift(GearPosition requested, float vehicleSpeed)
        {
            if (requested == Gear) return ShiftResult.Unchanged;
            if (!IsValid(requested)) return ShiftResult.Rejected;

            var max = _def.DirectionChangeMaxSpeed;
            switch (requested.Kind)
            {
                case GearKind.Park:
                    if (Math.Abs(vehicleSpeed) > max) return ShiftResult.Rejected;
                    break;
                case GearKind.Reverse:
                    if (vehicleSpeed > max) return ShiftResult.Rejected;
                    break;
                case GearKind.Drive:
                    if (vehicleSpeed < -max) return ShiftResult.Rejected;
                    break;
            }

            Gear = requested;
            DriveGearIndex = 1;
            if (Gear.Kind == GearKind.Drive)
                UpdateAutoShift(vehicleSpeed);
            return ShiftResult.Changed;
        }

        /// <summary>D'de hıza göre vites seçer; değiştiyse true.</summary>
        public bool UpdateAutoShift(float vehicleSpeed)
        {
            if (Gear.Kind != GearKind.Drive) return false;
            var before = DriveGearIndex;
            var n = _def.ForwardRatios.Length;
            while (DriveGearIndex < n && vehicleSpeed > _def.UpshiftSpeeds[DriveGearIndex - 1])
                DriveGearIndex++;
            while (DriveGearIndex > 1 && vehicleSpeed < _def.DownshiftSpeeds[DriveGearIndex - 2])
                DriveGearIndex--;
            return DriveGearIndex != before;
        }
    }
}
