using EscoSeller.Application.Customers;

namespace EscoSeller.Application.Tests.Customers;

public sealed class UpdateMyProfileValidatorTests
{
    private readonly UpdateMyProfileValidator _validator = new();

    [Fact]
    public void Validate_WithNameAndPhoneWithAreaCode_IsValid()
    {
        var result = _validator.Validate(new UpdateMyProfileRequest("Ana Souza", "(41) 99999-8888"));

        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    [InlineData("Ana\tSouza")]
    [InlineData("\u202EazuoS anA")]
    public void Validate_WithMissingOrInvalidName_FailsOnTheName(string? fullName)
    {
        var result = _validator.Validate(new UpdateMyProfileRequest(fullName, "(41) 99999-8888"));

        result.Errors.Select(error => error.PropertyName).Distinct().ShouldBe([nameof(UpdateMyProfileRequest.FullName)]);
    }

    [Fact]
    public void Validate_WithNameLongerThanTheLimit_FailsOnTheName()
    {
        var result = _validator.Validate(new UpdateMyProfileRequest(new string('a', 121), "(41) 99999-8888"));

        result.Errors.Select(error => error.PropertyName).ShouldBe([nameof(UpdateMyProfileRequest.FullName)]);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("9999-8888")]
    public void Validate_WithPhoneWithoutAreaCode_FailsOnThePhone(string? phone)
    {
        var result = _validator.Validate(new UpdateMyProfileRequest("Ana Souza", phone));

        result.Errors.Select(error => error.PropertyName).ShouldBe([nameof(UpdateMyProfileRequest.Phone)]);
    }
}
