using Plutus;
using Plutus.Application.Gateway;
using Plutus.Domain;


var builder = WebApplication.CreateBuilder(args);

var zarinpalOptions = builder.Configuration
    .GetSection(ZarinpalOptions.SectionName)
    .Get<ZarinpalOptions>() ?? new ZarinpalOptions();

builder.Services.AddSingleton(zarinpalOptions);
builder.Services.AddHttpClient<ZarinPalSandboxGateway>();
builder.Services.AddPaymentGateways(typeof(IPaymentGateway).Assembly);
builder.Services.AddControllers();
var app = builder.Build();

app.MapControllers();

app.Run();
