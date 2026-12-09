namespace Ehliyet.Core.Assist
{
    /// <summary>
    /// Kolay şemaların sürücü komutu. Her yardımcı yalnız kendi alanlarını okur:
    /// park <see cref="Move"/>; yokuş <see cref="Clutch"/>, <see cref="Gas"/>, <see cref="Brake"/>;
    /// ani fren <see cref="Gas"/> (hız sürgüsü) ve <see cref="Brake"/> (FREN düğmesi).
    /// </summary>
    public readonly struct AssistCommand
    {
        /// <summary>-1 (tam geri) .. 0 (dur) .. +1 (tam ileri).</summary>
        public readonly float Move;
        /// <summary>Debriyaj kaydırıcısı: 0 pedal tam basılı .. 1 bırakılmış.</summary>
        public readonly float Clutch;
        /// <summary>Gaz kaydırıcısı: 0 boş .. 1 tam.</summary>
        public readonly float Gas;
        /// <summary>Fren basılı mı (aç/kapa düğmesi).</summary>
        public readonly bool Brake;

        private AssistCommand(float move, float clutch, float gas, bool brake)
        {
            Move = move;
            Clutch = clutch;
            Gas = gas;
            Brake = brake;
        }

        public static AssistCommand Creep(float move) => new AssistCommand(move, 0f, 0f, false);

        public static AssistCommand Emergency(float gas, bool brake) => new AssistCommand(0f, 0f, gas, brake);

        public static AssistCommand Hill(float clutch, float gas, bool brake) =>
            new AssistCommand(0f, clutch, gas, brake);
    }
}
