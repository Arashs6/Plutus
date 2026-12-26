using Plutus.Application.Contract;
using Plutus.Domain;
using Pulutus.Framework;

namespace Plutus.Application
{
	internal class PaymentCommandHandler : ICommandHandler<CreatePaymentCommand>
	{
		private readonly IPaymentRepository _paymentRepository;

		public PaymentCommandHandler(IPaymentRepository paymentRepository)
		{
			_paymentRepository = paymentRepository;
		}

		public async Task Handle(CreatePaymentCommand command)
		{
			ArgumentNullException.ThrowIfNull(command);
			ArgumentNullException.ThrowIfNull(command.Orders);

			var currency = new Currency(command.Currency);
			var amount = new Money(command.TotalAmount, currency);
			var payment = new Payment(PartyId.From(command.PartyId), amount);
			var idempotentKey = PaymentHashGenerator.GenerateHash(command);
			payment.AddPaymentOrders(CreatePaymentOrders(command, payment, currency));
			
			await _paymentRepository.AddAsync(payment);
			await _paymentRepository.AddIdempotentKeyAsync(idempotentKey);
			await _paymentRepository.SaveAsync();
		}

		private static List<PaymentOrder> CreatePaymentOrders(CreatePaymentCommand command, Payment payment,
			Currency currency)
		{
			return command.Orders.Select(a =>
				new PaymentOrder(SellerId.From(a.SellerId), payment.PaymentId, new Money(a.Amount, currency))).ToList();
		}
	}

	public interface IPaymentRepository
	{
		public Task AddAsync(Payment payment);
		public Task SaveAsync();
		public Task AddIdempotentKeyAsync(byte[] idempotentKey);
	}

}