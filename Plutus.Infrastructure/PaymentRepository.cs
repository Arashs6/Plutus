using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Plutus.Application;
using Plutus.Domain;

namespace Plutus.Infrastructure
{
	public sealed class PaymentRepository : IPaymentRepository
	{
		private readonly PaymentDbContext _dbContext;

		public PaymentRepository(PaymentDbContext dbContext)
		{
			_dbContext = dbContext;
		}

		public async Task AddAsync(Payment payment)
		{
			await _dbContext.AddAsync(payment);
		}

		public async Task SaveAsync()
		{
			await _dbContext.SaveChangesAsync();
		}

		public Task AddIdempotentKeyAsync(byte[] idempotentKey)
		{
			throw new NotImplementedException();
		}
	}

	public class PaymentMapping : IEntityTypeConfiguration<Payment>
	{
		public void Configure(EntityTypeBuilder<Payment> builder)
		{
			builder.Property(a => a.PaymentId)
				.HasConversion(a=> a.Value,a=>PaymentId.From(a));
			builder.OwnsMany(a => a.PaymentOrders).WithOwner();
		}
	}
}

