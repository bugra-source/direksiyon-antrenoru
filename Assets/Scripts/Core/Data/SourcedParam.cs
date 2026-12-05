namespace Ehliyet.Core.Data
{
    /// <summary>
    /// Okunan bir sabitin künyesi: dosyadaki yolu, ham birimi, kaynağı ve durumu.
    /// Değerin kendisi (SI'ye çevrilmiş) tanım modelinde tutulur; bu kayıt denetim/listeleme içindir.
    /// </summary>
    public sealed class SourcedParam
    {
        public string Path { get; }
        public string Unit { get; }
        public string Source { get; }
        public ParamStatus Status { get; }

        public SourcedParam(string path, string unit, string source, ParamStatus status)
        {
            Path = path;
            Unit = unit;
            Source = source;
            Status = status;
        }

        public override string ToString() => $"{Path} [{Unit}] {Status}: {Source}";
    }
}
