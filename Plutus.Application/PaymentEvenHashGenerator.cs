using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Plutus.Domain;

namespace Plutus.Application
{
	
	internal static class PaymentEvenHashGenerator
	{
		private static readonly string DecimalFormat = "0." + new string('#', 28);
		private static string NormalizeGuid(Guid value) => value.ToString("D");

		private static readonly JsonSerializerOptions JsonOptions = new()
		{
			WriteIndented = false
		};
		public static byte[] GenerateHash(CreatePaymentEventCommand paymentCommand)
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

	public record CanonicalPaymentCommand
	{
		
		public string Id { get; set; }
		public string PartyId { get; set; }
		public string Amount { get; set; }
		public string Currency { get; set; }
		public List<CanonicalPaymentOrderCommand> Type { get; set; }
	}

	public class CanonicalPaymentOrderCommand
	{
		public Guid SellerId { get;  set; }
		public string Amount { get; set; }
	}

	public sealed record PaymentOrderItem(
		Guid SellerId,
		decimal Amount);

	public sealed record CreatePaymentEventCommand(
		string SourceClient,
		Guid ReferenceId,
		Guid PartyId,
		decimal TotalAmount,
		string Currency,
		IReadOnlyList<PaymentOrderItem> Orders);
}
