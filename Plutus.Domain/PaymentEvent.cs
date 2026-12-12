using System.Collections.ObjectModel;

namespace Plutus.Domain;

public class PaymentEvent
{
	private readonly List<PaymentOrder> _paymentOrders = [];
	public Guid Id { get;private init; }
	public Guid PartyId { get;private set; }
	public Money Money { get;private set; }
	public DateTimeOffset CreateDate { get;private init; }
	public PaymentStatus Status { get;private set; }
	public IReadOnlyList<PaymentOrder> PaymentOrders => _paymentOrders.AsReadOnly();
	private PaymentEvent(){}
	public PaymentEvent(Guid partyId, Money money)
	{
		DomainException.ThrowIfNull(money, "Money can not be null")
			.EnsurePositiveFor<PaymentEvent>();
		
		DomainException.ThrowIf(partyId == Guid.Empty,"partyId == Guid.Empty");
		Id = Guid.NewGuid();
		PartyId = partyId;
		Money = money;
		CreateDate = TimeProvider.System.GetUtcNow();
		Status = PaymentStatus.Draft;
	}

	public void AddPaymentOrder(PaymentOrder paymentOrder)
	{
		DomainException.ThrowIfNull(paymentOrder, "Payment order cannot be null.");
		_paymentOrders.Add(paymentOrder);
	}

	
}

public class PaymentOrder
{
	public Guid Id { get;private set; }
	public Guid SellerId { get;private set; }
	public Guid PaymentEventId { get;private set; }
	public Money Money { get;private set; }
	public DateTimeOffset CreateDate { get; private init; }
	public PaymentStatus Status { get;private set; }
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
		Status = PaymentStatus.Draft;
		Id = Guid.NewGuid();
	}
}


public enum PaymentStatus
{
	Draft,
	Pending,
	Processing,
	Successful,
	Cancelled
}