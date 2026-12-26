using Microsoft.EntityFrameworkCore;
using Plutus.Domain;

namespace Plutus.Infrastructure;

public class PaymentDbContext : DbContext
{
	public DbSet<Payment> Payments { get; set; }
}