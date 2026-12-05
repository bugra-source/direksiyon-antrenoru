namespace Ehliyet.Core.Vehicles
{
    /// <summary>
    /// Manuel vites kutusu: N, R, 1..n. Vitese takmak için debriyaj yeterince basılı olmalı;
    /// hareket yönünün tersine vitese belirli hızın üstünde geçilemez. Boşa almak her zaman serbest.
    /// </summary>
    public sealed class ManualGearbox
    {
        private readonly ManualGearboxDefinition _def;

        public GearPosition Gear { get; private set; } = GearPosition.Neutral;

        public ManualGearbox(ManualGearboxDefinition def)
        {
            _def = def;
        }

        public int ForwardGearCount => _def.ForwardRatios.Length;

        public bool InGear => Gear.Kind != GearKind.Neutral;

        /// <summary>Motor devri / tekerlek devri, işaretli (R negatif, N sıfır), son dişli dahil.</summary>
        public float TotalRatio
        {
            get
            {
                switch (Gear.Kind)
                {
                    case GearKind.Forward: return _def.ForwardRatios[Gear.Index - 1] * _def.FinalDrive;
                    case GearKind.Reverse: return -_def.ReverseRatio * _def.FinalDrive;
                    default: return 0f;
                }
            }
        }

        public bool IsValid(GearPosition g) =>
            g.Kind == GearKind.Neutral || g.Kind == GearKind.Reverse ||
            (g.Kind == GearKind.Forward && g.Index >= 1 && g.Index <= ForwardGearCount);

        /// <param name="clutchPedal">0 bırakılmış .. 1 tam basılı.</param>
        /// <param name="vehicleSpeed">İşaretli hız (m/s), ileri pozitif.</param>
        public ShiftResult RequestShift(GearPosition requested, float clutchPedal, float vehicleSpeed)
        {
            if (requested == Gear) return ShiftResult.Unchanged;
            if (!IsValid(requested)) return ShiftResult.Rejected;

            if (requested.Kind != GearKind.Neutral)
            {
                if (clutchPedal < _def.ShiftMinClutchPedal) return ShiftResult.Rejected;
                if (requested.Kind == GearKind.Reverse && vehicleSpeed > _def.DirectionChangeMaxSpeed)
                    return ShiftResult.Rejected;
                if (requested.Kind == GearKind.Forward && vehicleSpeed < -_def.DirectionChangeMaxSpeed)
                    return ShiftResult.Rejected;
            }

            Gear = requested;
            return ShiftResult.Changed;
        }
    }
}
