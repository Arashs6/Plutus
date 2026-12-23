namespace Plutus.Application.Contract;

public class CanonicalPaymentOrderCommand
{
	public Guid SellerId { get;  set; }
	public string Amount { get; set; }
}