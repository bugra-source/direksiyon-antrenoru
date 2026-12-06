namespace Ehliyet.Game.Cameras
{
    /// <summary>
    /// Omuza bakmanın aç/kapa durumu: bir düğmeye dokununca o yana bakılır, aynı düğmeye tekrar
    /// dokununca öne dönülür; öbür düğmeye dokununca doğrudan o yana geçilir.
    /// Unity'ye bağımlı değil (testli).
    /// </summary>
    public sealed class ShoulderToggle
    {
        /// <summary>Şu an bakılan yan; öne bakılıyorsa null.</summary>
        public ShoulderSide? Active { get; private set; }

        public void Tap(ShoulderSide side) => Active = Active == side ? (ShoulderSide?)null : side;

        public void Clear() => Active = null;
    }
}
