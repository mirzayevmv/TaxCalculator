using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TaxCalculator.Handlers;
using TaxCalculator.Policies;
using TaxCalculator.Strategies;

var builder = Host.CreateApplicationBuilder();

builder.Services.AddSingleton<TaxStrategy>(TaxPolicies.AzerbaijanTax);
builder.Services.AddTransient<CarTaxCalculatorHandler>();

using var host = builder.Build();

var processor = host.Services.GetRequiredService<CarTaxCalculatorHandler>();
processor.Run("Tayota Camry", 1.5, 30000);
