namespace Plutus.Application.Contract;

public record CanonicalPaymentCommand
{
		
	public string Id { get; set; }
	public string PartyId { get; set; }
	public string Amount { get; set; }
	public string Currency { get; set; }
	public List<CanonicalPaymentOrderCommand> Type { get; set; }
}