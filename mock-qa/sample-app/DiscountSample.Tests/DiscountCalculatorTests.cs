using DiscountSample;
using Xunit;

namespace DiscountSample.Tests;

public sealed class DiscountCalculatorTests
{
    private readonly DiscountCalculator _calculator = new();

    [Fact]
    public void TenPercentDiscount_ReturnsExpectedPrice() =>
        Assert.Equal(90m, _calculator.CalculateFinalPrice(100m, 10m));

    [Fact]
    public void ZeroPercent_ReturnsOriginalPrice() =>
        Assert.Equal(100m, _calculator.CalculateFinalPrice(100m, 0m));

    [Fact]
    public void OneHundredPercent_ReturnsZero() =>
        Assert.Equal(0m, _calculator.CalculateFinalPrice(100m, 100m));

    [Fact]
    public void NegativePrice_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => _calculator.CalculateFinalPrice(-10m, 10m));

    [Fact]
    public void PercentageAboveOneHundred_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => _calculator.CalculateFinalPrice(100m, 110m));

    [Fact]
    public void NegativePercentage_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => _calculator.CalculateFinalPrice(100m, -5m));
}
