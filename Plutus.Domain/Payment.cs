using System.Collections.ObjectModel;
using System.Runtime.InteropServices;

namespace Plutus.Domain;

public class Payment
{
	private readonly List<PaymentOrder> _paymentOrders = [];
	public PaymentId PaymentId { get; private init; }
	public PartyId PartyId { get; private set; }
	public Money Money { get; private set; }
	public DateTimeOffset CreateDate { get; private init; }
	public PaymentState State { get; private set; }
	public IReadOnlyList<PaymentOrder> PaymentOrders => _paymentOrders.AsReadOnly();
	private Payment() { }
	public Payment(PartyId partyId, Money money)
	{
		DomainException.ThrowIfNull(money, "Money can not be null")
			.EnsurePositiveFor<Payment>();

		DomainException.ThrowIf(partyId.Value == Guid.Empty, "PartyId cannot be empty.");
		PaymentId = PaymentId.New();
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
		DomainException.ThrowIf(paymentOrder.Any(a => a.PaymentId != PaymentId), "Payment order should has same payment id");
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

public readonly record struct PaymentId : IEntityId<Guid, PaymentId>
{
	public Guid Value { get; }

	private PaymentId(Guid value)
	{
		DomainException.ThrowIf(value == Guid.Empty, "PaymentId cannot be empty.");
		Value = value;
	}

	public static PaymentId New() => new(Guid.CreateVersion7());

	public static PaymentId From(Guid value) => new(value);

	public override string ToString() => Value.ToString("D");
}


