namespace TaxCalculator.Policies;

public static class TaxPolicies
{
    public static decimal AzerbaijanTax(double engineSize, decimal price)
        => price * (decimal)(engineSize * 0.25);
}