using System;

namespace NanaDressup.Core
{
    public readonly struct SlotId : IEquatable<SlotId>
    {
        public string Value { get; }

        public SlotId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Slot id cannot be empty.", nameof(value));
            Value = value;
        }

        public bool Equals(SlotId other) => string.Equals(Value, other.Value, StringComparison.Ordinal);
        public override bool Equals(object obj) => obj is SlotId other && Equals(other);
        public override int GetHashCode() => Value == null ? 0 : StringComparer.Ordinal.GetHashCode(Value);
        public override string ToString() => Value;

        public static bool operator ==(SlotId a, SlotId b) => a.Equals(b);
        public static bool operator !=(SlotId a, SlotId b) => !a.Equals(b);
    }
}
