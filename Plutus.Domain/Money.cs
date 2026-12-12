namespace Plutus.Domain;

public sealed record Money
{
	private Money()
	{
		Currency = null!;
	}

	public Money(decimal amount, Currency currency)
	{
		ThrowForNegativeValue(amount);
		DomainException.ThrowIfNull(currency, "currency is null");

		Amount = amount;
		Currency = currency;
	}

	public decimal Amount { get; }

	public Currency Currency { get; }

	public static Money Zero(Currency currency) => new(0m, currency);
	public bool IsPositive() => Amount > 0;

	public Money EnsurePositiveFor<TOwner>() where TOwner:class
	{
		DomainException.ThrowIf(!IsPositive(), $"{typeof(TOwner).Name} amount must be greater than zero.");
		return this;
	}

	public Money Add(Money money)
	{
		ThrowIfMoneyIsNull(money);
		ThrowForMismatchCurrency(money);
		
		return new Money(Amount + money.Amount, Currency);
	}

	public Money Subtract(Money money)
	{
		ThrowIfMoneyIsNull(money);
		ThrowForMismatchCurrency(money);

		var result = Amount - money.Amount;
		DomainException.ThrowIf(result < 0, "Result cannot be negative.");

		return new Money(result, money.Currency);
	}

	private static void ThrowIfMoneyIsNull(Money money)
	{
		DomainException.ThrowIfNull(money, "Money cannot be null.");
	}

	private void ThrowForMismatchCurrency(Money money)
	{
		DomainException.ThrowIf(money.Currency != Currency, "Currencies must match.");
	}

	private static void ThrowForNegativeValue(decimal amount)
	{
		DomainException.ThrowIf(amount < 0, "Money cannot be negative.");
	}
}