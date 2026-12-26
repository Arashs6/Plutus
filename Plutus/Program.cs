using Microsoft.EntityFrameworkCore;
using Plutus;
using Plutus.Application;
using Plutus.Application.Gateway;
using Plutus.Domain;
using Plutus.Infrastructure;


var builder = WebApplication.CreateBuilder(args);

var zarinpalOptions = builder.Configuration
    .GetSection(ZarinpalOptions.SectionName)
    .Get<ZarinpalOptions>() ?? new ZarinpalOptions();
builder.Services.AddDbContext<PaymentDbContext>(a=>a.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));  
builder.Services.AddSingleton(zarinpalOptions);
builder.Services.AddHttpClient<ZarinPalSandboxGateway>();
builder.Services.AddPaymentGateways(typeof(IPaymentGateway).Assembly);
builder.Services.AddControllers();
var app = builder.Build();

app.MapControllers();

app.Run();
