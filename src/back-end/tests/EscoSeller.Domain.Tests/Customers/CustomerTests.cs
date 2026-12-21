using EscoSeller.Domain.Customers;

namespace EscoSeller.Domain.Tests.Customers;

public sealed class CustomerTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 7, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void UpdateProfile_SavesTheTrimmedNameAndTheNormalizedPhone()
    {
        var customer = NewCustomer();

        customer.UpdateProfile("  Ana Souza  ", "(41) 99999-8888", Now);

        customer.FullName.ShouldBe("Ana Souza");
        customer.Phone.ShouldBe("5541999998888");
        customer.UpdatedAt.ShouldBe(Now);
    }

    [Theory]
    [InlineData("   ", "41 99999-8888", "Informe o seu nome.")]
    [InlineData("Nome\u0007Estranho", "41 99999-8888", "O nome tem caracteres inválidos.")]
    [InlineData("\u202EazuoS anA", "41 99999-8888", "O nome tem caracteres inválidos.")]
    [InlineData("Ana Souza", "123", "Informe um telefone com DDD.")]
    public void UpdateProfile_WithInvalidData_ExplainsWhatIsWrong(string fullName, string typedPhone, string message)
    {
        var customer = NewCustomer();

        var error = Should.Throw<DomainRuleException>(() => customer.UpdateProfile(fullName, typedPhone, Now));

        error.Message.ShouldBe(message);
    }

    [Fact]
    public void UpdateProfile_WithNameTooLong_ExplainsTheLimit()
    {
        var customer = NewCustomer();
        var tooLongName = new string('a', Customer.FullNameMaxLength + 1);

        var error = Should.Throw<DomainRuleException>(() => customer.UpdateProfile(tooLongName, "41 99999-8888", Now));

        error.Message.ShouldBe("Use no máximo 120 caracteres no nome.");
    }

    [Fact]
    public void UpdateProfile_WithInvalidPhone_ChangesNothing()
    {
        var customer = NewCustomer();
        customer.UpdateProfile("Ana Souza", "41 99999-8888", Now);

        Should.Throw<DomainRuleException>(() => customer.UpdateProfile("Outro Nome", "123", Now.AddDays(1)));

        customer.FullName.ShouldBe("Ana Souza");
        customer.Phone.ShouldBe("5541999998888");
        customer.UpdatedAt.ShouldBe(Now);
    }

    // Customers are created by the database trigger (docs/04); the private constructor is the one EF Core uses.
    private static Customer NewCustomer() => (Customer)Activator.CreateInstance(typeof(Customer), nonPublic: true)!;
}
