using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace EscoSeller.Infra.Data.Conventions;

/// <summary>Stores an enum as snake_case text (OrderStatus.AwaitingCustomerApproval → 'awaiting_customer_approval').</summary>
internal sealed class SnakeCaseEnumConverter<TEnum>() : ValueConverter<TEnum, string>(
    value => ToSnakeCaseText(value),
    text => FromSnakeCaseText(text))
    where TEnum : struct, Enum
{
    private static string ToSnakeCaseText(TEnum value) => SnakeCase.From(value.ToString());

    private static TEnum FromSnakeCaseText(string text) =>
        Enum.Parse<TEnum>(text.Replace("_", "", StringComparison.Ordinal), ignoreCase: true);
}
