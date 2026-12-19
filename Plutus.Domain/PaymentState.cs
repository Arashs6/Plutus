namespace Plutus.Domain;

public abstract class PaymentState
{
	public abstract PaymentStatus PaymentStatus { get;}
	public static readonly PaymentState DraftState = new DraftState();
	public static readonly PaymentState SuccessfulState = new SuccessfulState();
	public static readonly PaymentState CanceledState = new CanceledState();
	public static readonly PaymentState PendingState = new PendingState();
	public virtual PaymentState Pay() => throw new InvalidOperationException();

	public virtual void EnsurePaymentCanOperate() => throw new InvalidOperationException();
}	