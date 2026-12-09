using System;
using System.Collections.Generic;

namespace NanaDressup.Core
{
    public sealed class OutfitChange
    {
        public static readonly OutfitChange None = new OutfitChange(null, Array.Empty<GarmentId>());

        public GarmentId? Equipped { get; }
        public IReadOnlyList<GarmentId> Removed { get; }
        public bool IsNone => Equipped == null && Removed.Count == 0;

        public OutfitChange(GarmentId? equipped, IReadOnlyList<GarmentId> removed)
        {
            Equipped = equipped;
            Removed = removed;
        }
    }
}
