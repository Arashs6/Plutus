

using Pulutus.Framework;

namespace Plutus.Application.Contract;

public sealed class CreatePaymentCommand : ICommand
{
	public string SourceClient { get; init; } 
	public Guid ReferenceId { get; init; }
	public Guid PartyId { get; init; }
	public decimal TotalAmount { get; init; } 
	public string Currency { get; init; } 
	public IReadOnlyList<PaymentOrderItem> Orders { get; init; }
}