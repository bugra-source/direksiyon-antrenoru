using System;

namespace Ehliyet.Core.Vehicles
{
    public enum GearKind
    {
        Neutral,
        Reverse,
        /// <summary>Manuel ileri vites; Index 1..n.</summary>
        Forward,
        /// <summary>Otomatik D.</summary>
        Drive,
        /// <summary>Otomatik P.</summary>
        Park
    }

    /// <summary>Vites kolu konumu. Manuel: N, R, 1..n. Otomatik: P, R, N, D.</summary>
    public readonly struct GearPosition : IEquatable<GearPosition>
    {
        public readonly GearKind Kind;
        /// <summary>Yalnız <see cref="GearKind.Forward"/> için 1..n; diğerlerinde 0.</summary>
        public readonly int Index;

        private GearPosition(GearKind kind, int index)
        {
            Kind = kind;
            Index = index;
        }

        public static GearPosition Neutral => new GearPosition(GearKind.Neutral, 0);
        public static GearPosition Reverse => new GearPosition(GearKind.Reverse, 0);
        public static GearPosition Drive => new GearPosition(GearKind.Drive, 0);
        public static GearPosition Park => new GearPosition(GearKind.Park, 0);
        public static GearPosition Forward(int index) => new GearPosition(GearKind.Forward, index);

        public bool Equals(GearPosition other) => Kind == other.Kind && Index == other.Index;
        public override bool Equals(object obj) => obj is GearPosition g && Equals(g);
        public override int GetHashCode() => ((int)Kind * 397) ^ Index;
        public static bool operator ==(GearPosition a, GearPosition b) => a.Equals(b);
        public static bool operator !=(GearPosition a, GearPosition b) => !a.Equals(b);

        public override string ToString() => Kind == GearKind.Forward ? Index.ToString() : Kind.ToString();
    }

    public enum ShiftResult
    {
        Unchanged,
        Changed,
        Rejected
    }
}
