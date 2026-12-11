namespace Plutus.Domain;

/// <summary>
/// Value object representing a non-negative monetary amount in a specific currency.
/// </summary>
public sealed record Money
{
	// Required by ORMs (e.g., EF Core) for materialization.
	private Money()
	{
		Currency = Currency.CreateDefault() ;
	}

	public Money(decimal amount, string currencyCode)
	{
		ThrowForNegativeValue(amount);
		

		Amount = amount;
		Currency = Currency.WithThreeLetterCode(currencyCode);
	}

	public decimal Amount { get; }

	public Currency Currency { get; }

	public static Money Zero(string currency) => new(0m, currency);

	public Money Add(Money money)
	{
		ThrowIfMoneyIsNull(money);
		ThrowForMismatchCurrency(money);
		
		return new Money(Amount + money.Amount, Currency.ThreeLetterCode);
	}

	public Money Subtract(Money money)
	{
		ThrowIfMoneyIsNull(money);
		ThrowForMismatchCurrency(money);

		var result = Amount - money.Amount;
		DomainException.ThrowIf(result < 0, "Result cannot be negative.");

		return new Money(result, Currency.ThreeLetterCode);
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
		DomainException.ThrowIf(amount < 0, "Amount cannot be negative.");
	}
}

public sealed record Currency
{
	public string ThreeLetterCode { get;private init; }
	public string Title { get;private init; }
	public string TwoLetterCode { get;private init; }

	private Currency(string threeLetterCode)
	{
		DomainException.ThrowIfNull(threeLetterCode, "Currency cannot be null or whitespace.");
		DomainException.ThrowIf(string.IsNullOrWhiteSpace(threeLetterCode), "Currency cannot be null or whitespace.");
		ThreeLetterCode = threeLetterCode.Trim().ToUpper();
	}

	private Currency()
	{
		
	}

	public static Currency CreateDefault()=> new Currency();
	public static Currency WithThreeLetterCode(string code) => new Currency(code);
	

}

