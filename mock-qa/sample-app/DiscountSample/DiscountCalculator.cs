namespace DiscountSample;

public sealed class DiscountCalculator
{
    // Intentionally incomplete: no validation for negative prices
    // or percentages outside the inclusive 0..100 range.
    public decimal CalculateFinalPrice(decimal price, decimal percentage)
    {
        var discount = price * percentage / 100m;
        return price - discount;
    }
}
