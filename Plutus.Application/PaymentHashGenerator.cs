using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using Plutus.Application.Contract;

namespace Plutus.Application
{
	
	internal static class PaymentHashGenerator
	{
		private static readonly string DecimalFormat = "0." + new string('#', 28);
		private static string NormalizeGuid(Guid value) => value.ToString("D");

		private static readonly JsonSerializerOptions JsonOptions = new()
		{
			WriteIndented = false
		};
		public static byte[] GenerateHash(CreatePaymentCommand paymentCommand)
		{
			var request = new CanonicalPaymentCommand()
			{
				Currency = paymentCommand.Currency,
				Amount = NormalizeDecimal(paymentCommand.TotalAmount),
				PartyId = NormalizeGuid(paymentCommand.PartyId) ,
				Id = NormalizeGuid(paymentCommand.ReferenceId),
				Type = paymentCommand.Orders
					.OrderBy(a=>a.SellerId)
					.ThenBy(a=>a.Amount)
					.ThenBy(a=>a.Amount)
					.Select(a=> 
						new CanonicalPaymentOrderCommand()
						{
							Amount = NormalizeDecimal(a.Amount),
							SellerId = a.SellerId
						}).ToList()
			};

			var utf8Bytes = JsonSerializer.SerializeToUtf8Bytes(request, JsonOptions);
			var hashBytes = SHA256.HashData(utf8Bytes);

			return hashBytes;
		}

		private static string NormalizeDecimal(decimal value) =>
			(value == 0m ? 0m : value).ToString(DecimalFormat, CultureInfo.InvariantCulture);
	}
}
