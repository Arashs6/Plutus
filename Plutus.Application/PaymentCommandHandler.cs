using System;
using System.Collections.Generic;
using System.Text;
using Plutus.Application.Contract;
using Plutus.Domain;
using Pulutus.Framework;

namespace Plutus.Application
{
	internal class PaymentCommandHandler : ICommandHandler<CreatePaymentCommand>
	{
		public Task Handle(CreatePaymentCommand command)
		{
			ArgumentNullException.ThrowIfNull(command);
			ArgumentNullException.ThrowIfNull(command.Orders);

			var currency = new Currency(command.Currency);
			var amount = new Money(command.TotalAmount, currency);
			var payment = new Payment(PartyId.From(command.PartyId), amount);
			
			payment.AddPaymentOrders(CreatePaymentOrders(command, payment, currency));

			return Task.CompletedTask;
		}

		private static List<PaymentOrder> CreatePaymentOrders(CreatePaymentCommand command, Payment payment, Currency currency)
		{
			return command.Orders.Select(a=>new PaymentOrder(SellerId.From(a.SellerId), payment.PaymentId, new Money(a.Amount, currency))).ToList();
		}
	}
}
