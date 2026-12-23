namespace Plutus.Application.Contract;

public sealed record PaymentOrderItem(
	Guid SellerId,
	decimal Amount);