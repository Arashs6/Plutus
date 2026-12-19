using System.Collections.ObjectModel;

namespace Plutus.Domain;

public class PaymentEvent
{
	private readonly List<PaymentOrder> _paymentOrders = [];
	public Guid Id { get; private init; }
	public Guid PartyId { get; private set; }
	public Money Money { get; private set; }
	public DateTimeOffset CreateDate { get; private init; }
	public PaymentState State { get; private set; }
	public IReadOnlyList<PaymentOrder> PaymentOrders => _paymentOrders.AsReadOnly();
	private PaymentEvent() { }
	public PaymentEvent(Guid partyId, Money money)
	{
		DomainException.ThrowIfNull(money, "Money can not be null")
			.EnsurePositiveFor<PaymentEvent>();

		DomainException.ThrowIf(partyId == Guid.Empty, "partyId == Guid.Empty");
		Id = Guid.NewGuid();
		PartyId = partyId;
		Money = money;
		CreateDate = TimeProvider.System.GetUtcNow();
		State = new DraftState();
	}

	public void AddPaymentOrders(List<PaymentOrder> paymentOrder)
	{
		State.EnsurePaymentCanOperate();
		DomainException.ThrowIfNull(paymentOrder, "Payment order cannot be null.");
		DomainException.ThrowIf(paymentOrder.Any(a => a is null), "Payment order cannot be null.");
		DomainException.ThrowIf(_paymentOrders.Count > 0, "Payment order already added.");
		DomainException.ThrowIf(paymentOrder.Any(a => a.Status.PaymentStatus != PaymentStatus.Draft), "Payment order not in draft status");
		DomainException.ThrowIf(paymentOrder.Any(a => a.Money.Currency != Money.Currency), "Currency should be equals");
		DomainException.ThrowIf(paymentOrder.GroupBy(a => a.SellerId).Count() < paymentOrder.Count, "Duplicate seller");
		DomainException.ThrowIf(paymentOrder.Sum(a => a.Money.Amount) != Money.Amount, "item amount should be equal to total amount");
		DomainException.ThrowIf(paymentOrder.Any(a => a.PaymentEventId != Id), "Payment order should has same payment event id");
		_paymentOrders.AddRange(paymentOrder);
	}

	public void Pay()
	{
		DomainException.ThrowIf(!PaymentOrders.Any(),"Payment orders are empty.");
		State = State.Pay();
	}

}

public class DraftState : PaymentState
{
	public override PaymentStatus PaymentStatus => PaymentStatus.Draft;

	public override PaymentState Pay()
	{
		
		return PendingState;
		
	}

	public override void EnsurePaymentCanOperate()
	{
	}
}

public class SuccessfulState : PaymentState
{
	public override PaymentStatus PaymentStatus => PaymentStatus.Successful;
}

public class PendingState : PaymentState
{
	public override PaymentStatus PaymentStatus => PaymentStatus.Pending;
	public override PaymentState Pay() => SuccessfulState;

}

public class CanceledState : PaymentState
{
	public override PaymentStatus PaymentStatus => PaymentStatus.Canceled;
}


