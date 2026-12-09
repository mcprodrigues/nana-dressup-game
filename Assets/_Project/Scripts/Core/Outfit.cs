using System;
using System.Collections.Generic;

namespace NanaDressup.Core
{
    public sealed class Outfit
    {
        private readonly Dictionary<GarmentId, GarmentSpec> _worn = new Dictionary<GarmentId, GarmentSpec>();

        public IReadOnlyCollection<GarmentId> Worn => _worn.Keys;

        public bool IsWearing(GarmentId id) => _worn.ContainsKey(id);

        public OutfitChange Toggle(GarmentSpec garment)
        {
            if (garment == null)
                throw new ArgumentNullException(nameof(garment));

            if (_worn.Remove(garment.Id))
                return new OutfitChange(null, new[] { garment.Id });

            var removed = new List<GarmentId>();
            foreach (var worn in _worn.Values)
            {
                if (worn.Overlaps(garment))
                    removed.Add(worn.Id);
            }

            foreach (var id in removed)
                _worn.Remove(id);

            _worn.Add(garment.Id, garment);
            return new OutfitChange(garment.Id, removed);
        }
    }
}
