using System.Collections.Generic;
using Ehliyet.Core.Data;

namespace Ehliyet.Core.Modes
{
    public sealed class DrivingModeCatalog
    {
        public DrivingModeCatalog(IReadOnlyList<DrivingMode> modes, string defaultId)
        {
            Modes = modes;
            Default = Find(defaultId);
        }

        /// <summary>Menüdeki sırayla.</summary>
        public IReadOnlyList<DrivingMode> Modes { get; }

        /// <summary>Sahne doğrudan açıldığında (menüden geçilmediğinde) kullanılan mod.</summary>
        public DrivingMode Default { get; }

        public DrivingMode Find(string id)
        {
            foreach (var mode in Modes)
                if (mode.Id == id)
                    return mode;
            throw new DataException($"modes: unknown mode '{id}'.");
        }
    }
}
