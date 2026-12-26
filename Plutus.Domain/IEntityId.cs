namespace Plutus.Domain;

public interface IEntityId<TValue, TSelf>
    where TValue : notnull
    where TSelf : IEntityId<TValue, TSelf>
{
    TValue Value { get; }
    static abstract TSelf New();
    static abstract TSelf From(TValue value);
}

