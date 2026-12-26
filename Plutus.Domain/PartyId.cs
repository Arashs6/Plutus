namespace Plutus.Domain;

public readonly record struct PartyId : IEntityId<Guid, PartyId>
{
    public Guid Value { get; }

    private PartyId(Guid value)
    {
        DomainException.ThrowIf(value == Guid.Empty, "PartyId cannot be empty.");
        Value = value;
    }

    public static PartyId New() => new(Guid.CreateVersion7());

    public static PartyId From(Guid value) => new(value);

    public override string ToString() => Value.ToString("D");
}

