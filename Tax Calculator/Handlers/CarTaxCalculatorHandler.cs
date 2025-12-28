using TaxCalculator.Strategies;

namespace TaxCalculator.Handlers;

public class CarTaxCalculatorHandler
{
    private readonly TaxStrategy calculateTax;

    public CarTaxCalculatorHandler(TaxStrategy calculateTax)
    {
        this.calculateTax = calculateTax;
    }

    public void Run(string model, double engineSize, decimal price)
    {
        var tax = calculateTax(engineSize, price);
        Console.WriteLine($"Model: {model} | Total Price: {price + tax:C}");
    }
}