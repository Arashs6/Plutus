namespace Plutus.Domain;

public readonly record struct SellerId : IEntityId<Guid, SellerId>
{
    public Guid Value { get; }

    private SellerId(Guid value)
    {
        DomainException.ThrowIf(value == Guid.Empty, "SellerId cannot be empty.");
        Value = value;
    }

    public static SellerId New() => new(Guid.CreateVersion7());

    public static SellerId From(Guid value) => new(value);

    public override string ToString() => Value.ToString("D");
}

