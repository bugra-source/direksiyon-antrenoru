namespace Ehliyet.Core.Localization
{
    /// <summary>Anahtar → ekrandaki metin. Koda gömülü metin yok (CLAUDE.md altın kural 1).</summary>
    public interface ILocalizer
    {
        string Get(string key);
        string Format(string key, params object[] args);
    }
}
