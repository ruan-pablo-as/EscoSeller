namespace EscoSeller.Domain.Tests;

public sealed class MoneyTests
{
    [Theory]
    [InlineData(12.50, true)]
    [InlineData(0.01, true)]
    [InlineData(12.505, false)]
    [InlineData(0.001, false)]
    public void IsInWholeCents_RefusesFractionsOfACent(decimal amount, bool expected)
    {
        Money.IsInWholeCents(amount).ShouldBe(expected);
    }
}
