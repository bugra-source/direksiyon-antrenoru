using System;
using System.Collections.Generic;
using Ehliyet.Core.Data;

namespace Ehliyet.Core.Maneuvers
{
    /// <summary>Sahnenin kontrol şeması (manevra verisindeki controls.scheme).</summary>
    public enum ControlScheme
    {
        /// <summary>Tüm pedallar, vites, marş.</summary>
        Pedals,
        /// <summary>Direksiyon + tek hareket sürgüsü (park).</summary>
        Creep,
        /// <summary>Tek yokuş kaydırıcısı (debriyaj, gaz, fren birlikte).</summary>
        Hill,
        /// <summary>Gaz sürgüsü + FREN düğmesi, direksiyon yok (ani fren).</summary>
        Emergency
    }

    /// <summary>Her manevra sahnesinin ortak verisi.</summary>
    public abstract class ManeuverDefinition
    {
        public string Id { get; init; }
        /// <summary>Dil dosyasındaki ad anahtarı.</summary>
        public string NameKey { get; init; }
        public ControlScheme ControlScheme { get; init; }
        public IReadOnlyList<SourcedParam> Params { get; init; } = Array.Empty<SourcedParam>();
    }
}
