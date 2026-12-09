using System;
using System.Collections.Generic;

namespace NanaDressup.Core
{
    public sealed class GarmentSpec
    {
        private readonly HashSet<SlotId> _slots;

        public GarmentId Id { get; }
        public IReadOnlyCollection<SlotId> Slots => _slots;

        public GarmentSpec(GarmentId id, params SlotId[] slots)
        {
            if (slots == null || slots.Length == 0)
                throw new ArgumentException("A garment must occupy at least one slot.", nameof(slots));
            Id = id;
            _slots = new HashSet<SlotId>(slots);
        }

        public bool Overlaps(GarmentSpec other) => _slots.Overlaps(other._slots);
    }
}
