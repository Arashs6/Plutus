namespace Plutus.Domain;

public sealed record Currency
{
	public string ThreeLetterCode { get;private init; }

	private Currency(string threeLetterCode)
	{
		DomainException.ThrowIf(string.IsNullOrWhiteSpace(threeLetterCode), "Currency cannot be null or whitespace.");
		var trimmed = threeLetterCode.Trim();
		DomainException.ThrowIf(trimmed.Length != 3, "Length of three letter currency code should be three.");
		DomainException.ThrowIf(GuardAgainstInvalidInput(trimmed), "Currency code must contain only ASCII letters.");
		ThreeLetterCode = trimmed.ToUpperInvariant();
	}

	private Currency()
	{
		ThreeLetterCode = string.Empty;
	}

	public static Currency WithThreeLetterCode(string code) => new Currency(code);

	private static bool GuardAgainstInvalidInput(string threeLetterCode)
		=> threeLetterCode.Any(c => !char.IsAsciiLetter(c));

}