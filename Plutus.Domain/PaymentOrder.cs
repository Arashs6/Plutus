namespace Plutus.Domain;

public class PaymentOrder
{
    public PaymentOrderId Id { get; private set; }
    public SellerId SellerId { get; private set; }
    public PaymentId PaymentId { get; private set; }
    public Money Money { get; private set; }
    public DateTimeOffset CreateDate { get; private init; }
    public PaymentState Status { get; private set; }

    private PaymentOrder()
    {
    }

    public PaymentOrder(SellerId sellerId, PaymentId paymentId, Money money)
    {
        DomainException.ThrowIf(sellerId.Value == Guid.Empty, "sellerId is empty");
        DomainException.ThrowIf(paymentId.Value == Guid.Empty, "paymentId is empty");
        DomainException.ThrowIfNull(money, "Money can not be null")
            .EnsurePositiveFor<PaymentOrder>();
        SellerId = sellerId;
        PaymentId = paymentId;
        Money = money;
        CreateDate = TimeProvider.System.GetUtcNow();
        Status = new DraftState();
        Id = PaymentOrderId.New();
    }
}

public readonly record struct PaymentOrderId : IEntityId<Guid, PaymentOrderId>
{
    public Guid Value { get; }

    private PaymentOrderId(Guid value)
    {
        DomainException.ThrowIf(value == Guid.Empty, "PaymentOrderId cannot be empty.");
        Value = value;
    }

    public static PaymentOrderId New() => new(Guid.CreateVersion7());

    public static PaymentOrderId From(Guid value) => new(value);

    public override string ToString() => Value.ToString("D");
}
