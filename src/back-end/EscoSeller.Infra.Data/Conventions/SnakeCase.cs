using System.Text.RegularExpressions;

namespace EscoSeller.Infra.Data.Conventions;

/// <summary>Database names and enum values are written in snake_case: AwaitingCustomerApproval → awaiting_customer_approval.</summary>
internal static partial class SnakeCase
{
    public static string From(string pascalCaseName) =>
        LowerOrDigitFollowedByUpper().Replace(pascalCaseName, "$1_$2").ToLowerInvariant();

    /// <summary>The enum values as a SQL list, for check constraints: 'active', 'inactive', 'discontinued'.</summary>
    public static string SqlValuesOf<TEnum>()
        where TEnum : struct, Enum
    {
        var quotedValues = Enum.GetNames<TEnum>().Select(name => $"'{From(name)}'");
        return string.Join(", ", quotedValues);
    }

    [GeneratedRegex("([a-z0-9])([A-Z])")]
    private static partial Regex LowerOrDigitFollowedByUpper();
}
