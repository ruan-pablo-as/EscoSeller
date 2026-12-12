using EscoSeller.Domain.Customers;

namespace EscoSeller.Domain.Tests.Customers;

public sealed class CustomerPhoneTests
{
    [Theory]
    [InlineData("(41) 99999-8888", "5541999998888")]
    [InlineData("41 3000-0000", "554130000000")]
    [InlineData("+55 41 99999-8888", "5541999998888")]
    [InlineData("5541999998888", "5541999998888")]
    [InlineData("(041) 99999-8888", "5541999998888")]
    [InlineData("041 3000-0000", "554130000000")]
    [InlineData("0055 41 99999-8888", "5541999998888")]
    public void Normalize_KeepsDigitsWithTheCountryCode(string typedPhone, string storedPhone)
    {
        var normalized = CustomerPhone.Normalize(typedPhone);

        normalized.ShouldBe(storedPhone);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("99999-8888")]
    [InlineData("12345678901234")]
    [InlineData("telefone")]
    [InlineData("+44 1234 567890")]
    public void Normalize_WithoutAreaCodeTooLongOrForeign_ReturnsNull(string? typedPhone)
    {
        var normalized = CustomerPhone.Normalize(typedPhone);

        normalized.ShouldBeNull();
    }
}
