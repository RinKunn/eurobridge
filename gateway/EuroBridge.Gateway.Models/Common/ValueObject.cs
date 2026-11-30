namespace EuroBridge.Gateway.Models.Common;

public abstract class ValueObject
{
    public static bool operator ==(ValueObject? left, ValueObject? right) => Equals(left, right);

    public static bool operator !=(ValueObject? left, ValueObject? right) => !Equals(left, right);

    public override bool Equals(object? obj) =>
        obj is ValueObject other
        && GetType() == other.GetType()
        && GetEqualityComponents().SequenceEqual(other.GetEqualityComponents());

    public override int GetHashCode() =>
        GetEqualityComponents().Aggregate(0, (hash, component) => HashCode.Combine(hash, component));

    protected abstract IEnumerable<object?> GetEqualityComponents();
}
