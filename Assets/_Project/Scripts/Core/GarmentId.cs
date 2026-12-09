using System;

namespace NanaDressup.Core
{
    public readonly struct GarmentId : IEquatable<GarmentId>
    {
        public string Value { get; }

        public GarmentId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Garment id cannot be empty.", nameof(value));
            Value = value;
        }

        public bool Equals(GarmentId other) => string.Equals(Value, other.Value, StringComparison.Ordinal);
        public override bool Equals(object obj) => obj is GarmentId other && Equals(other);
        public override int GetHashCode() => Value == null ? 0 : StringComparer.Ordinal.GetHashCode(Value);
        public override string ToString() => Value;

        public static bool operator ==(GarmentId a, GarmentId b) => a.Equals(b);
        public static bool operator !=(GarmentId a, GarmentId b) => !a.Equals(b);
    }
}
