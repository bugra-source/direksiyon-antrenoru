namespace Ehliyet.Core.Data
{
    /// <summary>Bir sabitin/kuralın doğrulanma durumu (CLAUDE.md, altın kural 9).</summary>
    public enum ParamStatus
    {
        /// <summary>Güncel resmî metinde görüldü.</summary>
        Dogrulandi,
        /// <summary>Yalnız eski resmî metinde görüldü.</summary>
        EskiMetin,
        /// <summary>Resmî olmalı ama yalnız ikincil kaynakta var ya da bulunamadı.</summary>
        Dogrulanamadi,
        /// <summary>Resmî kaynak gerektirmeyen ayar/mühendislik değeri.</summary>
        Tahmin
    }

    public static class ParamStatusParser
    {
        public static bool TryParse(string text, out ParamStatus status)
        {
            switch (text)
            {
                case "dogrulandi": status = ParamStatus.Dogrulandi; return true;
                case "eski_metin": status = ParamStatus.EskiMetin; return true;
                case "dogrulanamadi": status = ParamStatus.Dogrulanamadi; return true;
                case "tahmin": status = ParamStatus.Tahmin; return true;
                default: status = default; return false;
            }
        }
    }
}
