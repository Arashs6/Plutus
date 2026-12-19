namespace Plutus.Domain;

public class PaymentOrder
{
	public Guid Id { get;private set; }
	public Guid SellerId { get;private set; }
	public Guid PaymentEventId { get;private set; }
	public Money Money { get;private set; }
	public DateTimeOffset CreateDate { get; private init; }
	public PaymentState Status { get;private set; }
	private PaymentOrder(){}
	public PaymentOrder(Guid sellerId, Guid paymentEventId, Money money)
	{
		DomainException.ThrowIf(sellerId == Guid.Empty, "sellerId is empty");
		DomainException.ThrowIf(paymentEventId == Guid.Empty, "paymentEvent is empty");
		DomainException.ThrowIfNull(money, "Money can not be null")
			.EnsurePositiveFor<PaymentOrder>();
		SellerId = sellerId;
		PaymentEventId = paymentEventId;
		Money = money;
		CreateDate = TimeProvider.System.GetUtcNow();
		Status = new DraftState();
		Id = Guid.NewGuid();
	}
}