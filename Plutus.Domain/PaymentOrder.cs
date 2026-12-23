namespace Plutus.Domain;

public class PaymentOrder
{
	public Guid Id { get;private set; }
	public Guid SellerId { get;private set; }
	public Guid PaymentId { get;private set; }
	public Money Money { get;private set; }
	public DateTimeOffset CreateDate { get; private init; }
	public PaymentState Status { get;private set; }
	private PaymentOrder(){}
	public PaymentOrder(Guid sellerId, Guid paymentId, Money money)
	{
		DomainException.ThrowIf(sellerId == Guid.Empty, "sellerId is empty");
		DomainException.ThrowIf(paymentId == Guid.Empty, "paymentId is empty");
		DomainException.ThrowIfNull(money, "Money can not be null")
			.EnsurePositiveFor<PaymentOrder>();
		SellerId = sellerId;
		PaymentId = paymentId;
		Money = money;
		CreateDate = TimeProvider.System.GetUtcNow();
		Status = new DraftState();
		Id = Guid.NewGuid();
	}
}