namespace Ehliyet.Core.Vehicles
{
    /// <summary>
    /// Kabin ölçüleri (saf veri). Konumlar araç eksenlerinde: ileri = arka dingilden öne,
    /// sol = orta çizgiden sola (sağ negatif), yükseklik = zeminden. Core hangi görünümün
    /// kullanıldığını bilmez; bu sayıları Game okur.
    /// </summary>
    public sealed class CabinDefinition
    {
        /// <summary>Sürücünün göz noktası.</summary>
        public CabinPoint Eye { get; init; }
        /// <summary>Simidin ortadan tam kilide tur sayısı (yalnız çizim).</summary>
        public float SteeringWheelLockTurns { get; init; }
        public MirrorDefinition LeftMirror { get; init; }
        public MirrorDefinition RightMirror { get; init; }
        public MirrorDefinition InteriorMirror { get; init; }
    }

    /// <summary>Araç üzerinde bir nokta (m).</summary>
    public readonly struct CabinPoint
    {
        public readonly float Forward;
        public readonly float Left;
        public readonly float Height;

        public CabinPoint(float forward, float left, float height)
        {
            Forward = forward;
            Left = left;
            Height = height;
        }
    }

    /// <summary>Bir ayna: yeri, geriye bakış açıları ve gösterdiği yatay açı.</summary>
    public sealed class MirrorDefinition
    {
        public CabinPoint Position { get; init; }
        /// <summary>Tam geriden dışa (araçtan uzağa) açı (rad); iç aynada 0.</summary>
        public float OutwardAngle { get; init; }
        /// <summary>Aşağı eğim (rad, pozitif = yere doğru).</summary>
        public float DownAngle { get; init; }
        /// <summary>Aynanın yatayda gösterdiği toplam açı (rad).</summary>
        public float HorizontalFov { get; init; }
    }
}
